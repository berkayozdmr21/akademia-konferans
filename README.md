<div align="center">

# AKADEMİA 2027

### Akademik Konferans Başvuru ve Yönetim Sistemi

Akademisyenlerin **ders verdiği**, araştırmacıların fikirlerini paylaştığı uluslararası bir konferans için
tanıtım sitesi, çok adımlı başvuru formları, başvuru takibi ve tam kapsamlı yönetim paneli.

![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-SQLite-003B57?logo=sqlite&logoColor=white)
![JavaScript](https://img.shields.io/badge/Vanilla-JS%20%2B%20CSS-F7DF1E?logo=javascript&logoColor=black)

<img src="docs/screenshots/01-hero.jpg" alt="Ana sayfa" width="100%" />

</div>

---

## İçindekiler
- [Öne çıkanlar](#öne-çıkanlar)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Özellikler](#özellikler)
- [Kurulum ve çalıştırma](#kurulum-ve-çalıştırma)
- [Yapılandırma](#yapılandırma)
- [REST API](#rest-api)
- [Güvenlik](#güvenlik)
- [Proje yapısı](#proje-yapısı)

## Öne çıkanlar

- 🏛️ **Kurumsal ve sade arayüz:** kâğıt beyazı zemin, bordo ve aşı boyası vurgular, Source Serif 4 + IBM Plex tipografi; uzun form doldurmada göz yormayan, resmî başvuru sistemine uygun tasarım. Hiçbir harici CSS/JS kütüphanesi yok.
- ✨ **Ölçülü animasyonlar:** satır satır yükselen başlık, canlı geri sayım, sayarak artan istatistikler, kaydırınca beliren bölümler, hafif eğilen konuşmacı kartları, sekme geçişleri, başvuru sonrası kutlama efekti.
- 📝 **Çok adımlı başvuru sihirbazı:** adım adım doğrulama, karakter sayaçları, sürükle-bırak dosya yükleme, gönderim öncesi önizleme.
- 🔎 **Başvuru takibi:** takip kodu + e-posta ile durum, ilerleme çubuğu ve kurul mesajları.
- 🛠️ **Yönetim paneli:** grafikli genel bakış, filtreleme, toplu işlemler, hakem puanı, CSV dışa aktarma, tek tıkla programa aktarma.
- 📱 **Tam mobil uyum** ve `prefers-reduced-motion` desteği.

## Ekran görüntüleri

### Tanıtım sitesi

| Konferans hakkında | Oturum alanları |
|:---:|:---:|
| <img src="docs/screenshots/02-hakkinda.jpg" alt="Hakkında" /> | <img src="docs/screenshots/03-alanlar.jpg" alt="Oturum alanları" /> |
| **Ana konuşmacılar** | **Program önizleme** |
| <img src="docs/screenshots/04-konusmacilar.jpg" alt="Konuşmacılar" /> | <img src="docs/screenshots/05-program-onizleme.jpg" alt="Program önizleme" /> |
| **Önemli tarihler** | **Konuşmacı detay sayfası** |
| <img src="docs/screenshots/06-tarihler.jpg" alt="Önemli tarihler" /> | <img src="docs/screenshots/08-konusmaci-detay.jpg" alt="Konuşmacı detay" /> |

<p align="center"><b>Üç günlük ders programı (gün sekmeleri + format/alan filtreleri)</b></p>
<img src="docs/screenshots/07-program.jpg" alt="Program" width="100%" />

### Başvuru süreci

| 1. Başvuru türü seçimi | 2. Çok adımlı konuşmacı formu |
|:---:|:---:|
| <img src="docs/screenshots/09-basvuru-secimi.jpg" alt="Başvuru seçimi" /> | <img src="docs/screenshots/10-konusmaci-formu.jpg" alt="Konuşmacı formu" /> |
| **3. Başvuru tamamlandı (takip kodu + konfeti)** | **4. Başvuru takibi** |
| <img src="docs/screenshots/11-basvuru-tamamlandi.jpg" alt="Başvuru tamamlandı" /> | <img src="docs/screenshots/12-basvuru-takip.jpg" alt="Başvuru takibi" /> |

### Yönetim paneli

<img src="docs/screenshots/14-yonetim-panel.jpg" alt="Yönetim paneli genel bakış" width="100%" />

| Başvuru listesi | Başvuru değerlendirme |
|:---:|:---:|
| <img src="docs/screenshots/15-yonetim-basvurular.jpg" alt="Başvurular" /> | <img src="docs/screenshots/16-yonetim-basvuru-detay.jpg" alt="Başvuru detay" /> |
| **Program yönetimi** | **Yönetici girişi** |
| <img src="docs/screenshots/17-yonetim-program.jpg" alt="Program yönetimi" /> | <img src="docs/screenshots/13-yonetim-giris.jpg" alt="Giriş" /> |

### Mobil

<p align="center">
  <img src="docs/screenshots/18-mobil-ana-sayfa.jpg" alt="Mobil ana sayfa" width="300" />
  &nbsp;&nbsp;&nbsp;
  <img src="docs/screenshots/19-mobil-form.jpg" alt="Mobil başvuru formu" width="300" />
</p>

## Özellikler

### Herkese açık site
| Sayfa | Açıklama |
|---|---|
| **Ana sayfa** | Hero + geri sayım + kontenjan, kurum şeridi, istatistikler, hakkında, 6 oturum alanı, ana konuşmacılar, sekmeli program önizlemesi, başvuru adımları, önemli tarihler, mekân, SSS, CTA |
| **Konuşmacılar** | Alan filtresi, detay sayfası (biyografi, oturumlar, aynı alandan konuşmacılar) |
| **Program** | 3 gün sekmesi, format ve alan filtreleri, JSON dışa aktarma |
| **Konuşmacı başvurusu** | 4 adım: kişisel bilgiler → alan, format, başlık, özet → süre, seviye, biyografi, PDF/DOCX → önizleme + KVKK |
| **Katılımcı başvurusu** | 3 adım: kişisel bilgiler → günler, ilgi alanı, sertifika, konaklama → önizleme + KVKK |
| **Başvuru takibi** | Kod + e-posta ile durum, ilerleme çubuğu, zaman çizelgesi, başvuruyu geri çekme |
| **İletişim, bülten, KVKK** | İletişim formu, bülten aboneliği, aydınlatma metni, özel 404/hata sayfaları |

Her başvuruya benzersiz bir takip kodu (`KN27-XXXXXX` konuşmacı, `KT27-XXXXXX` katılımcı) verilir ve onay e-postası gönderilir.

### Yönetim paneli (`/yonetim`)
- **Genel bakış:** KPI kartları, 14 günlük başvuru grafiği, durum halka grafiği, alan ve kategori dağılımları.
- **Başvurular:** arama, tür/durum/alan filtresi, sıralama, sayfalama, toplu durum güncelleme (+ e-posta bildirimi), Excel uyumlu CSV.
- **Başvuru detayı:** durum değiştirme, 0–10 hakem puanı, dahili not, başvurana mesaj, ek dosya indirme, işlem geçmişi.
- **Programa aktarma:** kabul edilen öneriden tek tıkla konuşmacı profili + program oturumu oluşturma.
- **Konuşmacı & program yönetimi:** tam CRUD, aynı salonda saat çakışması kontrolü.
- **Mesajlar & bülten aboneleri**, şifre değiştirme.

## Kurulum ve çalıştırma

**Gereksinim:** [.NET 6 SDK](https://dotnet.microsoft.com/download) veya üzeri.

```bash
git clone https://github.com/berkayozdmr21/akademia-konferans.git
cd akademia-konferans
dotnet run --project src/AkademiKonf
```

Tarayıcıda **http://localhost:5192** adresini açın (`dotnet run` varsayılan profilde ayrıca `https://localhost:7109` de açar).

İlk çalıştırmada SQLite veritabanı otomatik oluşturulur; örnek oturum alanları, konuşmacılar ve program yüklenir.
Geliştirme ortamında panelin boş görünmemesi için örnek başvurular da eklenir.

**Yönetim paneli:** `/yonetim` → kullanıcı adı `admin`, şifre `appsettings.Development.json` içindeki `Admin:Password`.
İlk girişten sonra şifreyi panelden değiştirin.

## Yapılandırma

Tüm ayarlar `src/AkademiKonf/appsettings.json` dosyasındadır.

| Bölüm | Açıklama |
|---|---|
| `Conference` | Konferans adı, tarihler, son başvuru tarihleri, mekân, iletişim bilgileri, katılımcı kontenjanı |
| `Admin` | İlk yönetici hesabı (yalnızca veritabanı boşken oluşturulur). `Password` boşsa rastgele şifre üretilip loga yazılır |
| `Smtp` | `Host` doluysa e-postalar SMTP ile gönderilir; boşsa `App_Data/mails/` klasörüne HTML olarak kaydedilir |
| `ConnectionStrings:Default` | SQLite bağlantı dizesi |
| `SeedDemoApplications` | `true` ise örnek başvurular eklenir |

Üretimde gizli değerleri ortam değişkenleriyle verin: `Admin__Password`, `Smtp__Password` vb.

## REST API

| Uç nokta | Açıklama |
|---|---|
| `GET /api/konferans` | Konferans bilgileri ve başvuru tarihleri |
| `GET /api/alanlar` | Oturum alanları |
| `GET /api/konusmacilar` | Yayındaki konuşmacılar |
| `GET /api/program?gun=1` | Program (gün filtresi isteğe bağlı) |
| `GET /api/istatistik` | Özet sayılar |
| `POST /api/bulten` | Bülten aboneliği — `{ "email": "..." }` (antiforgery başlığı gerekir) |

## Güvenlik

- Tüm POST isteklerinde **CSRF (antiforgery)** doğrulaması
- Çerez tabanlı kimlik doğrulama, **PBKDF2** şifre hash'i, **kaba kuvvet koruması** (5 hatalı deneme → 5 dk kilit)
- Sunucu taraflı model doğrulama + bot tuzağı (honeypot) alanları
- Dosya yüklemede uzantı **ve içerik imzası** kontrolü, dosyalar `wwwroot` dışında saklanır
- Güvenlik başlıkları: `X-Frame-Options`, `X-Content-Type-Options`, `Referrer-Policy`, `Permissions-Policy`
- Takip sayfası yalnızca kod **ve** e-posta eşleştiğinde bilgi gösterir; dahili notlar başvurana gizlidir

## Proje yapısı

```
src/AkademiKonf/
├── Controllers/
│   ├── HomeController.cs        Tanıtım, konuşmacılar, program, iletişim
│   ├── ApplyController.cs       Başvuru formları, takip, geri çekme
│   ├── AdminController.cs       Yönetim paneli
│   └── Api/PublicApiController.cs
├── Data/                        AppDbContext, DbSeeder (örnek veriler)
├── Models/                      Varlıklar ve enum'lar
├── Services/                    E-posta, dosya depolama, giriş sınırlayıcı, ikonlar
├── ViewModels/                  Form modelleri ve doğrulama kuralları
├── Views/                       Razor görünümleri (Home, Apply, Admin, Shared)
└── wwwroot/                     site.css, admin.css, site.js, admin.js
```

> Konuşmacılar, program ve örnek başvurular kurgusal tanıtım verileridir; yönetim panelinden düzenlenebilir.
