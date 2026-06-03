using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AmazonApi.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            
            // Use the same connection string as in appsettings.json
            optionsBuilder.UseNpgsql("Host=localhost;Database=AmazonDb;Username=postgres;Password=123456789");
            
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}