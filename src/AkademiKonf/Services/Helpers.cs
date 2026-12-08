using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using AkademiKonf.Models;

namespace AkademiKonf.Services;

public static class EnumExtensions
{
    public static string DisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }

    public static string CssClass(this ApplicationStatus s) => s switch
    {
        ApplicationStatus.Alindi => "st-new",
        ApplicationStatus.Incelemede => "st-review",
        ApplicationStatus.Kabul => "st-ok",
        ApplicationStatus.Yedek => "st-wait",
        ApplicationStatus.Ret => "st-no",
        _ => "st-muted"
    };
}

public static class Slug
{
    public static string Create(string text)
    {
        var map = new Dictionary<char, string>
        {
            ['ç'] = "c", ['ğ'] = "g", ['ı'] = "i", ['İ'] = "i", ['ö'] = "o", ['ş'] = "s", ['ü'] = "u",
            ['Ç'] = "c", ['Ğ'] = "g", ['Ö'] = "o", ['Ş'] = "s", ['Ü'] = "u"
        };
        var sb = new StringBuilder();
        foreach (var ch in text.Trim())
        {
            if (map.TryGetValue(ch, out var r)) sb.Append(r);
            else if (char.IsLetterOrDigit(ch) && ch < 128) sb.Append(char.ToLowerInvariant(ch));
            else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
        }
        return sb.ToString().Trim('-');
    }
}

public static class TrackingCode
{
    // Karıştırılabilecek karakterler (0/O, 1/I) çıkarıldı.
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string New(ApplicationType type)
    {
        var prefix = type == ApplicationType.Konusmaci ? "KN" : "KT";
        var chars = new char[6];
        for (int i = 0; i < chars.Length; i++)
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        return $"{prefix}27-{new string(chars)}";
    }

    public static string Normalize(string? code) =>
        (code ?? "").Trim().ToUpperInvariant().Replace(" ", "");
}

public static class Fmt
{
    public static readonly CultureInfo Tr = new("tr-TR");
    public static string Date(DateTime d) => d.ToString("d MMMM yyyy", Tr);
    public static string DateTime(DateTime utc) => utc.ToLocalTime().ToString("d MMM yyyy, HH:mm", Tr);
    public static string Time(TimeSpan t) => t.ToString(@"hh\:mm");
    public static string DayName(DateTime d) => d.ToString("dddd", Tr);
}
