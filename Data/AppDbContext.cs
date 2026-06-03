using System.Reflection.Emit;
using AmazonApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AmazonApi.Data
{
    public class AppDbContext : DbContext 
    
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
            public DbSet<Category> Categories {get;set;}
            public DbSet<Product> Products {get;set;}
            public DbSet<User> Users {get;set;}
            public DbSet<Order> Orders {get;set;}
            public DbSet<OrderItem> OrderItems {get;set;}
            public DbSet<Review> Reviews {get;set;}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Category>()
        .HasMany(p => p.Products)
        .WithOne(c => c.Category)
        .HasForeignKey(f => f.CategoryId);

    modelBuilder.Entity<Product>()
        .HasMany(oi => oi.OrderItems)
        .WithOne(p => p.Product)
        .HasForeignKey(f => f.ProductId);

    modelBuilder.Entity<Product>()
        .HasMany(r => r.Reviews)
        .WithOne(p => p.Product)
        .HasForeignKey(f => f.ProductId);

    modelBuilder.Entity<User>() 
        .HasMany(o => o.Orders)
        .WithOne(ui => ui.User)
        .HasForeignKey(f => f.UserId);

    modelBuilder.Entity<User>() 
        .HasMany(r => r.Reviews)
        .WithOne(ui => ui.User)
        .HasForeignKey(f => f.UserId);

    modelBuilder.Entity<Order>()
        .HasMany(oi => oi.OrderItems)
        .WithOne(o => o.Order)
        .HasForeignKey(f => f.OrderId);

    modelBuilder.Entity<OrderItem>()
        .HasOne(o => o.Order)
        .WithMany(oi => oi.OrderItems)
        .HasForeignKey(f => f.OrderId);
        // .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Review>() 
        .HasOne(o => o.Product)
        .WithMany(r => r.Reviews)
        .HasForeignKey(f => f.ProductId);
        // .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Product>()
        .Property(p => p.Price)
        .HasPrecision(10, 2);

    modelBuilder.Entity<OrderItem>()
        .Property(p => p.UnitPrice)
        .HasPrecision(10, 2);

    modelBuilder.Entity<Product>()
        .HasIndex(i => i.CategoryId);

    modelBuilder.Entity<User>()
        .HasIndex(i => i.Email)
        .IsUnique();

    modelBuilder.Entity<Order>() 
        .HasIndex(i => i.UserId);

    // FIXED: Use foreign key properties instead of navigation properties
    modelBuilder.Entity<Review>()
        .HasIndex(i => new { i.ProductId, i.UserId });
}
    }
}