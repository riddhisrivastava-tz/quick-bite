using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Customers;
using QuickBite.Domain.Dishes;
using QuickBite.Domain.Orders;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>, IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Subtotal).HasPrecision(10, 2);
        builder.Property(o => o.DeliveryFee).HasPrecision(10, 2);
        builder.Property(o => o.Total).HasPrecision(10, 2);

        builder.Property(o => o.CancellationReason).HasMaxLength(Order.MaxCancellationReasonLength);

        // PostgreSQL gives a row a new xmin each time it is updated. EF Core only saves if it is still the
        // one it read, so a cancel and a "start preparing" at the same moment cannot both succeed.
        builder.Property<uint>("Version").IsRowVersion();

        // Restrict: the database refuses to delete a customer or restaurant that has orders.
        builder.HasOne<Customer>().WithMany().HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Restaurant>().WithMany().HasForeignKey(o => o.RestaurantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(o => o.Lines).WithOne().HasForeignKey("OrderId").IsRequired().OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("OrderLines");
        builder.Property(l => l.DishName).HasMaxLength(Dish.MaxNameLength);
        builder.Property(l => l.UnitPrice).HasPrecision(10, 2);
        builder.Property(l => l.LineTotal).HasPrecision(10, 2);

        builder.HasOne<Dish>().WithMany().HasForeignKey(l => l.DishId).OnDelete(DeleteBehavior.Restrict);
    }
}
