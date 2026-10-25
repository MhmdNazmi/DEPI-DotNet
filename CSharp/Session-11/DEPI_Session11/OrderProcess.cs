using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEPI_Session11
{
    public class OrderProcess
    {
        public event Action<Order> OrderProcessed;

        public delegate decimal PriceCalculator(Order order);

        public static decimal CalculateTotal(Order order)
            => order.Price * order.Quantity;

        public static decimal CalculateTotalWithDiscount(Order order)
        {
            decimal total = order.Price * order.Quantity;
            return total - 10m;
        }

        // Part 1
        public static decimal CalculateOrderPrice(Order order, PriceCalculator calculator)
            => calculator(order);

        // Part 2
        public static decimal CalculateOrderPrice(Order order, Func<Order, decimal> calculator)
            => calculator(order);

        // Part 3 predicate for validation
        public bool ValidateOrder(Order order, Predicate<Order> validationRule)
            => validationRule(order);

        // Part 4 action for supplied behavior
        public void ProcessOrder(Order order, Action<Order> action)
        {
            action(order);
        }

        // Part 5 event based processing
        public void ProcessOrder(Order order)
        {
            Console.WriteLine($"[OrderService] Processing Order #{order.Id} for {order.CustomerName}...");

            OrderProcessed?.Invoke(order);
        }

    }
}
