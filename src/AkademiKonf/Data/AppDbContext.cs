using AkademiKonf.Models;
using Microsoft.EntityFrameworkCore;

namespace AkademiKonf.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Speaker> Speakers => Set<Speaker>();
    public DbSet<ProgramSession> Sessions => Set<ProgramSession>();
    public DbSet<ConferenceApplication> Applications => Set<ConferenceApplication>();
    public DbSet<ApplicationLog> ApplicationLogs => Set<ApplicationLog>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<NewsletterSubscriber> Subscribers => Set<NewsletterSubscriber>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Track>().HasIndex(x => x.Slug).IsUnique();
        b.Entity<Speaker>().HasIndex(x => x.Slug).IsUnique();
        b.Entity<Speaker>().HasOne(x => x.Track).WithMany(t => t.Speakers).OnDelete(DeleteBehavior.SetNull);

        // SQLite TimeSpan ile sıralama yapamadığı için tick (long) olarak saklıyoruz.
        b.Entity<ProgramSession>().Property(x => x.StartTime).HasConversion<long>();
        b.Entity<ProgramSession>().Property(x => x.EndTime).HasConversion<long>();
        b.Entity<ProgramSession>().HasOne(x => x.Track).WithMany(t => t.Sessions).OnDelete(DeleteBehavior.SetNull);
        b.Entity<ProgramSession>().HasOne(x => x.Speaker).WithMany(s => s.Sessions).OnDelete(DeleteBehavior.SetNull);

        b.Entity<ConferenceApplication>().HasIndex(x => x.TrackingCode).IsUnique();
        b.Entity<ConferenceApplication>().HasIndex(x => x.Email);
        b.Entity<ConferenceApplication>().HasIndex(x => new { x.Type, x.Status });
        b.Entity<ConferenceApplication>().HasOne(x => x.Track).WithMany().OnDelete(DeleteBehavior.SetNull);
        b.Entity<ApplicationLog>().HasOne(x => x.Application).WithMany(a => a.Logs).OnDelete(DeleteBehavior.Cascade);

        b.Entity<NewsletterSubscriber>().HasIndex(x => x.Email).IsUnique();
        b.Entity<AdminUser>().HasIndex(x => x.UserName).IsUnique();
    }
}
