namespace ECommerceSystem.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        #region Foreign Keys & Navigation Properties
        // Many-to-One: Product belongs to one Category
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        // Many-to-Many with Order (through OrderDetail)
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new HashSet<OrderDetail>();
        #endregion
    }
}
