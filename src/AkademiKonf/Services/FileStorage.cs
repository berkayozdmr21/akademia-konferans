namespace AkademiKonf.Services;

/// <summary>
/// Yüklenen dosyaları wwwroot DIŞINDA (App_Data/uploads) saklar, uzantı + içerik imzası kontrolü yapar.
/// </summary>
public class FileStorage
{
    public const long MaxBytes = 10 * 1024 * 1024;
    private static readonly Dictionary<string, byte[]> Signatures = new()
    {
        [".pdf"] = new byte[] { 0x25, 0x50, 0x44, 0x46 },   // %PDF
        [".docx"] = new byte[] { 0x50, 0x4B, 0x03, 0x04 },  // ZIP (PK..)
    };

    private readonly string _root;

    public FileStorage(IWebHostEnvironment env)
    {
        _root = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
        Directory.CreateDirectory(_root);
    }

    public string? Validate(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        if (file.Length > MaxBytes) return "Dosya boyutu en fazla 10 MB olabilir.";
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Signatures.TryGetValue(ext, out var sig)) return "Yalnızca PDF veya DOCX dosyası yükleyebilirsiniz.";
        using var s = file.OpenReadStream();
        var head = new byte[sig.Length];
        if (s.Read(head, 0, head.Length) != head.Length || !head.SequenceEqual(sig))
            return "Dosya içeriği uzantısıyla uyuşmuyor.";
        return null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var fs = File.Create(Path.Combine(_root, name));
        await file.CopyToAsync(fs);
        return name;
    }

    public string? GetPath(string? storedName)
    {
        if (string.IsNullOrEmpty(storedName) || storedName.Contains("..") || storedName.Contains('/') || storedName.Contains('\\'))
            return null;
        var p = Path.Combine(_root, storedName);
        return File.Exists(p) ? p : null;
    }

    public void Delete(string? storedName)
    {
        var p = GetPath(storedName);
        if (p != null) File.Delete(p);
    }
}

/// <summary>Kaba kuvvet saldırılarına karşı basit, bellek içi giriş denemesi sınırlayıcı.</summary>
public class LoginThrottle
{
    private readonly Dictionary<string, (int Count, DateTime Until)> _state = new();
    private readonly object _lock = new();
    private const int MaxAttempts = 5;
    private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(5);

    public bool IsLocked(string key, out TimeSpan remaining)
    {
        lock (_lock)
        {
            remaining = TimeSpan.Zero;
            if (_state.TryGetValue(key, out var s) && s.Count >= MaxAttempts && s.Until > DateTime.UtcNow)
            {
                remaining = s.Until - DateTime.UtcNow;
                return true;
            }
            return false;
        }
    }

    public void Fail(string key)
    {
        lock (_lock)
        {
            _state.TryGetValue(key, out var s);
            if (s.Until < DateTime.UtcNow && s.Count >= MaxAttempts) s = (0, DateTime.MinValue);
            _state[key] = (s.Count + 1, DateTime.UtcNow.Add(LockTime));
        }
    }

    public void Reset(string key)
    {
        lock (_lock) _state.Remove(key);
    }
}
