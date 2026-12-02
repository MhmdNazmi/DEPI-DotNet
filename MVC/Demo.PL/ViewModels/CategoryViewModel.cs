using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewModels
{
    public class CategoryViewModel
    {
        #region Category Form Fields
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        #endregion
    }
}
