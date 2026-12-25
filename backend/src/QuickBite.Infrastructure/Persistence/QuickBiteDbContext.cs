using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuickBite.Application.Common;
using QuickBite.Application.Customers;
using QuickBite.Application.Orders;
using QuickBite.Domain.Customers;
using QuickBite.Domain.Dishes;
using QuickBite.Domain.Orders;
using QuickBite.Domain.Restaurants;
using QuickBite.Infrastructure.Persistence.Configurations;

namespace QuickBite.Infrastructure.Persistence;

public sealed class QuickBiteDbContext(DbContextOptions<QuickBiteDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    public DbSet<Dish> Dishes => Set<Dish>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuickBiteDbContext).Assembly);

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: CustomerConfiguration.UniqueEmailIndex
        })
        {
            // Two sign-ups with one email arrived at the same moment, and this one lost.
            throw CustomerErrors.EmailTaken();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Only orders have a version to compare, so this is always an order.
            throw OrderErrors.ChangedMeanwhile();
        }
    }
}
