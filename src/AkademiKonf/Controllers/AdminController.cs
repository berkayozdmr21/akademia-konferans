using System.Security.Claims;
using System.Text;
using AkademiKonf.Data;
using AkademiKonf.Models;
using AkademiKonf.Services;
using AkademiKonf.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AkademiKonf.Controllers;

[Authorize]
[Route("yonetim")]
public class AdminController : Controller
{
    private const int PageSize = 15;
    private readonly AppDbContext _db;
    private readonly ConferenceOptions _conf;
    private readonly IEmailService _mail;
    private readonly FileStorage _files;
    private readonly LoginThrottle _throttle;

    public AdminController(AppDbContext db, IOptions<ConferenceOptions> conf, IEmailService mail, FileStorage files, LoginThrottle throttle)
    {
        _db = db;
        _conf = conf.Value;
        _mail = mail;
        _files = files;
        _throttle = throttle;
    }

    private string Actor => User.FindFirstValue("display") ?? User.Identity?.Name ?? "Yönetici";

    // ======================= Kimlik doğrulama =======================
    [AllowAnonymous, HttpGet("giris")]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction(nameof(Index));
        return View(new LoginVm { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost("giris")]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        var key = $"{HttpContext.Connection.RemoteIpAddress}|{vm.UserName?.ToLowerInvariant()}";
        if (_throttle.IsLocked(key, out var left))
        {
            ModelState.AddModelError("", $"Çok fazla hatalı deneme. Lütfen {Math.Ceiling(left.TotalMinutes)} dakika sonra tekrar deneyin.");
            return View(vm);
        }
        if (!ModelState.IsValid) return View(vm);

        var user = await _db.AdminUsers.FirstOrDefaultAsync(u => u.UserName == vm.UserName);
        var ok = user != null && new PasswordHasher<AdminUser>().VerifyHashedPassword(user, user.PasswordHash, vm.Password)
                 != PasswordVerificationResult.Failed;
        if (!ok)
        {
            _throttle.Fail(key);
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(vm);
        }

        _throttle.Reset(key);
        user!.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new("display", user.DisplayName)
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl)) return LocalRedirect(vm.ReturnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("cikis")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet("sifre")]
    public IActionResult Password() => View();

    [HttpPost("sifre")]
    public async Task<IActionResult> Password(string current, string next, string confirm)
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.AdminUsers.FindAsync(id);
        var hasher = new PasswordHasher<AdminUser>();
        if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, current ?? "") == PasswordVerificationResult.Failed)
            ModelState.AddModelError("", "Mevcut şifre hatalı.");
        else if (string.IsNullOrEmpty(next) || next.Length < 10)
            ModelState.AddModelError("", "Yeni şifre en az 10 karakter olmalıdır.");
        else if (next != confirm)
            ModelState.AddModelError("", "Yeni şifreler eşleşmiyor.");
        if (!ModelState.IsValid) return View();

        user!.PasswordHash = hasher.HashPassword(user, next);
        await _db.SaveChangesAsync();
        TempData["Toast"] = "Şifreniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ======================= Panel =======================
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var apps = await _db.Applications.AsNoTracking().Include(a => a.Track).ToListAsync();
        var tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync();
        var since = DateTime.UtcNow.Date.AddDays(-13);

        var vm = new DashboardVm
        {
            Total = apps.Count,
            Speakers = apps.Count(a => a.Type == ApplicationType.Konusmaci),
            Attendees = apps.Count(a => a.Type == ApplicationType.Katilimci),
            Pending = apps.Count(a => a.Status is ApplicationStatus.Alindi or ApplicationStatus.Incelemede),
            Accepted = apps.Count(a => a.Status == ApplicationStatus.Kabul),
            UnreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead),
            Subscribers = await _db.Subscribers.CountAsync(),
            Capacity = _conf.AttendeeCapacity,
            ByStatus = Enum.GetValues<ApplicationStatus>().ToDictionary(s => s, s => apps.Count(a => a.Status == s)),
            ByTrack = tracks.Select(t => (t.Name, t.Color, apps.Count(a => a.TrackId == t.Id))).ToList(),
            ByCategory = Enum.GetValues<ParticipantCategory>().Select(c => (c.DisplayName(), apps.Count(a => a.Category == c))).ToList(),
            Daily = Enumerable.Range(0, 14).Select(i => since.AddDays(i))
                .Select(d => (d, apps.Count(a => a.CreatedAt.Date == d))).ToList(),
            Latest = apps.OrderByDescending(a => a.CreatedAt).Take(6).ToList()
        };
        return View(vm);
    }

    // ======================= Başvurular =======================
    private IQueryable<ConferenceApplication> Filter(string? q, ApplicationType? type, ApplicationStatus? status, int? trackId)
    {
        var query = _db.Applications.AsNoTracking().Include(a => a.Track).AsQueryable();
        if (type.HasValue) query = query.Where(a => a.Type == type);
        if (status.HasValue) query = query.Where(a => a.Status == status);
        if (trackId.HasValue) query = query.Where(a => a.TrackId == trackId);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var t = q.Trim();
            var up = t.ToUpperInvariant();
            query = query.Where(a => a.FullName.Contains(t) || a.Email.Contains(t.ToLower()) || a.Institution.Contains(t)
                                     || a.TrackingCode.Contains(up) || (a.SessionTitle != null && a.SessionTitle.Contains(t)));
        }
        return query;
    }

    [HttpGet("basvurular")]
    public async Task<IActionResult> Applications(string? q, ApplicationType? type, ApplicationStatus? status, int? trackId, string sort = "new", int page = 1)
    {
        var query = Filter(q, type, status, trackId);
        query = sort switch
        {
            "old" => query.OrderBy(a => a.CreatedAt),
            "name" => query.OrderBy(a => a.FullName),
            "score" => query.OrderByDescending(a => a.ReviewScore).ThenByDescending(a => a.CreatedAt),
            _ => query.OrderByDescending(a => a.CreatedAt)
        };
        var total = await query.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        page = Math.Clamp(page, 1, pages);

        return View(new ApplicationListVm
        {
            Items = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(),
            Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync(),
            Q = q, Type = type, Status = status, TrackId = trackId, Sort = sort,
            Page = page, TotalPages = pages, TotalCount = total
        });
    }

    [HttpGet("basvurular/{id:int}")]
    public async Task<IActionResult> Application(int id)
    {
        var app = await _db.Applications.Include(a => a.Track)
            .Include(a => a.Logs.OrderByDescending(l => l.CreatedAt))
            .FirstOrDefaultAsync(a => a.Id == id);
        if (app == null) return NotFound();
        ViewBag.LinkedSpeaker = await _db.Speakers.FirstOrDefaultAsync(s => s.SourceApplicationId == id);
        ViewBag.Prev = await _db.Applications.Where(a => a.CreatedAt > app.CreatedAt).OrderBy(a => a.CreatedAt).Select(a => (int?)a.Id).FirstOrDefaultAsync();
        ViewBag.Next = await _db.Applications.Where(a => a.CreatedAt < app.CreatedAt).OrderByDescending(a => a.CreatedAt).Select(a => (int?)a.Id).FirstOrDefaultAsync();
        return View(app);
    }

    [HttpPost("basvurular/{id:int}/durum")]
    public async Task<IActionResult> UpdateStatus(int id, StatusUpdateVm vm)
    {
        var app = await _db.Applications.FindAsync(id);
        if (app == null) return NotFound();

        var changed = app.Status != vm.Status;
        var old = app.Status;
        app.Status = vm.Status;
        app.ReviewScore = vm.ReviewScore;
        app.AdminNote = string.IsNullOrWhiteSpace(vm.AdminNote) ? null : vm.AdminNote.Trim();
        app.UpdatedAt = DateTime.UtcNow;

        if (changed)
        {
            _db.ApplicationLogs.Add(new ApplicationLog
            {
                ApplicationId = id,
                Action = $"Durum güncellendi: {vm.Status.DisplayName()}",
                Note = string.IsNullOrWhiteSpace(vm.MessageToApplicant) ? null : vm.MessageToApplicant.Trim(),
                Actor = Actor
            });
            _db.ApplicationLogs.Add(new ApplicationLog
            {
                ApplicationId = id, Action = $"{old.DisplayName()} → {vm.Status.DisplayName()}", Actor = Actor, IsPublic = false
            });
        }
        else if (!string.IsNullOrWhiteSpace(vm.MessageToApplicant))
        {
            _db.ApplicationLogs.Add(new ApplicationLog { ApplicationId = id, Action = "Kuruldan mesaj", Note = vm.MessageToApplicant.Trim(), Actor = Actor });
        }
        await _db.SaveChangesAsync();

        if (vm.NotifyApplicant && (changed || !string.IsNullOrWhiteSpace(vm.MessageToApplicant)))
        {
            var url = Url.Action("Track", "Apply", new { kod = app.TrackingCode }, Request.Scheme)!;
            await _mail.SendAsync(app.Email, $"{_conf.Name} – Başvuru durumunuz güncellendi ({app.TrackingCode})",
                EmailTemplates.StatusChanged(_conf, app, url, vm.MessageToApplicant));
        }
        TempData["Toast"] = changed ? $"Durum “{vm.Status.DisplayName()}” olarak güncellendi." : "Değişiklikler kaydedildi.";
        return RedirectToAction(nameof(Application), new { id });
    }

    [HttpPost("basvurular/toplu")]
    public async Task<IActionResult> Bulk(int[] ids, ApplicationStatus status, bool notify = false, string? returnUrl = null)
    {
        if (ids.Length == 0) return RedirectToAction(nameof(Applications));
        var apps = await _db.Applications.Where(a => ids.Contains(a.Id) && a.Status != status).ToListAsync();
        foreach (var a in apps)
        {
            a.Status = status;
            a.UpdatedAt = DateTime.UtcNow;
            a.Logs.Add(new ApplicationLog { Action = $"Durum güncellendi: {status.DisplayName()}", Actor = Actor });
        }
        await _db.SaveChangesAsync();
        if (notify)
        {
            foreach (var a in apps)
            {
                var url = Url.Action("Track", "Apply", new { kod = a.TrackingCode }, Request.Scheme)!;
                await _mail.SendAsync(a.Email, $"{_conf.Name} – Başvuru durumunuz güncellendi ({a.TrackingCode})",
                    EmailTemplates.StatusChanged(_conf, a, url, null));
            }
        }
        TempData["Toast"] = $"{apps.Count} başvuru “{status.DisplayName()}” olarak güncellendi.";
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Applications));
    }

    [HttpPost("basvurular/{id:int}/sil")]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        var app = await _db.Applications.FindAsync(id);
        if (app == null) return NotFound();
        _files.Delete(app.StoredFileName);
        _db.Applications.Remove(app);
        await _db.SaveChangesAsync();
        TempData["Toast"] = $"{app.TrackingCode} kodlu başvuru silindi.";
        return RedirectToAction(nameof(Applications));
    }

    [HttpGet("basvurular/{id:int}/dosya")]
    public async Task<IActionResult> Download(int id)
    {
        var app = await _db.Applications.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        var path = _files.GetPath(app?.StoredFileName);
        if (app == null || path == null) return NotFound();
        var mime = path.EndsWith(".pdf") ? "application/pdf" : "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        return PhysicalFile(path, mime, $"{app.TrackingCode}_{app.OriginalFileName}");
    }

    /// <summary>Kabul edilen konuşmacı başvurusunu konuşmacı + program oturumuna dönüştürür.</summary>
    [HttpPost("basvurular/{id:int}/programa-ekle")]
    public async Task<IActionResult> PromoteToProgram(int id)
    {
        var app = await _db.Applications.FindAsync(id);
        if (app == null || app.Type != ApplicationType.Konusmaci) return NotFound();
        if (app.Status != ApplicationStatus.Kabul)
        {
            TempData["Toast"] = "Programa eklemek için önce başvuruyu kabul edin.";
            return RedirectToAction(nameof(Application), new { id });
        }

        var speaker = await _db.Speakers.FirstOrDefaultAsync(s => s.SourceApplicationId == id);
        if (speaker == null)
        {
            speaker = new Speaker
            {
                AcademicTitle = app.AcademicTitle ?? "",
                FullName = app.FullName,
                Slug = await UniqueSlug(Slug.Create(app.FullName)),
                Institution = app.Institution,
                Country = app.Country,
                Expertise = app.Keywords,
                Bio = app.Bio,
                TrackId = app.TrackId,
                SourceApplicationId = app.Id,
                SortOrder = 100,
                Website = string.IsNullOrEmpty(app.Orcid) ? null : $"https://orcid.org/{app.Orcid}"
            };
            _db.Speakers.Add(speaker);
        }
        var session = new ProgramSession
        {
            Day = 1, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(9, 0, 0).Add(TimeSpan.FromMinutes(app.DurationMinutes ?? 60)),
            Title = app.SessionTitle ?? "Yeni oturum", Description = app.Abstract?.Length > 600 ? app.Abstract[..600] + "…" : app.Abstract,
            Format = app.Format ?? SessionFormat.Ders, TrackId = app.TrackId, Speaker = speaker, Room = "Belirlenecek"
        };
        _db.Sessions.Add(session);
        _db.ApplicationLogs.Add(new ApplicationLog { ApplicationId = id, Action = "Programa eklendi", Note = "Oturumunuz konferans programına eklendi; saat ve salon bilgisi kısa süre içinde duyurulacaktır.", Actor = Actor });
        await _db.SaveChangesAsync();

        TempData["Toast"] = "Konuşmacı ve oturum oluşturuldu. Gün, saat ve salonu belirleyin.";
        return RedirectToAction(nameof(EditSession), new { id = session.Id });
    }

    [HttpGet("disari-aktar")]
    public async Task<IActionResult> Export(string? q, ApplicationType? type, ApplicationStatus? status, int? trackId)
    {
        var list = await Filter(q, type, status, trackId).OrderBy(a => a.CreatedAt).ToListAsync();
        static string C(string? v) => "\"" + (v ?? "").Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\"";

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", "Takip Kodu", "Tür", "Durum", "Unvan", "Ad Soyad", "E-posta", "Telefon", "Kurum", "Bölüm", "Ülke", "Şehir",
            "ORCID", "Kategori", "Alan", "Günler", "Konaklama", "Oturum Başlığı", "Format", "Süre", "Anahtar Kelimeler", "Puan", "Başvuru Tarihi"));
        foreach (var a in list)
        {
            sb.AppendLine(string.Join(";", C(a.TrackingCode), C(a.Type.DisplayName()), C(a.Status.DisplayName()), C(a.AcademicTitle), C(a.FullName),
                C(a.Email), C(a.Phone), C(a.Institution), C(a.Department), C(a.Country), C(a.City), C(a.Orcid), C(a.Category.DisplayName()),
                C(a.Track?.Name), C(a.AttendanceDays), C(a.NeedsAccommodation ? "Evet" : "Hayır"), C(a.SessionTitle), C(a.Format?.DisplayName()),
                C(a.DurationMinutes?.ToString()), C(a.Keywords), C(a.ReviewScore?.ToString()), C(Fmt.DateTime(a.CreatedAt))));
        }
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"basvurular-{DateTime.Now:yyyyMMdd-HHmm}.csv");
    }

    // ======================= Konuşmacılar =======================
    [HttpGet("konusmacilar")]
    public async Task<IActionResult> Speakers() =>
        View(await _db.Speakers.Include(s => s.Track).Include(s => s.Sessions)
            .OrderByDescending(s => s.IsKeynote).ThenBy(s => s.SortOrder).ToListAsync());

    [HttpGet("konusmacilar/duzenle/{id:int?}")]
    public async Task<IActionResult> EditSpeaker(int? id)
    {
        var s = id.HasValue ? await _db.Speakers.FindAsync(id) : new Speaker { SortOrder = 50 };
        if (s == null) return NotFound();
        ViewBag.Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync();
        return View(s);
    }

    [HttpPost("konusmacilar/duzenle/{id:int?}")]
    public async Task<IActionResult> EditSpeaker(int? id, [Bind("AcademicTitle,FullName,Slug,Institution,Country,Expertise,Bio,IsKeynote,IsPublished,TrackId,Website,SortOrder")] Speaker input)
    {
        ModelState.Remove(nameof(Speaker.Slug));
        if (!ModelState.IsValid)
        {
            ViewBag.Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync();
            input.Id = id ?? 0;
            return View(input);
        }

        var s = id.HasValue ? await _db.Speakers.FindAsync(id) : new Speaker();
        if (s == null) return NotFound();
        s.AcademicTitle = input.AcademicTitle.Trim();
        s.FullName = input.FullName.Trim();
        s.Institution = input.Institution.Trim();
        s.Country = input.Country;
        s.Expertise = input.Expertise;
        s.Bio = input.Bio;
        s.IsKeynote = input.IsKeynote;
        s.IsPublished = input.IsPublished;
        s.TrackId = input.TrackId;
        s.Website = input.Website;
        s.SortOrder = input.SortOrder;
        var wanted = Slug.Create(string.IsNullOrWhiteSpace(input.Slug) ? input.FullName : input.Slug);
        if (s.Slug != wanted) s.Slug = await UniqueSlug(wanted, s.Id);
        if (!id.HasValue) _db.Speakers.Add(s);
        await _db.SaveChangesAsync();
        TempData["Toast"] = "Konuşmacı kaydedildi.";
        return RedirectToAction(nameof(Speakers));
    }

    [HttpPost("konusmacilar/{id:int}/sil")]
    public async Task<IActionResult> DeleteSpeaker(int id)
    {
        var s = await _db.Speakers.FindAsync(id);
        if (s != null)
        {
            _db.Speakers.Remove(s);
            await _db.SaveChangesAsync();
            TempData["Toast"] = "Konuşmacı silindi.";
        }
        return RedirectToAction(nameof(Speakers));
    }

    private async Task<string> UniqueSlug(string baseSlug, int exceptId = 0)
    {
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "konusmaci";
        var slug = baseSlug;
        for (var i = 2; await _db.Speakers.AnyAsync(s => s.Slug == slug && s.Id != exceptId); i++) slug = $"{baseSlug}-{i}";
        return slug;
    }

    // ======================= Program =======================
    [HttpGet("program")]
    public async Task<IActionResult> Sessions() =>
        View(await _db.Sessions.Include(s => s.Speaker).Include(s => s.Track)
            .OrderBy(s => s.Day).ThenBy(s => s.StartTime).ToListAsync());

    [HttpGet("program/duzenle/{id:int?}")]
    public async Task<IActionResult> EditSession(int? id)
    {
        SessionEditVm vm;
        if (id.HasValue)
        {
            var s = await _db.Sessions.FindAsync(id);
            if (s == null) return NotFound();
            vm = new SessionEditVm
            {
                Id = s.Id, Day = s.Day, StartTime = Fmt.Time(s.StartTime), EndTime = Fmt.Time(s.EndTime), Title = s.Title,
                Description = s.Description, Format = s.Format, Room = s.Room, Capacity = s.Capacity, TrackId = s.TrackId, SpeakerId = s.SpeakerId
            };
        }
        else vm = new SessionEditVm();
        await LoadSessionLookups();
        return View(vm);
    }

    [HttpPost("program/duzenle/{id:int?}")]
    public async Task<IActionResult> EditSession(int? id, SessionEditVm vm)
    {
        if (!TimeSpan.TryParse(vm.StartTime, out var start)) ModelState.AddModelError(nameof(vm.StartTime), "Geçersiz saat.");
        if (!TimeSpan.TryParse(vm.EndTime, out var end)) ModelState.AddModelError(nameof(vm.EndTime), "Geçersiz saat.");
        if (ModelState.IsValid && end <= start) ModelState.AddModelError(nameof(vm.EndTime), "Bitiş saati başlangıçtan sonra olmalıdır.");

        // Aynı salonda çakışma kontrolü
        if (ModelState.IsValid && !string.IsNullOrWhiteSpace(vm.Room))
        {
            var clash = await _db.Sessions.Where(s => s.Day == vm.Day && s.Room == vm.Room && s.Id != (id ?? 0)).ToListAsync();
            var hit = clash.FirstOrDefault(s => s.StartTime < end && start < s.EndTime);
            if (hit != null) ModelState.AddModelError(nameof(vm.Room), $"Bu salonda aynı saatte “{hit.Title}” oturumu var.");
        }
        if (!ModelState.IsValid)
        {
            vm.Id = id ?? 0;
            await LoadSessionLookups();
            return View(vm);
        }

        var entity = id.HasValue ? await _db.Sessions.FindAsync(id) : new ProgramSession();
        if (entity == null) return NotFound();
        entity.Day = vm.Day; entity.StartTime = start; entity.EndTime = end; entity.Title = vm.Title.Trim();
        entity.Description = vm.Description; entity.Format = vm.Format; entity.Room = vm.Room; entity.Capacity = vm.Capacity;
        entity.TrackId = vm.TrackId; entity.SpeakerId = vm.SpeakerId;
        if (!id.HasValue) _db.Sessions.Add(entity);
        await _db.SaveChangesAsync();
        TempData["Toast"] = "Oturum kaydedildi.";
        return RedirectToAction(nameof(Sessions));
    }

    [HttpPost("program/{id:int}/sil")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        var s = await _db.Sessions.FindAsync(id);
        if (s != null)
        {
            _db.Sessions.Remove(s);
            await _db.SaveChangesAsync();
            TempData["Toast"] = "Oturum silindi.";
        }
        return RedirectToAction(nameof(Sessions));
    }

    private async Task LoadSessionLookups()
    {
        ViewBag.Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync();
        ViewBag.Speakers = await _db.Speakers.OrderBy(s => s.FullName).ToListAsync();
    }

    // ======================= Mesajlar & Bülten =======================
    [HttpGet("mesajlar")]
    public async Task<IActionResult> Messages()
    {
        ViewBag.Subscribers = await _db.Subscribers.OrderByDescending(s => s.CreatedAt).ToListAsync();
        return View(await _db.ContactMessages.OrderBy(m => m.IsRead).ThenByDescending(m => m.CreatedAt).ToListAsync());
    }

    [HttpPost("mesajlar/{id:int}/okundu")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var m = await _db.ContactMessages.FindAsync(id);
        if (m != null) { m.IsRead = !m.IsRead; await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Messages));
    }

    [HttpPost("mesajlar/{id:int}/sil")]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var m = await _db.ContactMessages.FindAsync(id);
        if (m != null) { _db.ContactMessages.Remove(m); await _db.SaveChangesAsync(); }
        TempData["Toast"] = "Mesaj silindi.";
        return RedirectToAction(nameof(Messages));
    }
}
