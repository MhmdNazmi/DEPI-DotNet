using System.ComponentModel.DataAnnotations;

namespace Demo.DAL.Models
{
    public class Category : BaseEntity
    {
        #region Category Details
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        #endregion

        #region Products in Category
        public ICollection<Product> Products { get; set; } = new List<Product>();
        #endregion
    }
}
