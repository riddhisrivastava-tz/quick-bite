using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Dishes;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Infrastructure.Persistence.Configurations;

public sealed class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.Property(d => d.Name).HasMaxLength(Dish.MaxNameLength);
        builder.Property(d => d.Description).HasMaxLength(Dish.MaxDescriptionLength);
        builder.Property(d => d.Price).HasPrecision(10, 2);
        // Stored as text, so the table is readable and reordering the enum cannot change old rows.
        builder.Property(d => d.Category).HasConversion<string>().HasMaxLength(20);

        // Restrict: the database refuses to delete a restaurant that has dishes.
        builder.HasOne<Restaurant>().WithMany().HasForeignKey(d => d.RestaurantId).OnDelete(DeleteBehavior.Restrict);
    }
}
