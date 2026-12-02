using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos.ProductDtos
{
    public class UpdateProductRequest
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public double Price { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}
