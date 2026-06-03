using AmazonApi.DTOs;

namespace AmazonApi.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<CategoryDto?> GetByIdWithProductsAsync(int id);
        
        Task<CategoryDto> AddAsync(CreateCategoryDto dto);
        Task UpdateAsync(int id, UpdateCategoryDto dto);
        Task DeleteAsync(int id);
        
        Task<bool> IsCategoryNameExistsAsync(string name);
    }
}