using FoodDelivery.Api.Menus;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.Api.Restaurants;
using FoodDelivery.Api.Orders;

namespace FoodDelivery.Api;

class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>(restaurant =>
        {
            restaurant.Property(r => r.Name).HasMaxLength(50);
            restaurant.Property(r => r.Cuisine).HasMaxLength(50);
            restaurant.Property(r => r.Address).HasMaxLength(50);
        });

        modelBuilder.Entity<MenuItem>(menuItem =>
        {
            menuItem.Property(m => m.Name).HasMaxLength(100);
            menuItem.Property(m => m.Description).HasMaxLength(500);
            menuItem.Property(m => m.Price).HasPrecision(10, 2);

            menuItem.HasOne<Restaurant>()
                .WithMany()
                .HasForeignKey(m => m.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(order =>
        {
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            order.Property(o => o.Total).HasPrecision(10, 2);

            order.HasOne<Restaurant>()
                .WithMany()
                .HasForeignKey(o => o.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            order.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(o => o.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(item =>
        {
            item.Property(i => i.Name).HasMaxLength(100);
            item.Property(i => i.UnitPrice).HasPrecision(10, 2);
        });
    }
}







