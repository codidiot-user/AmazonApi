using AmazonApi.DTOs;
using AmazonApi.Models;
using AmazonApi.Repositories;

namespace AmazonApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<ProductDto>> GetAllAsync()
        {
            var product = await _repository.GetAllAsync();
            return product.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name
            }).ToList();
        }
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if(product == null) return null;
            return new ProductDto
            {
              Id = product.Id,
              Name = product.Name,
              Price = product.Price,
              CategoryId = product.CategoryId,
              CategoryName = product.Category?.Name  
            };
        }
        public async Task<List<ProductDto>> GetByCategoryAsync(int categoryId)
        {
            var products = await _repository.GetByCategoryAsync(categoryId);

            return products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.Name   
            }).ToList();
        }
        public async Task<ProductDto> AddAsync(CreateProductDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            await _repository.AddAsync(product);

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name
            };
        }
        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            var product = new Product
            {
                Id = id,
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };
            await _repository.UpdateAsync(product);
        }
        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
        public async Task<PagedResult<ProductDto>> GetFilteredAsync(ProductQueryParams queryParams)
{
    var (items, totalCount) = await _repository.GetFilteredAsync(queryParams);
    
    return new PagedResult<ProductDto>
    {
        Items = items.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name
        }).ToList(),
        TotalCount = totalCount,
        PageNumber = queryParams.PageNumber,
        PageSize = queryParams.PageSize
    };
}
    }
}