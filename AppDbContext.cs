using Microsoft.EntityFrameworkCore;
using FoodDelivery.Api.Restaurants;

namespace FoodDelivery.Api;

class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Restaurant> Restaurants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>(restaurant =>
        {
            restaurant.Property(r => r.Name).HasMaxLength(50);
            restaurant.Property(r => r.Cuisine).HasMaxLength(50);
            restaurant.Property(r => r.Address).HasMaxLength(50);
        });
    }



    
        
    
}