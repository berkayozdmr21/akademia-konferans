using AkademiKonf.Data;
using AkademiKonf.Models;
using AkademiKonf.Services;
using AkademiKonf.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AkademiKonf.Controllers;

[Route("basvuru")]
public class ApplyController : Controller
{
    private readonly AppDbContext _db;
    private readonly ConferenceOptions _conf;
    private readonly IEmailService _mail;
    private readonly FileStorage _files;
    private readonly ILogger<ApplyController> _log;

    public ApplyController(AppDbContext db, IOptions<ConferenceOptions> conf, IEmailService mail, FileStorage files, ILogger<ApplyController> log)
    {
        _db = db;
        _conf = conf.Value;
        _mail = mail;
        _files = files;
        _log = log;
    }

    [HttpGet("")]
    public IActionResult Index() => View();

    // ---------------- Katılımcı başvurusu ----------------
    [HttpGet("katilimci")]
    public async Task<IActionResult> Attendee()
    {
        await LoadTracks();
        return View(new ApplyAttendeeVm());
    }

    [HttpPost("katilimci")]
    public async Task<IActionResult> Attendee(ApplyAttendeeVm vm)
    {
        if (!string.IsNullOrEmpty(vm.Website)) return RedirectToAction(nameof(Index));
        if (!_conf.AttendeeCallOpen) ModelState.AddModelError("", "Katılımcı başvuru süresi sona ermiştir.");

        vm.Days = (vm.Days ?? new()).Where(d => d is >= 1 and <= 3).Distinct().OrderBy(d => d).ToList();
        if (vm.Days.Count == 0) ModelState.AddModelError(nameof(vm.Days), "En az bir gün seçmelisiniz.");
        await CheckDuplicate(vm.Email, ApplicationType.Katilimci);

        if (!ModelState.IsValid)
        {
            await LoadTracks();
            return View(vm);
        }

        var app = Map(vm, ApplicationType.Katilimci);
        app.AttendanceDays = string.Join(",", vm.Days);
        app.TrackId = await ValidTrack(vm.TrackId);
        app.NeedsAccommodation = vm.NeedsAccommodation;
        app.WantsCertificate = vm.WantsCertificate;
        app.SpecialNeeds = Clean(vm.SpecialNeeds);
        app.Motivation = Clean(vm.Motivation);

        return await SaveAndFinish(app);
    }

    // ---------------- Konuşmacı / ders başvurusu ----------------
    [HttpGet("konusmaci")]
    public async Task<IActionResult> Speaker()
    {
        await LoadTracks();
        return View(new ApplySpeakerVm { Category = ParticipantCategory.Akademisyen });
    }

    [HttpPost("konusmaci")]
    [RequestSizeLimit(FileStorage.MaxBytes + 1024 * 1024)]
    public async Task<IActionResult> Speaker(ApplySpeakerVm vm)
    {
        if (!string.IsNullOrEmpty(vm.Website)) return RedirectToAction(nameof(Index));
        if (!_conf.SpeakerCallOpen) ModelState.AddModelError("", "Konuşmacı başvuru süresi sona ermiştir.");
        if (vm.Format is SessionFormat.Ara or SessionFormat.Keynote)
            ModelState.AddModelError(nameof(vm.Format), "Geçersiz oturum formatı.");
        if (await ValidTrack(vm.TrackId) == null)
            ModelState.AddModelError(nameof(vm.TrackId), "Lütfen geçerli bir oturum alanı seçin.");

        var fileError = _files.Validate(vm.Document);
        if (fileError != null) ModelState.AddModelError(nameof(vm.Document), fileError);
        await CheckDuplicate(vm.Email, ApplicationType.Konusmaci, vm.SessionTitle);

        if (!ModelState.IsValid)
        {
            await LoadTracks();
            return View(vm);
        }

        var app = Map(vm, ApplicationType.Konusmaci);
        app.TrackId = vm.TrackId;
        app.SessionTitle = vm.SessionTitle.Trim();
        app.Abstract = vm.Abstract.Trim();
        app.Keywords = vm.Keywords.Trim();
        app.Format = vm.Format;
        app.DurationMinutes = vm.DurationMinutes;
        app.TargetAudience = vm.TargetAudience;
        app.CoSpeakers = Clean(vm.CoSpeakers);
        app.Bio = vm.Bio.Trim();

        if (vm.Document is { Length: > 0 })
        {
            app.StoredFileName = await _files.SaveAsync(vm.Document);
            app.OriginalFileName = Path.GetFileName(vm.Document.FileName);
        }

        return await SaveAndFinish(app);
    }

    [HttpGet("tamamlandi/{code}")]
    public async Task<IActionResult> Success(string code)
    {
        // Sadece az önce başvuru yapan oturum başarı sayfasını görebilir.
        // (LowercaseUrls nedeniyle koddaki harfler URL'de küçülür; normalize ediyoruz.)
        code = TrackingCode.Normalize(code);
        if (!string.Equals(TempData.Peek("LastCode") as string, code, StringComparison.Ordinal))
            return RedirectToAction(nameof(Track));
        var app = await _db.Applications.Include(a => a.Track).FirstOrDefaultAsync(a => a.TrackingCode == code);
        if (app == null) return NotFound();
        return View(app);
    }

    // ---------------- Başvuru takibi ----------------
    [HttpGet("takip")]
    public IActionResult Track(string? kod) => View(new TrackQueryVm { Code = kod ?? "" });

    [HttpPost("takip")]
    public async Task<IActionResult> Track(TrackQueryVm vm)
    {
        vm.Searched = true;
        if (!ModelState.IsValid) return View(vm);

        var code = TrackingCode.Normalize(vm.Code);
        var email = vm.Email.Trim().ToLowerInvariant();
        vm.Result = await _db.Applications.Include(a => a.Track)
            .Include(a => a.Logs.Where(l => l.IsPublic).OrderBy(l => l.CreatedAt))
            .FirstOrDefaultAsync(a => a.TrackingCode == code && a.Email == email);
        if (vm.Result == null)
            ModelState.AddModelError("", "Bu takip kodu ve e-posta ile eşleşen bir başvuru bulunamadı.");
        return View(vm);
    }

    [HttpPost("geri-cek")]
    public async Task<IActionResult> Withdraw(string code, string email)
    {
        code = TrackingCode.Normalize(code);
        email = (email ?? "").Trim().ToLowerInvariant();
        var app = await _db.Applications.FirstOrDefaultAsync(a => a.TrackingCode == code && a.Email == email);
        if (app == null) return NotFound();
        if (app.Status is ApplicationStatus.Alindi or ApplicationStatus.Incelemede or ApplicationStatus.Yedek)
        {
            app.Status = ApplicationStatus.GeriCekildi;
            app.UpdatedAt = DateTime.UtcNow;
            app.Logs.Add(new ApplicationLog { Action = "Başvuru sahibi tarafından geri çekildi", Actor = "Başvuru sahibi" });
            await _db.SaveChangesAsync();
            TempData["Toast"] = "Başvurunuz geri çekildi.";
        }
        return RedirectToAction(nameof(Track), new { kod = code });
    }

    // ---------------- Yardımcılar ----------------
    private async Task LoadTracks()
    {
        var tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync();
        ViewBag.Tracks = tracks;
        ViewBag.TrackItems = tracks.Select(t => new SelectListItem(t.Name, t.Id.ToString())).ToList();
    }

    private async Task<int?> ValidTrack(int? id) =>
        id.HasValue && await _db.Tracks.AnyAsync(t => t.Id == id) ? id : null;

    private async Task CheckDuplicate(string? email, ApplicationType type, string? title = null)
    {
        if (string.IsNullOrWhiteSpace(email)) return;
        var e = email.Trim().ToLowerInvariant();
        var q = _db.Applications.Where(a => a.Email == e && a.Type == type && a.Status != ApplicationStatus.GeriCekildi);
        if (type == ApplicationType.Katilimci && await q.AnyAsync())
            ModelState.AddModelError(nameof(ApplyBaseVm.Email), "Bu e-posta ile zaten bir katılımcı başvurusu bulunuyor. Durumunu takip sayfasından görebilirsiniz.");
        if (type == ApplicationType.Konusmaci && title != null)
        {
            var t = title.Trim();
            if (await q.AnyAsync(a => a.SessionTitle == t))
                ModelState.AddModelError(nameof(ApplySpeakerVm.SessionTitle), "Bu başlıkla daha önce başvuru yaptınız.");
            if (await q.CountAsync() >= 3)
                ModelState.AddModelError("", "Bir kişi en fazla 3 ders/sunum önerisi gönderebilir.");
        }
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private ConferenceApplication Map(ApplyBaseVm vm, ApplicationType type) => new()
    {
        Type = type,
        AcademicTitle = Clean(vm.AcademicTitle),
        FullName = vm.FullName.Trim(),
        Email = vm.Email.Trim().ToLowerInvariant(),
        Phone = Clean(vm.Phone),
        Institution = vm.Institution.Trim(),
        Department = Clean(vm.Department),
        Country = Clean(vm.Country),
        City = Clean(vm.City),
        Orcid = Clean(vm.Orcid),
        Category = vm.Category,
        KvkkConsent = vm.KvkkConsent,
        IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
    };

    private async Task<IActionResult> SaveAndFinish(ConferenceApplication app)
    {
        do { app.TrackingCode = TrackingCode.New(app.Type); }
        while (await _db.Applications.AnyAsync(a => a.TrackingCode == app.TrackingCode));

        app.Logs.Add(new ApplicationLog { Action = "Başvuru alındı", Note = "Başvurunuz sisteme kaydedildi ve değerlendirme sırasına alındı." });
        _db.Applications.Add(app);
        await _db.SaveChangesAsync();
        _log.LogInformation("Yeni başvuru: {Code} ({Type})", app.TrackingCode, app.Type);

        var url = Url.Action(nameof(Track), "Apply", new { kod = app.TrackingCode }, Request.Scheme)!;
        await _mail.SendAsync(app.Email, $"{_conf.Name} – Başvurunuz alındı ({app.TrackingCode})", EmailTemplates.Received(_conf, app, url));

        TempData["LastCode"] = app.TrackingCode;
        return RedirectToAction(nameof(Success), new { code = app.TrackingCode });
    }
}
