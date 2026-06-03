using AmazonApi.DTOs;
using AmazonApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmazonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get all categories with product counts
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
        {
            var categories = await _service.GetAllAsync();
            return Ok(categories);
        }

        /// <summary>
        /// Get category by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null)
                return NotFound(new { Message = $"Category with ID {id} not found" });
            
            return Ok(category);
        }

        /// <summary>
        /// Create a new category
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto dto)
        {
            // Validate ModelState (from Data Annotations)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdCategory = await _service.AddAsync(dto);
                
                // Return 201 Created with location header
                return CreatedAtAction(nameof(GetById), 
                    new { id = createdCategory.CategoryId }, 
                    createdCategory);
            }
            catch (InvalidOperationException ex)
            {
                // Handle duplicate category name
                return Conflict(new { Message = ex.Message });
            }
            catch (ArgumentNullException)
            {
                return BadRequest(new { Message = "Category data is required" });
            }
        }

        /// <summary>
        /// Update an existing category
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdateCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Delete a category
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                // Optional: Check if category has products before deleting
                var category = await _service.GetByIdWithProductsAsync(id);
                if (category != null && category.ProductCount > 0)
                {
                    return BadRequest(new 
                    { 
                        Message = $"Cannot delete category '{category.CategoryName}' because it has {category.ProductCount} products. Delete or reassign products first." 
                    });
                }

                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Check if category name exists
        /// </summary>
        [HttpGet("exists/{name}")]
        public async Task<ActionResult<bool>> CheckNameExists(string name)
        {
            var exists = await _service.IsCategoryNameExistsAsync(name);
            return Ok(new { Name = name, Exists = exists });
        }
    }
}