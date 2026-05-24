using Intelli_Code.Models;
using Microsoft.EntityFrameworkCore;

namespace Intelli_Code.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<DocumentChunkModel> DocumentChunks => Set<DocumentChunkModel>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.Entity<DocumentChunkModel>()
            .Property(x => x.Embedding)
            .HasColumnType("vector(1536)");
    }
}
