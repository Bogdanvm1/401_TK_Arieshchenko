using Microsoft.EntityFrameworkCore;

namespace OnlineStore.Api.Data;

public sealed class StoreDbContext(
    DbContextOptions<StoreDbContext> options)
    : DbContext(options)
{
    public DbSet<OrderRow> Orders => Set<OrderRow>();
    public DbSet<OrderLineRow> OrderLines => Set<OrderLineRow>();
    public DbSet<ReturnRequestRow> ReturnRequests =>
        Set<ReturnRequestRow>();
    public DbSet<ReturnItemRow> ReturnItems =>
        Set<ReturnItemRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderRow>()
            .HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey(l => l.OrderRowId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ReturnRequestRow>()
            .HasMany(r => r.Items)
            .WithOne()
            .HasForeignKey(i => i.ReturnRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ReturnRequestRow>()
            .HasOne<OrderRow>()
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
