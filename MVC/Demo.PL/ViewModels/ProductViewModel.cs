using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewModels
{
    public class ProductViewModel
    {
        #region Product Details and Validation
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        #endregion

        #region Product Category
        [Required(ErrorMessage = "Select a category.")]
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        #endregion

        #region Product Image
        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }
        #endregion
    }
}
