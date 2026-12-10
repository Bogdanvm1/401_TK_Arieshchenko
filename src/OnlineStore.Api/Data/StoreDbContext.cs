using Microsoft.EntityFrameworkCore;

namespace OnlineStore.Api.Data;

public sealed class StoreDbContext(
    DbContextOptions<StoreDbContext> options)
    : DbContext(options)
{
    public DbSet<OrderRow> Orders => Set<OrderRow>();
    public DbSet<OrderLineRow> OrderLines => Set<OrderLineRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderRow>()
            .HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey(l => l.OrderRowId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
