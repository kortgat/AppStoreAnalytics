using AppStoreAnalytics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppStoreAnalytics.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<App> Apps => Set<App>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<DailyInstall> DailyInstalls => Set<DailyInstall>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<StoreCredential> StoreCredentials => Set<StoreCredential>();
    public DbSet<IngestionLog> IngestionLogs => Set<IngestionLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<App>(entity =>
        {
            entity.ToTable("apps");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.BundleId).HasMaxLength(512).IsRequired();
            entity.HasIndex(e => e.BundleId);
            entity.HasData(new App
            {
                Id = 1,
                Name = "My App",
                BundleId = "com.example.myapp",
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("stores");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(128).IsRequired();
            entity.HasData(
                new Store { Id = 1, Name = "Google Play", StoreType = Domain.Enums.StoreType.GooglePlay },
                new Store { Id = 2, Name = "Apple App Store", StoreType = Domain.Enums.StoreType.Apple },
                new Store { Id = 3, Name = "Huawei AppGallery", StoreType = Domain.Enums.StoreType.Huawei }
            );
        });

        modelBuilder.Entity<DailyInstall>(entity =>
        {
            entity.ToTable("daily_installs");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.AppId, e.StoreType, e.Date, e.CountryCode }).IsUnique();
            entity.HasOne(e => e.App).WithMany(a => a.DailyInstalls).HasForeignKey(e => e.AppId);
            entity.Property(e => e.CountryCode).HasMaxLength(3);
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.ToTable("ratings");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.AppId, e.StoreType, e.Date }).IsUnique();
            entity.HasOne(e => e.App).WithMany(a => a.Ratings).HasForeignKey(e => e.AppId);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("reviews");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.AppId, e.StoreType, e.ExternalReviewId }).IsUnique();
            entity.HasOne(e => e.App).WithMany(a => a.Reviews).HasForeignKey(e => e.AppId);
            entity.Property(e => e.ExternalReviewId).HasMaxLength(512).IsRequired();
            entity.Property(e => e.AuthorName).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Body).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(1024);
            entity.Property(e => e.CountryCode).HasMaxLength(3);
            entity.Property(e => e.Language).HasMaxLength(10);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("countries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(3).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(128).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
        });

        modelBuilder.Entity<StoreCredential>(entity =>
        {
            entity.ToTable("store_credentials");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.AppId, e.StoreType }).IsUnique();
            entity.HasOne(e => e.App).WithMany(a => a.StoreCredentials).HasForeignKey(e => e.AppId);
            entity.Property(e => e.EncryptedCredentials).IsRequired();
        });

        modelBuilder.Entity<IngestionLog>(entity =>
        {
            entity.ToTable("ingestion_logs");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.App).WithMany().HasForeignKey(e => e.AppId);
            entity.HasIndex(e => new { e.AppId, e.StoreType, e.StartedAt });
        });
    }
}
