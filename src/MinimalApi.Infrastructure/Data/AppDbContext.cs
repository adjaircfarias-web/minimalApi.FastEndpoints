using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Produto> Products => Set<Produto>();
    public DbSet<Pedido> Orders => Set<Pedido>();
    public DbSet<ItemPedido> OrderItems => Set<ItemPedido>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
