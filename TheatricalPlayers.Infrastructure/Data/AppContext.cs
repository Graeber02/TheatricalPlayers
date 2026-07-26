using Microsoft.EntityFrameworkCore;
using TheatricalPlayers.Domain.Entities;

namespace TheatricalPlayers.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Play> Plays => Set<Play>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Play>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .IsRequired();

            entity.Property(x => x.Name)
                .IsRequired();

            entity.Property(x => x.Type)
                .HasConversion<string>();

            entity.Property(x => x.Lines);
        });
    }
}