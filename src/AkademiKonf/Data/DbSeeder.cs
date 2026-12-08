using AkademiKonf.Models;
using AkademiKonf.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AkademiKonf.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.EnsureCreatedAsync();

        // --- Yönetici hesabı ---
        if (!await db.AdminUsers.AnyAsync())
        {
            var user = new AdminUser
            {
                UserName = cfg["Admin:UserName"] ?? "admin",
                DisplayName = cfg["Admin:DisplayName"] ?? "Düzenleme Kurulu"
            };
            var pwd = cfg["Admin:Password"];
            if (string.IsNullOrWhiteSpace(pwd))
            {
                pwd = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12));
                log.LogWarning("Admin:Password tanımlı değil. Oluşturulan geçici şifre: {Pwd}", pwd);
            }
            user.PasswordHash = new PasswordHasher<AdminUser>().HashPassword(user, pwd);
            db.AdminUsers.Add(user);
            await db.SaveChangesAsync();
        }

        if (await db.Tracks.AnyAsync()) return;

        // --- Oturum alanları (track) ---
        var tracks = new List<Track>
        {
            new() { Name = "Yapay Zekâ ve Veri Bilimi", Slug = "yapay-zeka", Color = "#2f5577", SortOrder = 1,
                Description = "Büyük dil modelleri, açıklanabilir yapay zekâ, makine öğrenmesinin bilimsel keşifteki rolü." },
            new() { Name = "İklim ve Sürdürülebilirlik", Slug = "surdurulebilirlik", Color = "#2f6b4f", SortOrder = 2,
                Description = "İklim modellemesi, yenilenebilir enerji sistemleri, döngüsel ekonomi ve kentsel dayanıklılık." },
            new() { Name = "Sağlık ve Yaşam Bilimleri", Slug = "saglik", Color = "#8c3b47", SortOrder = 3,
                Description = "Hassas tıp, biyoinformatik, halk sağlığı ve dijital sağlık teknolojileri." },
            new() { Name = "Eğitim Bilimleri", Slug = "egitim", Color = "#a8741a", SortOrder = 4,
                Description = "Geleceğin üniversitesi, öğrenme bilimleri, dijital pedagoji ve ölçme-değerlendirme." },
            new() { Name = "Sosyal Bilimler ve Etik", Slug = "sosyal-bilimler", Color = "#5b4a7a", SortOrder = 5,
                Description = "Teknoloji etiği, toplum ve dijital dönüşüm, bilim politikası ve açık bilim." },
            new() { Name = "Kuantum ve Temel Bilimler", Slug = "kuantum", Color = "#9a5b2e", SortOrder = 6,
                Description = "Kuantum hesaplama, yeni malzemeler, astrofizik ve matematiksel modelleme." },
        };
        db.Tracks.AddRange(tracks);
        await db.SaveChangesAsync();
        Track T(string slug) => tracks.First(t => t.Slug == slug);

        // --- Konuşmacılar (örnek/kurgusal veriler — yönetim panelinden düzenlenebilir) ---
        Speaker S(string title, string name, string inst, string country, string exp, string tslug, bool key, int order, string bio) => new()
        {
            AcademicTitle = title, FullName = name, Slug = Slug.Create(name), Institution = inst, Country = country,
            Expertise = exp, Track = T(tslug), IsKeynote = key, SortOrder = order, Bio = bio
        };
        var speakers = new List<Speaker>
        {
            S("Prof. Dr.", "Elif Aydemir", "Orta Doğu Teknik Üniversitesi", "Türkiye", "Güvenilir ve Açıklanabilir Yapay Zekâ", "yapay-zeka", true, 1,
              "Yirmi yılı aşkın süredir makine öğrenmesi ve karar destek sistemleri üzerine çalışmaktadır. Açıklanabilir yapay zekâ alanında 120'den fazla hakemli yayını ve iki kitabı bulunmaktadır. Avrupa Araştırma Konseyi destekli bir projenin yürütücüsüdür."),
            S("Prof. Dr.", "Daniel Hartmann", "ETH Zürih", "İsviçre", "İklim Dinamikleri ve Yer Sistemi Modellemesi", "surdurulebilirlik", true, 2,
              "Yer sistemi modellemesi ve iklim projeksiyonları üzerine çalışan araştırma grubunu yönetmektedir. Hükümetlerarası iklim raporlarına katkı sunan yazarlar arasında yer almıştır."),
            S("Prof. Dr.", "Ayşe Nur Kaplan", "Hacettepe Üniversitesi", "Türkiye", "Hassas Tıp ve Genomik", "saglik", true, 3,
              "Genomik veriye dayalı kişiselleştirilmiş tedavi yaklaşımları geliştiren laboratuvarın kurucusudur. Nadir hastalıkların erken teşhisi üzerine ulusal çapta projeler yürütmektedir."),
            S("Prof. Dr.", "Kenji Watanabe", "Tokyo Üniversitesi", "Japonya", "Kuantum Bilgi Kuramı", "kuantum", true, 4,
              "Kuantum hata düzeltme ve kuantum algoritmaları üzerine öncü çalışmalarıyla tanınır. Uluslararası kuantum hesaplama girişimlerinde danışmanlık yapmaktadır."),
            S("Doç. Dr.", "Mert Yılmazer", "Boğaziçi Üniversitesi", "Türkiye", "Doğal Dil İşleme", "yapay-zeka", false, 5,
              "Düşük kaynaklı diller için dil modelleri ve Türkçe doğal dil işleme üzerine çalışmaktadır."),
            S("Dr. Öğr. Üyesi", "Zeynep Arslan", "İstanbul Teknik Üniversitesi", "Türkiye", "Akıllı Şehirler ve Enerji", "surdurulebilirlik", false, 6,
              "Kentsel enerji sistemlerinin optimizasyonu ve karbon-nötr şehir senaryoları üzerine araştırmalar yürütmektedir."),
            S("Prof. Dr.", "Sofia Marquez", "Barselona Üniversitesi", "İspanya", "Öğrenme Bilimleri", "egitim", false, 7,
              "Yükseköğretimde yapay zekâ destekli öğrenme deneyimleri ve öğretim tasarımı üzerine çalışmaktadır."),
            S("Doç. Dr.", "Can Erdoğan", "Ankara Üniversitesi", "Türkiye", "Teknoloji Felsefesi ve Etik", "sosyal-bilimler", false, 8,
              "Algoritmik karar sistemlerinin etik ve hukuki boyutları üzerine disiplinlerarası çalışmalar yapmaktadır."),
            S("Dr.", "Amira Haddad", "Kahire Amerikan Üniversitesi", "Mısır", "Halk Sağlığı Epidemiyolojisi", "saglik", false, 9,
              "Salgın modellemesi ve sağlık sistemlerinin dayanıklılığı üzerine çalışmaktadır."),
            S("Doç. Dr.", "Burak Şahin", "Bilkent Üniversitesi", "Türkiye", "Yoğun Madde Fiziği", "kuantum", false, 10,
              "Yeni nesil iki boyutlu malzemeler ve kuantum cihaz fiziği alanında çalışmaktadır."),
            S("Prof. Dr.", "Selin Öztürk", "Ege Üniversitesi", "Türkiye", "Ölçme ve Değerlendirme", "egitim", false, 11,
              "Uyarlanabilir testler ve eğitimde veri analitiği üzerine ulusal projeler yürütmektedir."),
            S("Dr.", "Lukas Becker", "Max Planck Enstitüsü", "Almanya", "Açık Bilim ve Bilim Politikası", "sosyal-bilimler", false, 12,
              "Açık erişim, araştırma verisi yönetimi ve bilimsel tekrarlanabilirlik üzerine çalışmaktadır."),
        };
        db.Speakers.AddRange(speakers);
        await db.SaveChangesAsync();
        Speaker P(string name) => speakers.First(s => s.FullName == name);

        // --- Program ---
        ProgramSession Ses(int day, string start, string end, string title, SessionFormat f, string room, Track? t = null, Speaker? s = null, string? desc = null, int? cap = null) => new()
        {
            Day = day, StartTime = TimeSpan.Parse(start), EndTime = TimeSpan.Parse(end), Title = title, Format = f,
            Room = room, Track = t, Speaker = s, Description = desc, Capacity = cap
        };
        db.Sessions.AddRange(
            // 1. Gün
            Ses(1, "08:30", "09:30", "Kayıt ve Karşılama Kahvesi", SessionFormat.Ara, "Fuaye"),
            Ses(1, "09:30", "10:00", "Açılış Töreni", SessionFormat.Keynote, "Ana Salon", desc: "Düzenleme kurulu ve onur konuklarının açılış konuşmaları."),
            Ses(1, "10:00", "11:00", "Güvenilir Yapay Zekâ: Bilimsel Keşfin Yeni Ortağı", SessionFormat.Keynote, "Ana Salon", T("yapay-zeka"), P("Elif Aydemir"),
                "Yapay zekâ sistemlerinin bilimsel yöntemde nasıl güvenilir bir ortak olabileceğini; açıklanabilirlik, doğrulanabilirlik ve sorumluluk ekseninde tartışan açılış dersi."),
            Ses(1, "11:00", "11:30", "Kahve Arası & Poster Oturumu I", SessionFormat.Ara, "Fuaye"),
            Ses(1, "11:30", "12:45", "Türkçe İçin Büyük Dil Modelleri: Ders", SessionFormat.Ders, "Salon A", T("yapay-zeka"), P("Mert Yılmazer"),
                "Düşük kaynaklı dillerde model eğitimi, veri kümesi oluşturma ve değerlendirme metriklerine uygulamalı bir giriş.", 180),
            Ses(1, "11:30", "12:45", "Karbon-Nötr Şehirler İçin Enerji Modelleri", SessionFormat.Ders, "Salon B", T("surdurulebilirlik"), P("Zeynep Arslan"), cap: 150),
            Ses(1, "12:45", "14:00", "Öğle Yemeği", SessionFormat.Ara, "Restoran"),
            Ses(1, "14:00", "15:30", "Yapay Zekâ Çağında Akademik Etik", SessionFormat.Panel, "Ana Salon", T("sosyal-bilimler"), P("Can Erdoğan"),
                "Akademik yazımda üretken yapay zekâ, intihal kavramının dönüşümü ve hakemlik süreçlerinin geleceği."),
            Ses(1, "15:45", "17:30", "Atölye: Python ile Tekrarlanabilir Araştırma", SessionFormat.Atolye, "Lab 1", T("sosyal-bilimler"), P("Lukas Becker"), cap: 40),
            Ses(1, "19:00", "21:30", "Hoş Geldiniz Resepsiyonu", SessionFormat.Ara, "Teras"),
            // 2. Gün
            Ses(2, "09:30", "10:30", "Gezegensel Sınırlar ve İklim Projeksiyonları", SessionFormat.Keynote, "Ana Salon", T("surdurulebilirlik"), P("Daniel Hartmann"),
                "İklim modellerinin bugünü ve yarını: belirsizliklerin bilimsel karar alma süreçlerine etkisi."),
            Ses(2, "10:45", "12:15", "Uyarlanabilir Öğrenme Ortamları: Ders", SessionFormat.Ders, "Salon A", T("egitim"), P("Sofia Marquez"), cap: 200),
            Ses(2, "10:45", "12:15", "Salgın Modellemesinde Yeni Yaklaşımlar", SessionFormat.Ders, "Salon B", T("saglik"), P("Amira Haddad"), cap: 150),
            Ses(2, "12:15", "13:30", "Öğle Yemeği & Poster Oturumu II", SessionFormat.Ara, "Restoran"),
            Ses(2, "13:30", "14:30", "Genomik Veriden Kişiye Özel Tedaviye", SessionFormat.Keynote, "Ana Salon", T("saglik"), P("Ayşe Nur Kaplan")),
            Ses(2, "14:45", "16:15", "Bildiri Oturumları: Yapay Zekâ & Sağlık", SessionFormat.Bildiri, "Salon A", T("yapay-zeka")),
            Ses(2, "14:45", "16:15", "Atölye: Eğitimde Veri Analitiği", SessionFormat.Atolye, "Lab 1", T("egitim"), P("Selin Öztürk"), cap: 40),
            Ses(2, "16:30", "17:30", "Genç Araştırmacılar Mentorluk Buluşması", SessionFormat.Panel, "Salon B"),
            // 3. Gün
            Ses(3, "09:30", "10:30", "Kuantum Üstünlüğünden Kuantum Faydasına", SessionFormat.Keynote, "Ana Salon", T("kuantum"), P("Kenji Watanabe"),
                "Kuantum bilgisayarların pratik problemlerde fayda sağlayacağı eşiğe ne kadar yakınız?"),
            Ses(3, "10:45", "12:00", "İki Boyutlu Malzemeler ve Kuantum Cihazlar", SessionFormat.Ders, "Salon A", T("kuantum"), P("Burak Şahin"), cap: 150),
            Ses(3, "10:45", "12:00", "Açık Bilim: Veriden Yayına", SessionFormat.Ders, "Salon B", T("sosyal-bilimler"), P("Lukas Becker"), cap: 150),
            Ses(3, "12:00", "13:15", "Öğle Yemeği", SessionFormat.Ara, "Restoran"),
            Ses(3, "13:15", "14:45", "Yuvarlak Masa: 2050'nin Üniversitesi", SessionFormat.Panel, "Ana Salon", T("egitim"), P("Sofia Marquez")),
            Ses(3, "15:00", "16:00", "En İyi Bildiri Ödülleri & Kapanış", SessionFormat.Keynote, "Ana Salon")
        );
        await db.SaveChangesAsync();

        // --- Geliştirme ortamı için örnek başvurular ---
        if (cfg.GetValue<bool>("SeedDemoApplications"))
        {
            var rnd = new Random(42);
            string[] names = { "Ahmet Kara", "Merve Çelik", "Emre Doğan", "Büşra Yıldız", "Oğuzhan Demir", "Ece Koç", "Hakan Aksoy",
                               "Gizem Polat", "Serkan Uçar", "Derya Tekin", "Kerem Aslan", "Nisa Güler", "Tolga Bulut", "İrem Sarı" };
            string[] insts = { "Ege Üniversitesi", "Dokuz Eylül Üniversitesi", "Gazi Üniversitesi", "Yıldız Teknik Üniversitesi",
                               "Sabancı Üniversitesi", "Atatürk Üniversitesi", "Koç Üniversitesi" };
            string[] titles = { "Arş. Gör.", "Dr. Öğr. Üyesi", "Doç. Dr.", "Prof. Dr.", "" };
            string[] proposals = { "Derin Öğrenme ile Erken Kanser Tespiti", "Kentsel Isı Adaları ve Yeşil Altyapı", "Ters Yüz Sınıf Modelinin Etkileri",
                                   "Kuantum Makine Öğrenmesine Giriş", "Algoritmik Önyargının Ölçülmesi", "Tarımda Uzaktan Algılama" };
            for (int i = 0; i < names.Length; i++)
            {
                var isSpeaker = i % 2 == 0;
                var a = new ConferenceApplication
                {
                    Type = isSpeaker ? ApplicationType.Konusmaci : ApplicationType.Katilimci,
                    TrackingCode = TrackingCode.New(isSpeaker ? ApplicationType.Konusmaci : ApplicationType.Katilimci),
                    AcademicTitle = titles[rnd.Next(titles.Length)],
                    FullName = names[i],
                    Email = Slug.Create(names[i]).Replace("-", ".") + "@ornek.edu.tr",
                    Institution = insts[rnd.Next(insts.Length)],
                    Department = "Mühendislik Fakültesi",
                    Country = "Türkiye", City = "İstanbul",
                    Category = (ParticipantCategory)rnd.Next(0, 5),
                    Status = (ApplicationStatus)rnd.Next(0, 5),
                    KvkkConsent = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 30)).AddHours(-rnd.Next(0, 23)),
                    AttendanceDays = isSpeaker ? null : "1,2,3",
                    Track = tracks[rnd.Next(tracks.Count)]
                };
                if (isSpeaker)
                {
                    a.SessionTitle = proposals[rnd.Next(proposals.Length)];
                    a.Abstract = "Bu çalışma, alandaki güncel yaklaşımları sistematik biçimde ele almakta ve katılımcılara uygulamalı bir çerçeve sunmayı amaçlamaktadır. Ders boyunca kuramsal temeller, örnek vaka analizleri ve açık araştırma soruları tartışılacaktır.";
                    a.Keywords = "yapay zekâ, yöntem, uygulama";
                    a.Format = rnd.Next(2) == 0 ? SessionFormat.Ders : SessionFormat.Atolye;
                    a.DurationMinutes = 60;
                    a.TargetAudience = "Orta";
                    a.Bio = "Alanında 10 yılı aşkın deneyime sahip araştırmacı.";
                    a.ReviewScore = rnd.Next(4, 10);
                }
                a.Logs.Add(new ApplicationLog { Action = "Başvuru alındı", CreatedAt = a.CreatedAt });
                db.Applications.Add(a);
            }
            await db.SaveChangesAsync();
        }
    }
}
