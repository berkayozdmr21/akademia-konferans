using System.Net;
using System.Net.Mail;
using System.Text.Encodings.Web;
using AkademiKonf.Models;
using Microsoft.Extensions.Options;

namespace AkademiKonf.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody);
}

/// <summary>
/// SMTP ayarlıysa gerçek e-posta gönderir; değilse e-postayı App_Data/mails klasörüne .html olarak yazar.
/// Böylece geliştirme ortamında gönderilen tüm e-postalar incelenebilir.
/// </summary>
public class EmailService : IEmailService
{
    private readonly SmtpOptions _smtp;
    private readonly ILogger<EmailService> _log;
    private readonly string _outbox;

    public EmailService(IOptions<SmtpOptions> smtp, ILogger<EmailService> log, IWebHostEnvironment env)
    {
        _smtp = smtp.Value;
        _log = log;
        _outbox = Path.Combine(env.ContentRootPath, "App_Data", "mails");
    }

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(_smtp.Host))
            {
                using var client = new SmtpClient(_smtp.Host, _smtp.Port) { EnableSsl = _smtp.EnableSsl };
                if (!string.IsNullOrWhiteSpace(_smtp.UserName))
                    client.Credentials = new NetworkCredential(_smtp.UserName, _smtp.Password);
                using var msg = new MailMessage
                {
                    From = new MailAddress(_smtp.FromAddress, _smtp.FromName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                msg.To.Add(to);
                await client.SendMailAsync(msg);
                _log.LogInformation("E-posta gönderildi: {To} - {Subject}", to, subject);
            }
            else
            {
                Directory.CreateDirectory(_outbox);
                var safe = string.Concat(to.Where(c => char.IsLetterOrDigit(c) || c is '.' or '@' or '-'));
                var file = Path.Combine(_outbox, $"{DateTime.Now:yyyyMMdd-HHmmss-fff}_{safe}.html");
                await File.WriteAllTextAsync(file, $"<!-- To: {to} | Subject: {subject} -->\n{htmlBody}");
                _log.LogInformation("SMTP tanımlı değil, e-posta dosyaya yazıldı: {File}", file);
            }
        }
        catch (Exception ex)
        {
            // E-posta hatası başvuruyu engellememeli.
            _log.LogError(ex, "E-posta gönderilemedi: {To}", to);
        }
    }
}

public static class EmailTemplates
{
    private static string E(string? s) => HtmlEncoder.Default.Encode(s ?? "");

    private static string Wrap(ConferenceOptions c, string title, string body) => $@"<!DOCTYPE html>
<html lang=""tr""><body style=""margin:0;background:#f3efe8;font-family:Segoe UI,Arial,sans-serif;color:#1f2328"">
<table width=""100%"" cellpadding=""0"" cellspacing=""0""><tr><td align=""center"" style=""padding:32px 12px"">
<table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border:1px solid #e4dfd5;border-top:4px solid #7a1e2c;border-radius:6px;overflow:hidden"">
<tr><td style=""padding:26px 32px 20px;border-bottom:1px solid #e4dfd5"">
<div style=""font-size:12px;letter-spacing:3px;color:#7a1e2c;font-weight:700;text-transform:uppercase"">{E(c.Name)}</div>
<div style=""font-family:Georgia,serif;font-size:24px;font-weight:600;color:#1f2328;margin-top:6px"">{E(title)}</div></td></tr>
<tr><td style=""padding:28px 32px;font-size:15px;line-height:1.65"">{body}</td></tr>
<tr><td style=""padding:18px 32px;font-size:12px;color:#868a90;background:#faf8f4;border-top:1px solid #e4dfd5"">
{E(c.FullName)} · {E(c.DateRangeText)} · {E(c.Venue)}, {E(c.City)}</td></tr>
</table></td></tr></table></body></html>";

    public static string Received(ConferenceOptions c, ConferenceApplication a, string trackUrl) => Wrap(c,
        "Başvurunuz alındı",
        $@"<p>Sayın {E(a.DisplayName)},</p>
<p><b>{E(c.Name)}</b> için <b>{E(a.Type.DisplayName())}</b> başvurunuz başarıyla alınmıştır.</p>
<p style=""font-size:13px;color:#565b62;margin-bottom:4px"">Başvuru takip kodunuz</p>
<div style=""display:inline-block;font-family:Consolas,monospace;font-size:26px;font-weight:700;letter-spacing:3px;color:#7a1e2c;padding:8px 16px;border:1px solid #e4dfd5;border-left:4px solid #a8741a;background:#faf8f4"">{E(a.TrackingCode)}</div>
{(a.SessionTitle != null ? $"<p>Önerilen oturum: <i>{E(a.SessionTitle)}</i></p>" : "")}
<p>Başvurunuzun durumunu dilediğiniz zaman <a style=""color:#7a1e2c"" href=""{E(trackUrl)}"">başvuru takip sayfasından</a> izleyebilirsiniz.</p>
<p>Saygılarımızla,<br/>Düzenleme Kurulu</p>");

    public static string StatusChanged(ConferenceOptions c, ConferenceApplication a, string trackUrl, string? note) => Wrap(c,
        $"Başvuru durumu: {a.Status.DisplayName()}",
        $@"<p>Sayın {E(a.DisplayName)},</p>
<p><b>{E(a.TrackingCode)}</b> kodlu başvurunuzun durumu <b>{E(a.Status.DisplayName())}</b> olarak güncellenmiştir.</p>
{(string.IsNullOrWhiteSpace(note) ? "" : $"<blockquote style=\"border-left:3px solid #7a1e2c;margin:16px 0;padding:10px 14px;color:#34383e;background:#faf8f4\">{E(note)}</blockquote>")}
<p>Ayrıntılar için <a style=""color:#7a1e2c"" href=""{E(trackUrl)}"">başvuru takip sayfasını</a> ziyaret edebilirsiniz.</p>
<p>Saygılarımızla,<br/>Düzenleme Kurulu</p>");
}
