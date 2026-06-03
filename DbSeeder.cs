using AmazonApi.Data;
using AmazonApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AmazonApi
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext dbContext)
        {
            // Apply migrations
            await dbContext.Database.MigrateAsync();
            
            // Seed Categories
            if (!dbContext.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new() { 
                        Name = "Electronics", 
                        Description = "Electronic devices and accessories",
                        Products = new List<Product>()
                    },
                    new() { 
                        Name = "Books", 
                        Description = "Books and publications",
                        Products = new List<Product>()
                    },
                    new() { 
                        Name = "Clothing", 
                        Description = "Apparel and fashion",
                        Products = new List<Product>()
                    },
                    new() { 
                        Name = "Home & Garden", 
                        Description = "Home improvement and garden supplies",
                        Products = new List<Product>()
                    }
                };
                
                await dbContext.Categories.AddRangeAsync(categories);
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"✓ Seeded {categories.Count} categories");
            }
            
            // Seed Users (optional)
            if (!dbContext.Users.Any())
            {
                var users = new List<User>
                {
                    new() { 
                        Name = "Admin User", 
                        Email = "admin@example.com",
                        Orders = new List<Order>(),
                        Reviews = new List<Review>()
                    },
                    new() { 
                        Name = "Test User", 
                        Email = "test@example.com",
                        Orders = new List<Order>(),
                        Reviews = new List<Review>()
                    }
                };
                
                await dbContext.Users.AddRangeAsync(users);
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"✓ Seeded {users.Count} users");
            }
            
            // Seed Sample Products
            if (!dbContext.Products.Any())
            {
                var electronics = await dbContext.Categories.FirstAsync(c => c.Name == "Electronics");
                var books = await dbContext.Categories.FirstAsync(c => c.Name == "Books");
                
                var products = new List<Product>
                {
                    new() { 
                        Name = "Gaming Laptop", 
                        Price = 1299.99m, 
                        CategoryId = electronics.Id,
                        OrderItems = new List<OrderItem>(),
                        Reviews = new List<Review>()
                    },
                    new() { 
                        Name = "Wireless Mouse", 
                        Price = 29.99m, 
                        CategoryId = electronics.Id,
                        OrderItems = new List<OrderItem>(),
                        Reviews = new List<Review>()
                    },
                    new() { 
                        Name = "Programming Book", 
                        Price = 49.99m, 
                        CategoryId = books.Id,
                        OrderItems = new List<OrderItem>(),
                        Reviews = new List<Review>()
                    }
                };
                
                await dbContext.Products.AddRangeAsync(products);
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"✓ Seeded {products.Count} products");
            }
        }
    }
}