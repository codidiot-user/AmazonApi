using System.ComponentModel.DataAnnotations;

namespace AmazonApi.DTOs
{
    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "Category Name is mandatory.")]
        [StringLength(100, MinimumLength = 3,ErrorMessage = "Name should be greater than 5 chars.")]
        public string? Name{get;set;}
        
        
        [StringLength(250, MinimumLength = 4, ErrorMessage = "Description atleast 4 chars.")]
        public string? Description {get;set;}
    }
}