using FoodDelivery.Api.Menus;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.Api.Restaurants;


namespace FoodDelivery.Api;

class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }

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
    }







}