using System.ComponentModel.DataAnnotations;

namespace AmazonApi.DTOs
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Name is mandatory.")]
        [StringLength(maximumLength: 250, ErrorMessage = "Name should be greater than 5 chars.")]
        public string? Name{get;set;}
        
        
        [StringLength(maximumLength: 250, ErrorMessage = "Description atleast 4 chars.")]
        public string? Description {get;set;}
    }
}