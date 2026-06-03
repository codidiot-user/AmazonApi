using AmazonApi.DTOs;
using AmazonApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AmazonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // Requires authentication for all endpoints
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [AllowAnonymous]  // Anyone can view products
        [HttpGet] 
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            var product = await _service.GetAllAsync();
            return Ok(product);
        }

        [AllowAnonymous]  // Anyone can view a single product
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto?>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            if(product == null) return NotFound();
            return Ok(product);
        }

        [AllowAnonymous]  // Anyone can view products by category
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<List<ProductDto>>> GetByCategory(int categoryId)
        {
            var product = await _service.GetByCategoryAsync(categoryId);
            return Ok(product);
        }
        [AllowAnonymous]
        [HttpGet("filter")]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetFiltered([FromQuery] ProductQueryParams queryParams)
        {
            var result = await _service.GetFilteredAsync(queryParams);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            
            var createdProduct = await _service.AddAsync(dto);  
            return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdateProductDto productDto)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            
            await _service.UpdateAsync(id, productDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}