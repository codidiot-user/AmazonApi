using AmazonApi.DTOs;
using AmazonApi.Models;

namespace AmazonApi.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetByCategoryAsync(int categoryId);
        
        // NEW: For pagination, filtering, sorting
        Task<(List<Product> Items, int TotalCount)> GetFilteredAsync(ProductQueryParams queryParams);
        
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}