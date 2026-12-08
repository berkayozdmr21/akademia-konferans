namespace AkademiKonf.Services;

public class ConferenceOptions
{
    public const string Section = "Conference";

    public string Name { get; set; } = "AKADEMİA 2027";
    public string FullName { get; set; } = "Uluslararası Bilim, Teknoloji ve Gelecek Konferansı";
    public string Theme { get; set; } = "Bilginin Yeni Mimarisi";
    public string Edition { get; set; } = "5.";
    public DateTime StartDate { get; set; } = new(2027, 5, 12, 9, 0, 0);
    public DateTime EndDate { get; set; } = new(2027, 5, 14, 18, 0, 0);
    public DateTime SpeakerDeadline { get; set; } = new(2027, 2, 28, 23, 59, 0);
    public DateTime AttendeeDeadline { get; set; } = new(2027, 4, 30, 23, 59, 0);
    public DateTime NotificationDate { get; set; } = new(2027, 3, 21);
    public string Venue { get; set; } = "Haliç Kongre Merkezi";
    public string VenueAddress { get; set; } = "Sütlüce, Karaağaç Cd. No:1, 34445 Beyoğlu / İstanbul";
    public string City { get; set; } = "İstanbul";
    public string ContactEmail { get; set; } = "iletisim@akademia-konf.org";
    public string ContactPhone { get; set; } = "+90 212 000 00 00";
    public int AttendeeCapacity { get; set; } = 1200;

    public bool SpeakerCallOpen => DateTime.Now <= SpeakerDeadline;
    public bool AttendeeCallOpen => DateTime.Now <= AttendeeDeadline;

    public string DateRangeText
    {
        get
        {
            var tr = new System.Globalization.CultureInfo("tr-TR");
            return StartDate.Month == EndDate.Month
                ? $"{StartDate.Day}–{EndDate.Day} {EndDate.ToString("MMMM yyyy", tr)}"
                : $"{StartDate.ToString("d MMMM", tr)} – {EndDate.ToString("d MMMM yyyy", tr)}";
        }
    }

    public DateTime DayDate(int day) => StartDate.Date.AddDays(day - 1);
}

public class SmtpOptions
{
    public const string Section = "Smtp";
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string FromAddress { get; set; } = "no-reply@akademia-konf.org";
    public string FromName { get; set; } = "AKADEMİA 2027";
}
