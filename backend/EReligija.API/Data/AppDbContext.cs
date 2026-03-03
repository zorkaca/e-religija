using EReligija.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EReligija.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Religion> Religions => Set<Religion>();
    public DbSet<ReligiousObject> ReligiousObjects => Set<ReligiousObject>();
    public DbSet<CeremonyType> CeremonyTypes => Set<CeremonyType>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Religion)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.ReligionId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<User>()
            .HasOne(u => u.ReligiousObject)
            .WithMany()
            .HasForeignKey(u => u.ReligiousObjectId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ReligiousObject>()
            .HasOne(ro => ro.Religion)
            .WithMany(r => r.ReligiousObjects)
            .HasForeignKey(ro => ro.ReligionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReligiousObject>()
            .HasOne(ro => ro.Clergyperson)
            .WithMany()
            .HasForeignKey(ro => ro.ClergypersonId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CeremonyType>()
            .HasOne(ct => ct.Religion)
            .WithMany(r => r.CeremonyTypes)
            .HasForeignKey(ct => ct.ReligionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.User)
            .WithMany(u => u.Appointments)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.ReligiousObject)
            .WithMany(ro => ro.Appointments)
            .HasForeignKey(a => a.ReligiousObjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.CeremonyType)
            .WithMany(ct => ct.Appointments)
            .HasForeignKey(a => a.CeremonyTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
