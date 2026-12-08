using System.ComponentModel.DataAnnotations;
using AkademiKonf.Data;
using AkademiKonf.Models;
using AkademiKonf.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AkademiKonf.Controllers.Api;

/// <summary>Herkese açık JSON uç noktaları (mobil uygulama / entegrasyonlar için).</summary>
[ApiController]
[Route("api")]
public class PublicApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ConferenceOptions _conf;

    public PublicApiController(AppDbContext db, IOptions<ConferenceOptions> conf)
    {
        _db = db;
        _conf = conf.Value;
    }

    [HttpGet("konferans")]
    public IActionResult Conference() => Ok(new
    {
        _conf.Name, _conf.FullName, _conf.Theme, _conf.StartDate, _conf.EndDate,
        _conf.Venue, _conf.VenueAddress, _conf.City,
        _conf.SpeakerDeadline, _conf.AttendeeDeadline,
        _conf.SpeakerCallOpen, _conf.AttendeeCallOpen
    });

    [HttpGet("alanlar")]
    public async Task<IActionResult> Tracks() =>
        Ok(await _db.Tracks.OrderBy(t => t.SortOrder).Select(t => new { t.Id, t.Name, t.Slug, t.Color, t.Description }).ToListAsync());

    [HttpGet("konusmacilar")]
    public async Task<IActionResult> Speakers() =>
        Ok(await _db.Speakers.Where(s => s.IsPublished).OrderBy(s => s.SortOrder)
            .Select(s => new { s.Id, s.Slug, s.AcademicTitle, s.FullName, s.Institution, s.Country, s.Expertise, s.IsKeynote, Track = s.Track!.Name })
            .ToListAsync());

    [HttpGet("program")]
    public async Task<IActionResult> Schedule(int? gun)
    {
        var q = _db.Sessions.Include(s => s.Speaker).Include(s => s.Track).AsQueryable();
        if (gun.HasValue) q = q.Where(s => s.Day == gun);
        var list = await q.OrderBy(s => s.Day).ThenBy(s => s.StartTime).ToListAsync();
        return Ok(list.Select(s => new
        {
            s.Id, s.Day, Date = _conf.DayDate(s.Day).ToString("yyyy-MM-dd"),
            Start = Fmt.Time(s.StartTime), End = Fmt.Time(s.EndTime),
            s.Title, s.Description, Format = s.Format.DisplayName(), s.Room, s.Capacity,
            Track = s.Track?.Name, Speaker = s.Speaker == null ? null : $"{s.Speaker.AcademicTitle} {s.Speaker.FullName}"
        }));
    }

    [HttpGet("istatistik")]
    public async Task<IActionResult> Stats() => Ok(new
    {
        Speakers = await _db.Speakers.CountAsync(s => s.IsPublished),
        Sessions = await _db.Sessions.CountAsync(s => s.Format != SessionFormat.Ara),
        Applications = await _db.Applications.CountAsync(),
        DaysLeft = Math.Max(0, (int)(_conf.StartDate - DateTime.Now).TotalDays)
    });

    public record SubscribeRequest([Required, EmailAddress, StringLength(160)] string Email);

    [HttpPost("bulten")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (!await _db.Subscribers.AnyAsync(s => s.Email == email))
        {
            _db.Subscribers.Add(new NewsletterSubscriber { Email = email });
            await _db.SaveChangesAsync();
        }
        return Ok(new { message = "Bültenimize kaydoldunuz. Teşekkürler!" });
    }
}
