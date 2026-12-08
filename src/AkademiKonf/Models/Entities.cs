using System.ComponentModel.DataAnnotations;

namespace AkademiKonf.Models;

public enum ApplicationType
{
    [Display(Name = "Katılımcı")] Katilimci = 0,
    [Display(Name = "Konuşmacı / Ders")] Konusmaci = 1
}

public enum ApplicationStatus
{
    [Display(Name = "Alındı")] Alindi = 0,
    [Display(Name = "İncelemede")] Incelemede = 1,
    [Display(Name = "Kabul Edildi")] Kabul = 2,
    [Display(Name = "Yedek Liste")] Yedek = 3,
    [Display(Name = "Reddedildi")] Ret = 4,
    [Display(Name = "Geri Çekildi")] GeriCekildi = 5
}

public enum ParticipantCategory
{
    [Display(Name = "Akademisyen")] Akademisyen = 0,
    [Display(Name = "Doktora Öğrencisi")] Doktora = 1,
    [Display(Name = "Yüksek Lisans Öğrencisi")] YuksekLisans = 2,
    [Display(Name = "Lisans Öğrencisi")] Lisans = 3,
    [Display(Name = "Sektör / Endüstri")] Sektor = 4,
    [Display(Name = "Kamu Kurumu")] Kamu = 5
}

public enum SessionFormat
{
    [Display(Name = "Ana Konuşma")] Keynote = 0,
    [Display(Name = "Ders / Seminer")] Ders = 1,
    [Display(Name = "Uygulamalı Atölye")] Atolye = 2,
    [Display(Name = "Panel")] Panel = 3,
    [Display(Name = "Bildiri Sunumu")] Bildiri = 4,
    [Display(Name = "Poster")] Poster = 5,
    [Display(Name = "Ara / Ağ Kurma")] Ara = 6
}

public class Track
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, StringLength(80)] public string Slug { get; set; } = "";
    [StringLength(400)] public string? Description { get; set; }
    [StringLength(20)] public string Color { get; set; } = "#7a1e2c";
    [StringLength(8)] public string Icon { get; set; } = "◆";
    public int SortOrder { get; set; }
    public List<Speaker> Speakers { get; set; } = new();
    public List<ProgramSession> Sessions { get; set; } = new();
}

public class Speaker
{
    public int Id { get; set; }
    [Required, StringLength(40), Display(Name = "Unvan")] public string AcademicTitle { get; set; } = "";
    [Required, StringLength(120), Display(Name = "Ad Soyad")] public string FullName { get; set; } = "";
    [Required, StringLength(140)] public string Slug { get; set; } = "";
    [Required, StringLength(160), Display(Name = "Kurum")] public string Institution { get; set; } = "";
    [StringLength(60), Display(Name = "Ülke")] public string? Country { get; set; }
    [StringLength(160), Display(Name = "Uzmanlık Alanı")] public string? Expertise { get; set; }
    [StringLength(3000), Display(Name = "Biyografi")] public string? Bio { get; set; }
    [Display(Name = "Ana Konuşmacı")] public bool IsKeynote { get; set; }
    [Display(Name = "Yayında")] public bool IsPublished { get; set; } = true;
    [Display(Name = "Oturum")] public int? TrackId { get; set; }
    public Track? Track { get; set; }
    [StringLength(200), Display(Name = "Web / ORCID")] public string? Website { get; set; }
    public int SortOrder { get; set; }
    public int? SourceApplicationId { get; set; }
    public List<ProgramSession> Sessions { get; set; } = new();

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            if (parts.Length == 1) return parts[0][..1].ToUpperInvariant();
            return (parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
        }
    }
}

public class ProgramSession
{
    public int Id { get; set; }
    [Range(1, 3), Display(Name = "Gün")] public int Day { get; set; } = 1;
    [Display(Name = "Başlangıç")] public TimeSpan StartTime { get; set; }
    [Display(Name = "Bitiş")] public TimeSpan EndTime { get; set; }
    [Required, StringLength(200), Display(Name = "Başlık")] public string Title { get; set; } = "";
    [StringLength(2000), Display(Name = "Açıklama")] public string? Description { get; set; }
    [Display(Name = "Format")] public SessionFormat Format { get; set; } = SessionFormat.Ders;
    [StringLength(80), Display(Name = "Salon")] public string? Room { get; set; }
    [Display(Name = "Kontenjan")] public int? Capacity { get; set; }
    [Display(Name = "Oturum")] public int? TrackId { get; set; }
    public Track? Track { get; set; }
    [Display(Name = "Konuşmacı")] public int? SpeakerId { get; set; }
    public Speaker? Speaker { get; set; }
}

public class ConferenceApplication
{
    public int Id { get; set; }
    [Required, StringLength(16)] public string TrackingCode { get; set; } = "";
    public ApplicationType Type { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Alindi;

    // Kişisel bilgiler
    [StringLength(40)] public string? AcademicTitle { get; set; }
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [Required, StringLength(160)] public string Email { get; set; } = "";
    [StringLength(30)] public string? Phone { get; set; }
    [Required, StringLength(160)] public string Institution { get; set; } = "";
    [StringLength(160)] public string? Department { get; set; }
    [StringLength(60)] public string? Country { get; set; }
    [StringLength(60)] public string? City { get; set; }
    [StringLength(40)] public string? Orcid { get; set; }
    public ParticipantCategory Category { get; set; }

    // Katılımcı
    [StringLength(20)] public string? AttendanceDays { get; set; }
    public bool NeedsAccommodation { get; set; }
    public bool WantsCertificate { get; set; } = true;
    [StringLength(300)] public string? SpecialNeeds { get; set; }
    [StringLength(600)] public string? Motivation { get; set; }

    // Konuşmacı
    public int? TrackId { get; set; }
    public Track? Track { get; set; }
    [StringLength(200)] public string? SessionTitle { get; set; }
    [StringLength(4000)] public string? Abstract { get; set; }
    [StringLength(200)] public string? Keywords { get; set; }
    public SessionFormat? Format { get; set; }
    public int? DurationMinutes { get; set; }
    [StringLength(60)] public string? TargetAudience { get; set; }
    [StringLength(400)] public string? CoSpeakers { get; set; }
    [StringLength(2000)] public string? Bio { get; set; }
    [StringLength(260)] public string? OriginalFileName { get; set; }
    [StringLength(260)] public string? StoredFileName { get; set; }

    // Yönetim
    public bool KvkkConsent { get; set; }
    [Range(0, 10)] public int? ReviewScore { get; set; }
    [StringLength(2000)] public string? AdminNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    [StringLength(64)] public string? IpAddress { get; set; }
    public List<ApplicationLog> Logs { get; set; } = new();

    public string DisplayName => string.IsNullOrWhiteSpace(AcademicTitle) ? FullName : $"{AcademicTitle} {FullName}";
}

public class ApplicationLog
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public ConferenceApplication? Application { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Required, StringLength(200)] public string Action { get; set; } = "";
    [StringLength(1000)] public string? Note { get; set; }
    [StringLength(60)] public string Actor { get; set; } = "Sistem";
    public bool IsPublic { get; set; } = true;
}

public class ContactMessage
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(160)] public string Email { get; set; } = "";
    [Required, StringLength(160)] public string Subject { get; set; } = "";
    [Required, StringLength(3000)] public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class NewsletterSubscriber
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AdminUser
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string UserName { get; set; } = "";
    [Required, StringLength(120)] public string DisplayName { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public DateTime? LastLoginAt { get; set; }
}
