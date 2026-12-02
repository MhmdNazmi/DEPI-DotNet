using System.ComponentModel.DataAnnotations;

namespace Demo.DAL.Models
{
    public class Product : BaseEntity
    {
        #region Product Details
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Price { get; set; }

        public string? ImageName { get; set; }
        #endregion

        #region Category Relationship
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        #endregion
    }
}
