using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Common;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Infrastructure.Persistence;

public sealed class QuickBiteDbContext(DbContextOptions<QuickBiteDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuickBiteDbContext).Assembly);

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);
}
