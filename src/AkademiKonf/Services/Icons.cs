using Microsoft.AspNetCore.Html;

namespace AkademiKonf.Services;

/// <summary>Satır içi SVG ikon seti (dış bağımlılık yok).</summary>
public static class Icons
{
    private static readonly Dictionary<string, string> Paths = new()
    {
        ["arrow"] = "<path d='M5 12h14M13 6l6 6-6 6'/>",
        ["arrow-left"] = "<path d='M19 12H5M11 6l-6 6 6 6'/>",
        ["calendar"] = "<rect x='3' y='4.5' width='18' height='17' rx='3'/><path d='M3 9.5h18M8 2.5v4M16 2.5v4'/>",
        ["pin"] = "<path d='M12 21s-7-6.2-7-11.5a7 7 0 1 1 14 0C19 14.8 12 21 12 21z'/><circle cx='12' cy='9.5' r='2.5'/>",
        ["users"] = "<circle cx='9' cy='8' r='3.5'/><path d='M2.5 20c.8-3.6 3.4-5.5 6.5-5.5s5.7 1.9 6.5 5.5'/><circle cx='17' cy='9' r='2.5'/><path d='M16.5 14.6c2.4.2 4.2 1.8 5 4.4'/>",
        ["mic"] = "<rect x='9' y='2.5' width='6' height='12' rx='3'/><path d='M5 11a7 7 0 0 0 14 0M12 18v3.5M8.5 21.5h7'/>",
        ["book"] = "<path d='M4 4.5A2.5 2.5 0 0 1 6.5 2H20v16H6.5A2.5 2.5 0 0 0 4 20.5z'/><path d='M4 20.5A2.5 2.5 0 0 0 6.5 23H20v-5'/>",
        ["cap"] = "<path d='M2 9l10-5 10 5-10 5z'/><path d='M6 11v5c0 1.5 2.7 3 6 3s6-1.5 6-3v-5M22 9v6'/>",
        ["globe"] = "<circle cx='12' cy='12' r='9.5'/><path d='M2.5 12h19M12 2.5c2.6 2.8 3.9 6 3.9 9.5S14.6 18.7 12 21.5C9.4 18.7 8.1 15.5 8.1 12S9.4 5.3 12 2.5z'/>",
        ["spark"] = "<path d='M12 2.5l2.2 6.3 6.3 2.2-6.3 2.2L12 19.5l-2.2-6.3L3.5 11l6.3-2.2z'/><path d='M19 17l.8 2.2L22 20l-2.2.8L19 23l-.8-2.2L16 20l2.2-.8z'/>",
        ["award"] = "<circle cx='12' cy='9' r='6'/><path d='M8.5 14l-1.5 8 5-3 5 3-1.5-8'/>",
        ["upload"] = "<path d='M12 16V4M6.5 9.5L12 4l5.5 5.5'/><path d='M4 15v3.5A2.5 2.5 0 0 0 6.5 21h11a2.5 2.5 0 0 0 2.5-2.5V15'/>",
        ["search"] = "<circle cx='11' cy='11' r='7'/><path d='M20.5 20.5L16 16'/>",
        ["mail"] = "<rect x='2.5' y='4.5' width='19' height='15' rx='3'/><path d='M3 7l9 6.5L21 7'/>",
        ["phone"] = "<path d='M5 3.5h3.5l2 5-2.5 1.5a11 11 0 0 0 6 6l1.5-2.5 5 2V19a2 2 0 0 1-2 2A16.5 16.5 0 0 1 3 5.5a2 2 0 0 1 2-2z'/>",
        ["clock"] = "<circle cx='12' cy='12' r='9.5'/><path d='M12 7v5l3.5 2'/>",
        ["check"] = "<path d='M4.5 12.5l5 5L20 7'/>",
        ["copy"] = "<rect x='8' y='8' width='13' height='13' rx='3'/><path d='M16 8V5.5A2.5 2.5 0 0 0 13.5 3h-8A2.5 2.5 0 0 0 3 5.5v8A2.5 2.5 0 0 0 5.5 16H8'/>",
        ["door"] = "<path d='M14 3h4.5A2.5 2.5 0 0 1 21 5.5v13a2.5 2.5 0 0 1-2.5 2.5H14M10 17l5-5-5-5M15 12H3'/>",
        ["grid"] = "<rect x='3' y='3' width='7.5' height='7.5' rx='2'/><rect x='13.5' y='3' width='7.5' height='7.5' rx='2'/><rect x='3' y='13.5' width='7.5' height='7.5' rx='2'/><rect x='13.5' y='13.5' width='7.5' height='7.5' rx='2'/>",
        ["file"] = "<path d='M14 2.5H6.5A2.5 2.5 0 0 0 4 5v14a2.5 2.5 0 0 0 2.5 2.5h11A2.5 2.5 0 0 0 20 19V8.5z'/><path d='M14 2.5v6h6M8 13h8M8 17h5'/>",
        ["inbox"] = "<path d='M3 13.5l3-9h12l3 9v5A2.5 2.5 0 0 1 18.5 21h-13A2.5 2.5 0 0 1 3 18.5z'/><path d='M3 13.5h5l1.5 3h5l1.5-3h5'/>",
        ["logout"] = "<path d='M10 3H5.5A2.5 2.5 0 0 0 3 5.5v13A2.5 2.5 0 0 0 5.5 21H10M15 17l5-5-5-5M20 12H9'/>",
        ["download"] = "<path d='M12 4v12M6.5 10.5L12 16l5.5-5.5'/><path d='M4 17v1.5A2.5 2.5 0 0 0 6.5 21h11a2.5 2.5 0 0 0 2.5-2.5V17'/>",
        ["plus"] = "<path d='M12 5v14M5 12h14'/>",
        ["edit"] = "<path d='M4 20h4L19.5 8.5a2.8 2.8 0 0 0-4-4L4 16z'/><path d='M13.5 6.5l4 4'/>",
        ["trash"] = "<path d='M4 6.5h16M9.5 6.5V4h5v2.5M6 6.5l1 13a2 2 0 0 0 2 1.8h6a2 2 0 0 0 2-1.8l1-13'/>",
        ["key"] = "<circle cx='8' cy='15' r='4.5'/><path d='M11.5 12L20 3.5M16.5 7l3 3M14 9.5l2 2'/>",
        ["external"] = "<path d='M14 3h7v7M21 3l-9 9M18 14v5a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h5'/>",
        ["shield"] = "<path d='M12 2.5l8 3v6c0 5-3.5 8.8-8 10-4.5-1.2-8-5-8-10v-6z'/><path d='M8.5 12l2.5 2.5 4.5-5'/>",
        ["home"] = "<path d='M3 10.5L12 3l9 7.5V19a2 2 0 0 1-2 2h-4.5v-6h-5v6H5a2 2 0 0 1-2-2z'/>",
        // Alan ikonları
        ["yapay-zeka"] = "<rect x='5' y='5' width='14' height='14' rx='3'/><rect x='9' y='9' width='6' height='6' rx='1'/><path d='M9 2v3M15 2v3M9 19v3M15 19v3M2 9h3M2 15h3M19 9h3M19 15h3'/>",
        ["surdurulebilirlik"] = "<path d='M5 19c0-8 5-14 15-15-1 10-7 15-15 15z'/><path d='M5 19c3-4 6-7 10-9'/>",
        ["saglik"] = "<path d='M12 20.5S3 15 3 8.8A4.8 4.8 0 0 1 12 6a4.8 4.8 0 0 1 9 2.8C21 15 12 20.5 12 20.5z'/><path d='M7 12h2.5l1.5-2.5 2 5 1.5-2.5H17'/>",
        ["egitim"] = "<path d='M2 9l10-5 10 5-10 5z'/><path d='M6 11v5c0 1.5 2.7 3 6 3s6-1.5 6-3v-5'/>",
        ["sosyal-bilimler"] = "<circle cx='12' cy='5' r='2.5'/><circle cx='5' cy='18' r='2.5'/><circle cx='19' cy='18' r='2.5'/><path d='M12 7.5v4M12 11.5L6.5 16M12 11.5l5.5 4.5'/>",
        ["kuantum"] = "<circle cx='12' cy='12' r='2'/><ellipse cx='12' cy='12' rx='10' ry='4'/><ellipse cx='12' cy='12' rx='10' ry='4' transform='rotate(60 12 12)'/><ellipse cx='12' cy='12' rx='10' ry='4' transform='rotate(120 12 12)'/>",
    };

    public static IHtmlContent Get(string name, string? cls = null, double stroke = 1.7)
    {
        var p = Paths.TryGetValue(name, out var v) ? v : Paths["spark"];
        return new HtmlString($"<svg class=\"{cls}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"{stroke.ToString(System.Globalization.CultureInfo.InvariantCulture)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\">{p}</svg>");
    }
}
