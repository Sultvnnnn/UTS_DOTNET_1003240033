using Microsoft.EntityFrameworkCore;
using UTS_IF133_1003240033.Models;

namespace UTS_IF133_1003240033.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Code).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Price).HasPrecision(18, 2);
            entity.Property(p => p.IsActive).HasDefaultValue(true);
            entity.HasIndex(p => p.Code).IsUnique();
        });
    }
}
