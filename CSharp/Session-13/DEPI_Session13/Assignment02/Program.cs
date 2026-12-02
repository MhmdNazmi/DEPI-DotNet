using static Session_13.ListGenerators;

namespace Session_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dictionaryPath = Path.Combine(AppContext.BaseDirectory, "dictionary_english.txt");
            string[] dictionaryWords = File.ReadAllLines(dictionaryPath)
                                           .Where(w => !string.IsNullOrWhiteSpace(w))
                                           .Select(w => w.Trim())
                                           .ToArray();

            #region LINQ - Element Operators

            #region 1. Get the first Product out of Stock
            Console.WriteLine("=== Element Operators - Q1: First Product Out of Stock ===");
            var firstOutOfStock = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(firstOutOfStock);
            Console.WriteLine();
            #endregion

            #region 2. Return the first product whose Price > 1000, or null if no match
            Console.WriteLine("=== Element Operators - Q2: First Product Price > 1000 ===");
            var expensiveProduct = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(expensiveProduct?.ToString() ?? "null");
            Console.WriteLine();
            #endregion

            #region 3. Retrieve the second number greater than 5
            Console.WriteLine("=== Element Operators - Q3: Second Number Greater Than 5 ===");
            int[] elementArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondGreaterThan5 = elementArr.Where(n => n > 5).ElementAt(1);
            Console.WriteLine(secondGreaterThan5);
            Console.WriteLine();
            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region 1. Uses Count to get the number of odd numbers in the array
            Console.WriteLine("=== Aggregate Operators - Q1: Count of Odd Numbers ===");
            int[] aggArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var oddCount = aggArr.Count(n => n % 2 != 0);
            Console.WriteLine($"Odd numbers count: {oddCount}");
            Console.WriteLine();
            #endregion

            #region 2. Return a list of customers and how many orders each has
            Console.WriteLine("=== Aggregate Operators - Q2: Customers and Order Count ===");
            var customerOrderCounts = CustomerList.Select(c => new
            {
                c.CustomerID,
                c.CustomerName,
                OrdersCount = c.Orders.Length
            });

            foreach (var item in customerOrderCounts.Take(10))
                Console.WriteLine($"{item.CustomerID} - {item.CustomerName}: {item.OrdersCount} orders");
            Console.WriteLine($"... (Total customers: {customerOrderCounts.Count()})");
            Console.WriteLine();
            #endregion

            #region 3. Return a list of categories and how many products each has
            Console.WriteLine("=== Aggregate Operators - Q3: Categories and Product Count ===");
            var categoryProductCounts = ProductList.GroupBy(p => p.Category)
                                                   .Select(g => new
                                                   {
                                                       Category = g.Key,
                                                       ProductsCount = g.Count()
                                                   });

            foreach (var item in categoryProductCounts)
                Console.WriteLine($"{item.Category}: {item.ProductsCount} products");
            Console.WriteLine();
            #endregion

            #region 4. Get the total of the numbers in an array
            Console.WriteLine("=== Aggregate Operators - Q4: Total of Numbers in Array ===");
            var totalNumbers = aggArr.Sum();
            Console.WriteLine($"Sum: {totalNumbers}");
            Console.WriteLine();
            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt
            Console.WriteLine("=== Aggregate Operators - Q5: Total Characters in Dictionary ===");
            var totalChars = dictionaryWords.Sum(w => w.Length);
            Console.WriteLine($"Total characters: {totalChars}");
            Console.WriteLine();
            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt
            Console.WriteLine("=== Aggregate Operators - Q6: Shortest Word Length ===");
            var shortestWordLength = dictionaryWords.Min(w => w.Length);
            Console.WriteLine($"Shortest word length: {shortestWordLength}");
            Console.WriteLine();
            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt
            Console.WriteLine("=== Aggregate Operators - Q7: Longest Word Length ===");
            var longestWordLength = dictionaryWords.Max(w => w.Length);
            Console.WriteLine($"Longest word length: {longestWordLength}");
            Console.WriteLine();
            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt
            Console.WriteLine("=== Aggregate Operators - Q8: Average Word Length ===");
            var averageWordLength = dictionaryWords.Average(w => w.Length);
            Console.WriteLine($"Average word length: {averageWordLength:F2}");
            Console.WriteLine();
            #endregion

            #region 9. Get the total units in stock for each product category
            Console.WriteLine("=== Aggregate Operators - Q9: Total Units in Stock per Category ===");
            var unitsInStockPerCategory = ProductList.GroupBy(p => p.Category)
                                                     .Select(g => new
                                                     {
                                                         Category = g.Key,
                                                         TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
                                                     });

            foreach (var item in unitsInStockPerCategory)
                Console.WriteLine($"{item.Category}: {item.TotalUnitsInStock}");
            Console.WriteLine();
            #endregion

            #region 10. Get the cheapest price among each category's products
            Console.WriteLine("=== Aggregate Operators - Q10: Cheapest Price per Category ===");
            var cheapestPricePerCategory = ProductList.GroupBy(p => p.Category)
                                                      .Select(g => new
                                                      {
                                                          Category = g.Key,
                                                          CheapestPrice = g.Min(p => p.UnitPrice)
                                                      });

            foreach (var item in cheapestPricePerCategory)
                Console.WriteLine($"{item.Category}: {item.CheapestPrice:C}");
            Console.WriteLine();
            #endregion

            #region 11. Get the products with the lowest price in each category (Use LET)
            Console.WriteLine("=== Aggregate Operators - Q11: Products with Lowest Price in Each Category (using let) ===");
            var lowestPricedProducts = from p in ProductList
                                       group p by p.Category into categoryGroup
                                       let minPrice = categoryGroup.Min(prod => prod.UnitPrice)
                                       select new
                                       {
                                           Category = categoryGroup.Key,
                                           MinPrice = minPrice,
                                           Products = categoryGroup.Where(prod => prod.UnitPrice == minPrice)
                                       };

            foreach (var group in lowestPricedProducts)
            {
                Console.WriteLine($"{group.Category} (Min Price: {group.MinPrice:C}):");
                foreach (var product in group.Products)
                    Console.WriteLine($"  - {product.ProductName} ({product.UnitPrice:C})");
            }
            Console.WriteLine();
            #endregion

            #region 12. Get the highest price among each category's products
            Console.WriteLine("=== Aggregate Operators - Q12: Highest Price per Category ===");
            var highestPricePerCategory = ProductList.GroupBy(p => p.Category)
                                                     .Select(g => new
                                                     {
                                                         Category = g.Key,
                                                         HighestPrice = g.Max(p => p.UnitPrice)
                                                     });

            foreach (var item in highestPricePerCategory)
                Console.WriteLine($"{item.Category}: {item.HighestPrice:C}");
            Console.WriteLine();
            #endregion

            #region 13. Get the products with the highest price in each category
            Console.WriteLine("=== Aggregate Operators - Q13: Products with Highest Price in Each Category ===");
            var highestPricedProducts = from p in ProductList
                                        group p by p.Category into categoryGroup
                                        let maxPrice = categoryGroup.Max(prod => prod.UnitPrice)
                                        select new
                                        {
                                            Category = categoryGroup.Key,
                                            MaxPrice = maxPrice,
                                            Products = categoryGroup.Where(prod => prod.UnitPrice == maxPrice)
                                        };

            foreach (var group in highestPricedProducts)
            {
                Console.WriteLine($"{group.Category} (Max Price: {group.MaxPrice:C}):");
                foreach (var product in group.Products)
                    Console.WriteLine($"  - {product.ProductName} ({product.UnitPrice:C})");
            }
            Console.WriteLine();
            #endregion

            #region 14. Get the average price of each category's products
            Console.WriteLine("=== Aggregate Operators - Q14: Average Price per Category ===");
            var averagePricePerCategory = ProductList.GroupBy(p => p.Category)
                                                     .Select(g => new
                                                     {
                                                         Category = g.Key,
                                                         AveragePrice = g.Average(p => p.UnitPrice)
                                                     });

            foreach (var item in averagePricePerCategory)
                Console.WriteLine($"{item.Category}: {item.AveragePrice:C}");
            Console.WriteLine();
            #endregion

            #endregion

            #region LINQ - Set Operators

            #region 1. Find the unique Category names from Product List
            Console.WriteLine("=== Set Operators - Q1: Unique Category Names ===");
            var uniqueCategories = ProductList.Select(p => p.Category).Distinct();
            foreach (var category in uniqueCategories)
                Console.WriteLine(category);
            Console.WriteLine();
            #endregion

            #region 2. Produce a Sequence containing the unique first letter from both product and customer names
            Console.WriteLine("=== Set Operators - Q2: Unique First Letters (Products Union Customers) ===");
            var productFirstLetters = ProductList.Select(p => p.ProductName[0]);
            var customerFirstLetters = CustomerList.Select(c => c.CustomerName[0]);
            var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters);
            Console.WriteLine(string.Join(", ", uniqueFirstLetters));
            Console.WriteLine();
            #endregion

            #region 3. Create one sequence that contains the common first letter from both product and customer names
            Console.WriteLine("=== Set Operators - Q3: Common First Letters (Intersect) ===");
            var commonFirstLetters = productFirstLetters.Intersect(customerFirstLetters);
            Console.WriteLine(string.Join(", ", commonFirstLetters));
            Console.WriteLine();
            #endregion

            #region 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names
            Console.WriteLine("=== Set Operators - Q4: Product First Letters Not in Customer Names (Except) ===");
            var exceptFirstLetters = productFirstLetters.Except(customerFirstLetters);
            Console.WriteLine(string.Join(", ", exceptFirstLetters));
            Console.WriteLine();
            #endregion

            #region 5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            Console.WriteLine("=== Set Operators - Q5: Last 3 Characters of All Product & Customer Names (Concat) ===");
            var productLast3 = ProductList.Select(p => p.ProductName.Length >= 3 ? p.ProductName[^3..] : p.ProductName);
            var customerLast3 = CustomerList.Select(c => c.CustomerName.Length >= 3 ? c.CustomerName[^3..] : c.CustomerName);
            var allLast3 = productLast3.Concat(customerLast3);
            Console.WriteLine($"Count: {allLast3.Count()}, Sample: {string.Join(", ", allLast3.Take(15))}...");
            Console.WriteLine();
            #endregion

            #endregion

            #region LINQ - Partitioning Operators

            #region 1. Get the first 3 orders from customers in Washington
            Console.WriteLine("=== Partitioning Operators - Q1: First 3 Orders from Washington (WA) ===");
            var first3OrdersWA = CustomerList.Where(c => c.Region == "WA")
                                             .SelectMany(c => c.Orders)
                                             .Take(3);
            foreach (var order in first3OrdersWA)
                Console.WriteLine(order);
            Console.WriteLine();
            #endregion

            #region 2. Get all but the first 2 orders from customers in Washington
            Console.WriteLine("=== Partitioning Operators - Q2: Skip First 2 Orders from Washington (WA) ===");
            var skip2OrdersWA = CustomerList.Where(c => c.Region == "WA")
                                            .SelectMany(c => c.Orders)
                                            .Skip(2);
            foreach (var order in skip2OrdersWA.Take(10))
                Console.WriteLine(order);
            Console.WriteLine($"Total remaining WA orders: {skip2OrdersWA.Count()}");
            Console.WriteLine();
            #endregion

            #region 3. Return elements starting from the beginning of the array until a number is hit that is less than its position
            Console.WriteLine("=== Partitioning Operators - Q3: TakeWhile (number >= index) ===");
            int[] partNumbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var takeWhileResult = partNumbers.TakeWhile((number, index) => number >= index);
            Console.WriteLine(string.Join(", ", takeWhileResult));
            Console.WriteLine();
            #endregion

            #region 4. Get the elements of the array starting from the first element divisible by 3
            Console.WriteLine("=== Partitioning Operators - Q4: SkipWhile (not divisible by 3) ===");
            var skipUntilDivBy3 = partNumbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine(string.Join(", ", skipUntilDivBy3));
            Console.WriteLine();
            #endregion

            #region 5. Get the elements of the array starting from the first element less than its position
            Console.WriteLine("=== Partitioning Operators - Q5: SkipWhile (number >= index) ===");
            var skipUntilLessThanIndex = partNumbers.SkipWhile((number, index) => number >= index);
            Console.WriteLine(string.Join(", ", skipUntilLessThanIndex));
            Console.WriteLine();
            #endregion

            #endregion

            #region LINQ - Quantifiers

            #region 1. Determine if any of the words in dictionary_english.txt contain the substring 'ei'
            Console.WriteLine("=== Quantifiers - Q1: Any Word Contains 'ei' ===");
            var containsEi = dictionaryWords.Any(w => w.Contains("ei"));
            Console.WriteLine($"Any word contains 'ei': {containsEi}");
            Console.WriteLine();
            #endregion

            #region 2. Return a grouped list of products only for categories that have at least one product that is out of stock
            Console.WriteLine("=== Quantifiers - Q2: Categories With At Least One Out-of-Stock Product ===");
            var categoriesWithOutOfStock = ProductList.GroupBy(p => p.Category)
                                                      .Where(g => g.Any(p => p.UnitsInStock == 0));

            foreach (var category in categoriesWithOutOfStock)
            {
                Console.WriteLine($"Category: {category.Key}");
                foreach (var product in category)
                    Console.WriteLine($"  {product}");
            }
            Console.WriteLine();
            #endregion

            #region 3. Return a grouped list of products only for categories that have all of their products in stock
            Console.WriteLine("=== Quantifiers - Q3: Categories With All Products In Stock ===");
            var categoriesAllInStock = ProductList.GroupBy(p => p.Category)
                                                  .Where(g => g.All(p => p.UnitsInStock > 0));

            foreach (var category in categoriesAllInStock)
            {
                Console.WriteLine($"Category: {category.Key}");
                foreach (var product in category)
                    Console.WriteLine($"  {product}");
            }
            Console.WriteLine();
            #endregion

            #endregion

            #region LINQ - Grouping Operators

            #region 1. Use group by to partition a list of numbers by their remainder when divided by 5
            Console.WriteLine("=== Grouping Operators - Q1: Numbers Grouped by Remainder mod 5 ===");
            List<int> numbersList = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var remainderGroups = numbersList.GroupBy(n => n % 5);

            foreach (var group in remainderGroups)
            {
                Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");
                foreach (var number in group)
                    Console.WriteLine(number);
            }
            Console.WriteLine();
            #endregion

            #region 2. Uses group by to partition a list of words by their first letter (dictionary_english.txt)
            Console.WriteLine("=== Grouping Operators - Q2: Dictionary Words Grouped by First Letter ===");
            var wordsByFirstLetter = dictionaryWords.GroupBy(w => char.ToUpperInvariant(w[0]))
                                                    .OrderBy(g => g.Key);

            foreach (var group in wordsByFirstLetter)
                Console.WriteLine($"Letter '{group.Key}': {group.Count()} words (e.g. {string.Join(", ", group.Take(5))}...)");
            Console.WriteLine();
            #endregion

            #region 3. Use Group By with a custom comparer that matches words with the same characters together
            Console.WriteLine("=== Grouping Operators - Q3: Group By Anagram Custom Comparer ===");
            string[] anagramArr = { "from", "salt", "earn", " last", "near", "form" };
            var anagramGroups = anagramArr.GroupBy(w => w, new AnagramEqualityComparer());

            foreach (var group in anagramGroups)
            {
                Console.WriteLine("---");
                foreach (var word in group)
                    Console.WriteLine(word.Trim());
            }
            #endregion

            #endregion
        }
    }
}
