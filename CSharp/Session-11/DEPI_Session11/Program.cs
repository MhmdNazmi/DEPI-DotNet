using System;
using System.Collections.Generic;

namespace DEPI_Session11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Section 1
            
            //List<Book> books = new List<Book>
            //{
            //    new Book("123-456", "C# Programming", new String[] { "Alice" }, new DateTime(2023, 5, 10), 45.99m),
            //    new Book("789-101", "Advanced C#", new string[] { "Bob", "Charlie" }, new DateTime(2024, 1, 15), 59.99m)
            //};


            //LibraryEngine.BookDelegate titleDel = BookFunctions.GetTitle;
            //LibraryEngine.ProcessBooks(books, titleDel);


            //Func<Book, string> priceDel = BookFunctions.GetPrice;
            //LibraryEngine.ProcessBooks(books, priceDel);

            //LibraryEngine.ProcessBooks(books, (LibraryEngine.BookDelegate)delegate (Book b) {
            //    return $"ISBN: {b.ISBN}";
            //});


            //LibraryEngine.ProcessBooks(books, (Func<Book, string>)(b => $"Published: {b.PublicationDate.ToShortDateString()}"));
            #endregion

            #region Section 2

            #region Part 1
            Order myOrder = new Order (1 , "Mohamed", 50.00m, 3);
            //Order myOrder = new Order {Id = 1, CustomerName = "Mohamed", Price = 50.00m, Quantity = 3};


            //decimal normalPrice = OrderProcess.CalculateOrderPrice(myOrder, OrderProcess.CalculateTotal);
            //Console.WriteLine($"Normal Total: {normalPrice:C}"); // $150.00

            //decimal discountedPrice = OrderProcess.CalculateOrderPrice(myOrder, OrderProcess.CalculateTotalWithDiscount);
            //Console.WriteLine($"Discounted Total: {discountedPrice:C}"); // $140.00
            #endregion

            #region Part 2

            Func<Order, decimal> normalFunc =
                order => order.Price * order.Quantity;

            Func<Order, decimal> tenPercentDiscount =
                order => order.Price * order.Quantity * 0.90m;

            decimal funcNormalPrice =
                OrderProcess.CalculateOrderPrice(myOrder, normalFunc);

            decimal funcDiscountedPrice =
                OrderProcess.CalculateOrderPrice(myOrder, tenPercentDiscount);

            Console.WriteLine($"Normal Price with Func: {funcNormalPrice:C}");
            Console.WriteLine($"10% Discount with Func: {funcDiscountedPrice:C}");
            #endregion

            #region Part 3 Predicate<Order>

            OrderProcess orderProcessor = new OrderProcess();
            bool validQuantity =
                orderProcessor.ValidateOrder(
                    myOrder,
                    order => order.Quantity > 0);

            bool validPrice =
                orderProcessor.ValidateOrder(
                    myOrder,
                    order => order.Price > 0);

            bool validCustomer =
                orderProcessor.ValidateOrder(
                    myOrder,
                    order => !string.IsNullOrWhiteSpace(order.CustomerName));

            Console.WriteLine($"Quantity is valid: {validQuantity}");
            Console.WriteLine($"Price is valid: {validPrice}");
            Console.WriteLine($"Customer name is valid: {validCustomer}");

            bool isValidOrder =
                validQuantity && validPrice && validCustomer;

            Console.WriteLine($"Order is valid: {isValidOrder}");
            #endregion

            #region Part 4 - Action<Order>

            Action<Order> printOrder = order =>
            {
                Console.WriteLine(
                    $"Order #{order.Id}: {order.CustomerName}, " +
                    $"Quantity: {order.Quantity}, Price: {order.Price:C}");
            };

            Action<Order> sendConfirmation = order =>
            {
                Console.WriteLine(
                    $"Confirmation message sent to {order.CustomerName}.");
            };

            Action<Order> writeAudit = order =>
            {
                Console.WriteLine(
                    $"Audit: Order #{order.Id} was processed.");
            };

            orderProcessor.ProcessOrder(myOrder, printOrder);
            orderProcessor.ProcessOrder(myOrder, sendConfirmation);
            orderProcessor.ProcessOrder(myOrder, writeAudit);

            #endregion

            #region Part 5 and Part 6 - Events and Subscriptions
            Action<Order> handler1 = order =>
            {
                Console.WriteLine(
                    $"Handler 1: Order #{order.Id} completed.");
            };

            Action<Order> handler2 = order =>
            {
                Console.WriteLine(
                    $"Handler 2: Notification sent for order #{order.Id}.");
            };

            Action<Order> handler3 = order =>
            {
                Console.WriteLine(
                    $"Handler 3: Audit recorded for order #{order.Id}.");
            };

            orderProcessor.OrderProcessed += handler1;
            orderProcessor.OrderProcessed += handler2;
            orderProcessor.OrderProcessed += handler3;

            Console.WriteLine("\nProcessing order with all handlers:");

            orderProcessor.ProcessOrder(myOrder);

            orderProcessor.OrderProcessed -= handler1;

            Console.WriteLine("\nProcessing order after unsubscribing Handler 1:");

            orderProcessor.ProcessOrder(myOrder);

            #endregion

            #region Part 7 - Final Application Flow

            Order finalOrder = new Order(2, "Sara", 100.00m, 2);

            bool finalOrderIsValid =
                orderProcessor.ValidateOrder(
                    finalOrder,
                    order =>
                        order.Quantity > 0 &&
                        order.Price > 0 &&
                        !string.IsNullOrWhiteSpace(order.CustomerName));

            Console.WriteLine($"Order valid: {finalOrderIsValid}");

            if (!finalOrderIsValid)
            {
                Console.WriteLine("Order rejected because its data is invalid.");
                return;
            }

            Func<Order, decimal> pricingStrategy =
                order => order.Price * order.Quantity;

            decimal finalPrice =
                OrderProcess.CalculateOrderPrice(finalOrder, pricingStrategy);

            Console.WriteLine($"Final order price: {finalPrice:C}");

            orderProcessor.ProcessOrder(finalOrder);

            #endregion

            #region Bonus - Different Pricing Strategies

            Console.WriteLine("\n=== Bonus: Pricing Strategies ===");

            Func<Order, decimal> regularPricing =
                order => order.Price * order.Quantity;

            Func<Order, decimal> tenPercentOff =
                order => order.Price * order.Quantity * 0.90m;

            Func<Order, decimal> twentyPercentOff =
                order => order.Price * order.Quantity * 0.80m;

            Func<Order, decimal> vipPricing =
                order => order.Price * order.Quantity * 0.75m;

            Console.WriteLine(
                $"Regular: {OrderProcess.CalculateOrderPrice(finalOrder, regularPricing):C}");

            Console.WriteLine(
                $"10% off: {OrderProcess.CalculateOrderPrice(finalOrder, tenPercentOff):C}");

            Console.WriteLine(
                $"20% off: {OrderProcess.CalculateOrderPrice(finalOrder, twentyPercentOff):C}");

            Console.WriteLine(
                $"VIP (25% off): {OrderProcess.CalculateOrderPrice(finalOrder, vipPricing):C}");

            #endregion

            #region Questions
            /*
             * Q1. What is the difference between PriceCalculator and Func<Order, decimal>?

                PriceCalculator is a custom delegate defined by the programmer, while Func<Order, decimal> is a built-in delegate. Both accept an Order and return a decimal.
                
               Q2. What is the difference between Action<Order> and Func<Order, decimal>?
                
                Action<Order> accepts an Order and returns no value, while Func<Order, decimal> accepts an Order and returns a decimal.
                
               Q3. Why does Predicate<T> return bool?
                
                Predicate<T> is designed to test a condition and return true or false, making it useful for validation and filtering.
                
               Q4. What is the difference between a delegate and an event?
                
                A delegate holds references to methods that can be called. An event uses a delegate to notify subscribed methods when something happens, while controlling who can raise the notification.
                
               Q5. Why can't external code normally invoke an event declared in another class?
                
                Only the class that declares the event can normally raise it. External code can subscribe or unsubscribe, but cannot directly invoke it.
                
               Q6. What happens when multiple handlers subscribe to the same event?
                
               All subscribed handlers are called when the event is raised, in their invocation order, unless a handler is removed before the event occurs.
                
               Q7. Explain orderService.OrderProcessed += HandleOrderProcessed;.
                - OrderProcessed: the event being subscribed to.
                - +=: adds a handler to the event.
                - HandleOrderProcessed: the method that runs when the event is raised.
                Q8. What is the difference between Action<Order> and event Action<Order>?
                
                Action<Order> is a delegate that can be invoked directly by code that holds it. event Action<Order> restricts external code to subscribing and unsubscribing, allowing only the declaring class to raise the event.
             
             */
            #endregion
            #endregion
        }
    }
}
