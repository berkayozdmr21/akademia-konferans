using System.ComponentModel.DataAnnotations;
using AkademiKonf.Models;

namespace AkademiKonf.ViewModels;

public class HomeVm
{
    public List<Track> Tracks { get; set; } = new();
    public List<Speaker> Keynotes { get; set; } = new();
    public List<Speaker> Speakers { get; set; } = new();
    public List<ProgramSession> Sessions { get; set; } = new();
    public int SpeakerCount { get; set; }
    public int SessionCount { get; set; }
    public int ApplicationCount { get; set; }
    public int CountryCount { get; set; }
    public int SeatsLeft { get; set; }
}

public class ProgramVm
{
    public List<ProgramSession> Sessions { get; set; } = new();
    public List<Track> Tracks { get; set; } = new();
    public int ActiveDay { get; set; } = 1;
}

public abstract class ApplyBaseVm
{
    [Display(Name = "Akademik Unvan"), StringLength(40)]
    public string? AcademicTitle { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(120, MinimumLength = 3, ErrorMessage = "Ad soyad 3-120 karakter olmalıdır.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin."), StringLength(160)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Phone(ErrorMessage = "Geçerli bir telefon numarası girin."), StringLength(30)]
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Kurum bilgisi zorunludur."), StringLength(160)]
    [Display(Name = "Kurum / Üniversite")]
    public string Institution { get; set; } = "";

    [StringLength(160), Display(Name = "Bölüm / Birim")]
    public string? Department { get; set; }

    [StringLength(60), Display(Name = "Ülke")]
    public string? Country { get; set; } = "Türkiye";

    [StringLength(60), Display(Name = "Şehir")]
    public string? City { get; set; }

    [StringLength(40), Display(Name = "ORCID")]
    [RegularExpression(@"^$|^\d{4}-\d{4}-\d{4}-\d{3}[\dX]$", ErrorMessage = "ORCID biçimi 0000-0000-0000-0000 olmalıdır.")]
    public string? Orcid { get; set; }

    [Display(Name = "Katılımcı Kategorisi")]
    public ParticipantCategory Category { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için KVKK metnini onaylamalısınız.")]
    public bool KvkkConsent { get; set; }

    /// <summary>Bot tuzağı: gerçek kullanıcılar bu alanı görmez.</summary>
    public string? Website { get; set; }
}

public class ApplyAttendeeVm : ApplyBaseVm
{
    [Display(Name = "Katılacağınız günler")]
    public List<int> Days { get; set; } = new() { 1, 2, 3 };

    [Display(Name = "En çok ilgilendiğiniz alan")]
    public int? TrackId { get; set; }

    [Display(Name = "Konaklama desteği istiyorum")]
    public bool NeedsAccommodation { get; set; }

    [Display(Name = "Katılım sertifikası istiyorum")]
    public bool WantsCertificate { get; set; } = true;

    [StringLength(300), Display(Name = "Özel ihtiyaçlar (erişilebilirlik, beslenme vb.)")]
    public string? SpecialNeeds { get; set; }

    [StringLength(600, ErrorMessage = "En fazla 600 karakter."), Display(Name = "Konferanstan beklentiniz")]
    public string? Motivation { get; set; }
}

public class ApplySpeakerVm : ApplyBaseVm
{
    [Required(ErrorMessage = "Lütfen bir oturum alanı seçin."), Display(Name = "Oturum Alanı")]
    public int? TrackId { get; set; }

    [Required(ErrorMessage = "Oturum başlığı zorunludur."), StringLength(200, MinimumLength = 10, ErrorMessage = "Başlık 10-200 karakter olmalıdır.")]
    [Display(Name = "Ders / Sunum Başlığı")]
    public string SessionTitle { get; set; } = "";

    [Required(ErrorMessage = "Özet zorunludur."), StringLength(4000, MinimumLength = 150, ErrorMessage = "Özet 150-4000 karakter olmalıdır.")]
    [Display(Name = "Özet")]
    public string Abstract { get; set; } = "";

    [Required(ErrorMessage = "Anahtar kelimeler zorunludur."), StringLength(200)]
    [Display(Name = "Anahtar Kelimeler")]
    public string Keywords { get; set; } = "";

    [Required, Display(Name = "Oturum Formatı")]
    public SessionFormat Format { get; set; } = SessionFormat.Ders;

    [Range(20, 180, ErrorMessage = "Süre 20-180 dakika arasında olmalıdır."), Display(Name = "Süre (dk)")]
    public int DurationMinutes { get; set; } = 60;

    [Required, StringLength(60), Display(Name = "Hedef Kitle Seviyesi")]
    public string TargetAudience { get; set; } = "Orta";

    [StringLength(400), Display(Name = "Ortak Konuşmacılar")]
    public string? CoSpeakers { get; set; }

    [Required(ErrorMessage = "Kısa biyografi zorunludur."), StringLength(2000, MinimumLength = 50, ErrorMessage = "Biyografi 50-2000 karakter olmalıdır.")]
    [Display(Name = "Kısa Akademik Biyografi")]
    public string Bio { get; set; } = "";

    [Display(Name = "Tam metin / Sunum taslağı (PDF, DOCX)")]
    public IFormFile? Document { get; set; }
}

public class TrackQueryVm
{
    [Required(ErrorMessage = "Takip kodu zorunludur."), Display(Name = "Takip Kodu")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    public ConferenceApplication? Result { get; set; }
    public bool Searched { get; set; }
}

public class ContactVm
{
    [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(120)] public string Name { get; set; } = "";
    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Konu zorunludur."), StringLength(160)] public string Subject { get; set; } = "";
    [Required(ErrorMessage = "Mesaj zorunludur."), StringLength(3000, MinimumLength = 10, ErrorMessage = "Mesaj en az 10 karakter olmalıdır.")] public string Message { get; set; } = "";
    public string? Website { get; set; }
}

public class LoginVm
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur."), Display(Name = "Kullanıcı Adı")] public string UserName { get; set; } = "";
    [Required(ErrorMessage = "Şifre zorunludur."), DataType(DataType.Password), Display(Name = "Şifre")] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}

public class DashboardVm
{
    public int Total { get; set; }
    public int Speakers { get; set; }
    public int Attendees { get; set; }
    public int Pending { get; set; }
    public int Accepted { get; set; }
    public int UnreadMessages { get; set; }
    public int Subscribers { get; set; }
    public int Capacity { get; set; }
    public Dictionary<ApplicationStatus, int> ByStatus { get; set; } = new();
    public List<(string Name, string Color, int Count)> ByTrack { get; set; } = new();
    public List<(DateTime Day, int Count)> Daily { get; set; } = new();
    public List<(string Name, int Count)> ByCategory { get; set; } = new();
    public List<ConferenceApplication> Latest { get; set; } = new();
}

public class ApplicationListVm
{
    public List<ConferenceApplication> Items { get; set; } = new();
    public List<Track> Tracks { get; set; } = new();
    public string? Q { get; set; }
    public ApplicationType? Type { get; set; }
    public ApplicationStatus? Status { get; set; }
    public int? TrackId { get; set; }
    public string Sort { get; set; } = "new";
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class StatusUpdateVm
{
    public int Id { get; set; }
    public ApplicationStatus Status { get; set; }
    [Range(0, 10)] public int? ReviewScore { get; set; }
    [StringLength(2000)] public string? AdminNote { get; set; }
    [StringLength(1000)] public string? MessageToApplicant { get; set; }
    public bool NotifyApplicant { get; set; } = true;
}

public class SessionEditVm
{
    public int Id { get; set; }
    [Range(1, 3)] public int Day { get; set; } = 1;
    [Required(ErrorMessage = "Başlangıç saati zorunludur.")] public string StartTime { get; set; } = "09:00";
    [Required(ErrorMessage = "Bitiş saati zorunludur.")] public string EndTime { get; set; } = "10:00";
    [Required(ErrorMessage = "Başlık zorunludur."), StringLength(200)] public string Title { get; set; } = "";
    [StringLength(2000)] public string? Description { get; set; }
    public SessionFormat Format { get; set; } = SessionFormat.Ders;
    [StringLength(80)] public string? Room { get; set; }
    [Range(1, 10000)] public int? Capacity { get; set; }
    public int? TrackId { get; set; }
    public int? SpeakerId { get; set; }
}
