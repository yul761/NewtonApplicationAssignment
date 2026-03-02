using Microsoft.EntityFrameworkCore;
using VideoGameCatalogue.Api.Entities;

namespace VideoGameCatalogue.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<VideoGame> VideoGames => Set<VideoGame>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<VideoGame>();

        entity.ToTable("VideoGames");
        entity.HasKey(v => v.Id);
        entity.Property(v => v.Title).HasMaxLength(200).IsRequired();
        entity.Property(v => v.Genre).HasMaxLength(100);
        entity.Property(v => v.Publisher).HasMaxLength(120);
        entity.Property(v => v.Price).HasColumnType("decimal(18,2)");

        base.OnModelCreating(modelBuilder);
    }
}
