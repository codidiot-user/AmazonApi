using AmazonApi.DTOs;

namespace AmazonApi.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<List<ProductDto>> GetByCategoryAsync(int categoryId);
        
        // NEW: Filtered products with pagination
        Task<PagedResult<ProductDto>> GetFilteredAsync(ProductQueryParams queryParams);
        
        Task<ProductDto> AddAsync(CreateProductDto dto);
        Task UpdateAsync(int id, UpdateProductDto dto);
        Task DeleteAsync(int id);
    }
}