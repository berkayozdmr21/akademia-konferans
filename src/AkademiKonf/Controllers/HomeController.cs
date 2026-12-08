using System.Diagnostics;
using AkademiKonf.Data;
using AkademiKonf.Models;
using AkademiKonf.Services;
using AkademiKonf.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AkademiKonf.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly ConferenceOptions _conf;

    public HomeController(AppDbContext db, IOptions<ConferenceOptions> conf)
    {
        _db = db;
        _conf = conf.Value;
    }

    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var speakers = await _db.Speakers.Include(s => s.Track).Where(s => s.IsPublished)
            .OrderBy(s => s.SortOrder).ThenBy(s => s.FullName).ToListAsync();
        var acceptedAttendees = await _db.Applications.CountAsync(a => a.Type == ApplicationType.Katilimci &&
            (a.Status == ApplicationStatus.Kabul || a.Status == ApplicationStatus.Alindi || a.Status == ApplicationStatus.Incelemede));

        var vm = new HomeVm
        {
            Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync(),
            Keynotes = speakers.Where(s => s.IsKeynote).ToList(),
            Speakers = speakers.Where(s => !s.IsKeynote).Take(8).ToList(),
            Sessions = await _db.Sessions.Include(s => s.Speaker).Include(s => s.Track)
                .OrderBy(s => s.Day).ThenBy(s => s.StartTime).ToListAsync(),
            SpeakerCount = speakers.Count,
            SessionCount = await _db.Sessions.CountAsync(s => s.Format != SessionFormat.Ara),
            ApplicationCount = await _db.Applications.CountAsync(),
            CountryCount = speakers.Select(s => s.Country).Where(c => c != null).Distinct().Count(),
            SeatsLeft = Math.Max(0, _conf.AttendeeCapacity - acceptedAttendees)
        };
        return View(vm);
    }

    [HttpGet("/konusmacilar")]
    public async Task<IActionResult> Speakers(string? alan)
    {
        ViewBag.Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync();
        ViewBag.Active = alan;
        var list = await _db.Speakers.Include(s => s.Track).Where(s => s.IsPublished)
            .OrderByDescending(s => s.IsKeynote).ThenBy(s => s.SortOrder).ToListAsync();
        return View(list);
    }

    [HttpGet("/konusmacilar/{slug}")]
    public async Task<IActionResult> SpeakerDetail(string slug)
    {
        var s = await _db.Speakers.Include(x => x.Track).Include(x => x.Sessions).ThenInclude(x => x.Track)
            .FirstOrDefaultAsync(x => x.Slug == slug && x.IsPublished);
        if (s == null) return NotFound();
        ViewBag.Others = await _db.Speakers.Include(x => x.Track)
            .Where(x => x.IsPublished && x.Id != s.Id && x.TrackId == s.TrackId).Take(3).ToListAsync();
        return View(s);
    }

    [HttpGet("/program")]
    public async Task<IActionResult> Schedule(int gun = 1)
    {
        var vm = new ProgramVm
        {
            ActiveDay = Math.Clamp(gun, 1, 3),
            Tracks = await _db.Tracks.OrderBy(t => t.SortOrder).ToListAsync(),
            Sessions = await _db.Sessions.Include(s => s.Speaker).Include(s => s.Track)
                .OrderBy(s => s.Day).ThenBy(s => s.StartTime).ThenBy(s => s.Room).ToListAsync()
        };
        return View(vm);
    }

    [HttpGet("/iletisim")]
    public IActionResult Contact() => View(new ContactVm());

    [HttpPost("/iletisim")]
    public async Task<IActionResult> Contact(ContactVm vm)
    {
        if (!string.IsNullOrEmpty(vm.Website)) return RedirectToAction(nameof(Contact)); // bot
        if (!ModelState.IsValid) return View(vm);

        _db.ContactMessages.Add(new ContactMessage
        {
            Name = vm.Name.Trim(), Email = vm.Email.Trim(), Subject = vm.Subject.Trim(), Message = vm.Message.Trim()
        });
        await _db.SaveChangesAsync();
        TempData["Toast"] = "Mesajınız iletildi. En kısa sürede size dönüş yapacağız.";
        return RedirectToAction(nameof(Contact));
    }

    [HttpGet("/kvkk")]
    public IActionResult Privacy() => View();

    [Route("/Home/Status/{code:int}")]
    public IActionResult Status(int code)
    {
        Response.StatusCode = code;
        ViewBag.Code = code;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
