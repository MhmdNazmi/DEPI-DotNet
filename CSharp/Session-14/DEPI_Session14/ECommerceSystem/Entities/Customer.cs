namespace ECommerceSystem.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        #region Navigation Properties
        // One-to-Many: Customer has many Orders
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        #endregion
    }
}
