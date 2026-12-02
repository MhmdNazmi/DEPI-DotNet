using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos.CategoryDtos
{
    public class UpdateCategoryRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}
