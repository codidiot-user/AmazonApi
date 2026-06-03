using System.ComponentModel.DataAnnotations;

namespace AmazonApi.DTOs
{
    public class UpdateProductDto
    {
        [Required(ErrorMessage = "The product name is required and it should be less than 100 characters.")]
        [StringLength(100, MinimumLength = 5)]
        public string? Name{get;set;}
        [Required][Range(10, 200000, ErrorMessage = "Price must be greater than 10.")]
        public decimal Price{get;set;}
        [Required]
        public int CategoryId{get;set;}
        [Required]
        public string? CategoryName{get;set;}
    }
}