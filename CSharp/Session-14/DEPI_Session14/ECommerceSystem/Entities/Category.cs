namespace ECommerceSystem.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        #region Navigation Properties
        // One-to-Many: Category has many Products
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
        #endregion
    }
}
