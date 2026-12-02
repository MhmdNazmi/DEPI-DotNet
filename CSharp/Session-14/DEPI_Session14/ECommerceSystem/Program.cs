using ECommerceSystem.Data;
using ECommerceSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerceSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Sample Entities Setup
            var category = new Category { Name = "Electronics" };
            var product01 = new Product { Name = "Laptop", Price = 25000m, Category = category };
            var product02 = new Product { Name = "Headphones", Price = 1500m, Category = category };

            var customer = new Customer { Name = "Ahmed Ali", Email = "ahmed@example.com" };
            var order = new Order { OrderDate = DateTime.UtcNow, Customer = customer };

            var orderDetail01 = new OrderDetail { Order = order, Product = product01, Quantity = 1 };
            var orderDetail02 = new OrderDetail { Order = order, Product = product02, Quantity = 2 };
            #endregion

            #region DbContext Operations
            using var dbContext = new ApplicationDbContext();

            //dbContext.Categories.Add(category);
            //dbContext.Products.AddRange(product01, product02);
            //dbContext.Customers.Add(customer);
            //dbContext.Orders.Add(order);
            //dbContext.OrderDetails.AddRange(orderDetail01, orderDetail02);
            //dbContext.SaveChanges();

            //var orders = dbContext.Orders
            //    .Include(o => o.Customer)
            //    .Include(o => o.OrderDetails)
            //    .ThenInclude(od => od.Product)
            //    .ToList();

            Console.WriteLine("E-Commerce System EF Core Model Configured.");
            Console.WriteLine($"Sample Order: Customer = {customer.Name}, Items = {orderDetail01.Product.Name} (x{orderDetail01.Quantity}), {orderDetail02.Product.Name} (x{orderDetail02.Quantity})");
            #endregion
        }
    }
}
