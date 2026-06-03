using AmazonApi.Data;
using AmazonApi.DTOs;
using AmazonApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AmazonApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();

        }
        public async Task<Product?> GetByIdAsync(int id)                    
        { 
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);;
        }
        public async Task<List<Product>> GetByCategoryAsync(int categoryId)                                                                                                                                                                                           
        {
            return await _context.Products.Include(p=>p.Category)
                                        .Where(p => p.CategoryId == categoryId)
                                        .ToListAsync();
        }
        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if(product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<(List<Product> Items, int TotalCount)> GetFilteredAsync(ProductQueryParams queryParams)
{
    var query = _context.Products.Include(p => p.Category).AsQueryable();
    
    // Filtering
    if (!string.IsNullOrWhiteSpace(queryParams.Search))
    {
        query = query.Where(p => p.Name != null && p.Name.Contains(queryParams.Search));
    }
    
    if (queryParams.CategoryId.HasValue)
    {
        query = query.Where(p => p.CategoryId == queryParams.CategoryId.Value);
    }
    
    if (queryParams.MinPrice.HasValue)
    {
        query = query.Where(p => p.Price >= queryParams.MinPrice.Value);
    }
    
    if (queryParams.MaxPrice.HasValue)
    {
        query = query.Where(p => p.Price <= queryParams.MaxPrice.Value);
    }
    
    // Get total count before pagination
    var totalCount = await query.CountAsync();
    
    // Sorting
    query = queryParams.SortBy?.ToLower() switch
    {
        "name" => queryParams.SortOrder?.ToUpper() == "DESC" 
            ? query.OrderByDescending(p => p.Name) 
            : query.OrderBy(p => p.Name),
        "price" => queryParams.SortOrder?.ToUpper() == "DESC" 
            ? query.OrderByDescending(p => p.Price) 
            : query.OrderBy(p => p.Price),
        _ => queryParams.SortOrder?.ToUpper() == "DESC" 
            ? query.OrderByDescending(p => p.Id) 
            : query.OrderBy(p => p.Id)
    };
    
    // Pagination
    var items = await query
        .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
        .Take(queryParams.PageSize)
        .ToListAsync();
    
    return (items, totalCount);
}
    }
}