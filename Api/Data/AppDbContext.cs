using Microsoft.EntityFrameworkCore;

namespace UrlShortener.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ShortUrl> ShortUrls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortUrl>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.LongUrl).IsRequired()
            .HasMaxLength(2048);

            entity.Property(e => e.ShortCode).IsRequired().HasMaxLength(10);
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasIndex(e => e.ShortCode).IsUnique();
        });
    }
}