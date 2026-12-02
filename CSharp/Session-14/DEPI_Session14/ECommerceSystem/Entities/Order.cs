namespace ECommerceSystem.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        #region Foreign Keys & Navigation Properties
        // Many-to-One: Order belongs to one Customer
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; } = null!;

        // Many-to-Many with Product (through OrderDetail)
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new HashSet<OrderDetail>();
        #endregion
    }
}
