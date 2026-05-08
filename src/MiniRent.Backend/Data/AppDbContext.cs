using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Models;
using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<RentalRecord> RentalRecords { get; set; } = null!;
    public DbSet<RentalInquiry> RentalInquiries { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<PropertyFeedback> PropertyFeedbacks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global Query Filters
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Property>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<RentalRecord>().HasQueryFilter(r => !r.IsDeleted);
        modelBuilder.Entity<RentalInquiry>().HasQueryFilter(i => !i.IsDeleted);
        modelBuilder.Entity<Notification>().HasQueryFilter(n => !n.IsDeleted);
        modelBuilder.Entity<PropertyFeedback>().HasQueryFilter(f => !f.IsDeleted);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(200);
            entity.Property(u => u.Role).HasConversion<string>();
        });

        // Property
        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasIndex(p => p.Address);
            entity.HasIndex(p => p.MonthlyRent);
            entity.Property(p => p.Title).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Address).IsRequired().HasMaxLength(500);
            entity.Property(p => p.MonthlyRent).HasColumnType("decimal(18,2)");
            entity.Property(p => p.Status).HasConversion<string>();
        });

        // RentalRecord
        modelBuilder.Entity<RentalRecord>(entity =>
        {
            entity.HasIndex(r => r.TenantName);
            entity.Property(r => r.TenantName).IsRequired().HasMaxLength(200);
            entity.Property(r => r.TenantPhone).IsRequired().HasMaxLength(50);
            entity.Property(r => r.Deposit).HasColumnType("decimal(18,2)");
            entity.Property(r => r.MonthlyRent).HasColumnType("decimal(18,2)");
            
            entity.HasOne(r => r.Property)
                .WithMany(p => p.RentalRecords)
                .HasForeignKey(r => r.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.TenantId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // RentalInquiry
        modelBuilder.Entity<RentalInquiry>(entity =>
        {
            entity.Property(i => i.Name).IsRequired().HasMaxLength(200);
            entity.Property(i => i.Email).IsRequired().HasMaxLength(200);
            entity.Property(i => i.Phone).IsRequired().HasMaxLength(50);
            entity.Property(i => i.Status).HasConversion<string>();

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(i => i.TenantId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Notification
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(n => n.Title).IsRequired().HasMaxLength(200);
            entity.Property(n => n.Message).IsRequired().HasMaxLength(1000);
            entity.Property(n => n.Type).HasConversion<string>();

            entity.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PropertyFeedback
        modelBuilder.Entity<PropertyFeedback>(entity =>
        {
            entity.Property(f => f.Comment).IsRequired().HasMaxLength(1000);

            entity.HasOne(f => f.Tenant)
                .WithMany()
                .HasForeignKey(f => f.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = adminId,
            Username = "admin",
            PasswordHash = "$2a$11$n11oKezDxRertiquy12BneZpMG9WQW7SwpANr.pb21JpC/cqye.gy", // Admin@123
            FullName = "System Administrator",
            Role = UserRole.Admin,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "system",
            Email = "",
            Phone = ""
        });
    }
}
