using AmazonApi.DTOs;
using AmazonApi.Models;
using AmazonApi.Repositories;

namespace AmazonApi.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();

            return categories.Select(c => new CategoryDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                Description = c.Description,
                ProductCount = c.Products?.Count ?? 0
            }).ToList();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null) return null;

            return new CategoryDto
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                Description = category.Description,
                ProductCount = category.Products?.Count ?? 0
            };
        }

        public async Task<CategoryDto?> GetByIdWithProductsAsync(int id)
        {
            var category = await _repository.GetByIdWithProductsAsync(id);
            if (category == null) return null;

            return new CategoryDto
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                Description = category.Description,
                ProductCount = category.Products?.Count ?? 0
            };
        }

        public async Task<CategoryDto> AddAsync(CreateCategoryDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            
            if (await _repository.IsCategoryNameExistsAsync(dto.Name!))
                throw new InvalidOperationException("Category with this name already exists.");

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _repository.AddAsync(category);

            return new CategoryDto
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                Description = category.Description,
                ProductCount = 0
            };
        }

        public async Task UpdateAsync(int id, UpdateCategoryDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
    
            var existingCategory = await _repository.GetByIdAsync(id);
            if (existingCategory == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");
    
            // Check name uniqueness if name is changing
            if (existingCategory.Name != dto.Name && 
                await _repository.IsCategoryNameExistsAsync(dto.Name!))
                throw new InvalidOperationException("Category with this name already exists.");
    
            existingCategory.Name = dto.Name;
            existingCategory.Description = dto.Description;
            
            await _repository.UpdateAsync(existingCategory);
            }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<bool> IsCategoryNameExistsAsync(string name)
        {
            return await _repository.IsCategoryNameExistsAsync(name);
        }
    }
}