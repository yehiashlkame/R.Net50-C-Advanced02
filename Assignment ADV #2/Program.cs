namespace Assignment_ADV__2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment ADV #2");

            #region Catalog
            List<Product> catalog = new()
            {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            }; 
            #endregion

            ///////////////////////////////////////////////////////////////////////////////////////

            #region Smart Product Search

            // Func is used because we need a condition
            // that takes a Product and returns true or false

            static List<Product> SearchProducts(
                List<Product> products,
                Func<Product, bool> filter)
            {
                List<Product> result = new();

                foreach (Product p in products)
                {
                    if (filter(p))
                    {
                        result.Add(p);
                    }
                }

                return result;
            }



            
            List<Product> electronics = SearchProducts(
                catalog, p => p.Category == "Electronics");

            
            List<Product> under50 = SearchProducts(
                catalog, p => p.Price < 50);

            
            List<Product> inStock = SearchProducts(
                catalog, p => p.Stock > 0);

            
            List<Product> clothing = SearchProducts(
                catalog, p => p.Category == "Clothing" && p.Price < 100);


            static void PrintProducts(string title, List<Product> products)
            {
                Console.WriteLine("--- " + title + " ---");

                foreach (Product p in products)
                {
                    Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
                }
            }

            PrintProducts("Electronics", electronics);
            PrintProducts("Under $50", under50);
            PrintProducts("In Stock", inStock);
            PrintProducts("Clothing Under $100", clothing);

            #endregion

            ///////////////////////////////////////////////////////////////////////////////////////

            #region Custom Report Generator

            // Action<Product> is used because we perform an action on each product
            // without returning any value

            static void PrintReport(List<Product> products, Action<Product> action)
            {
                foreach (Product p in products)
                {
                    action(p);
                }
            }

            
            Console.WriteLine("--- Short Report ---");

            PrintReport(catalog, p =>
            {
                Console.WriteLine($"{p.Name} - ${p.Price}");
            });


            
            Console.WriteLine("\n--- Detailed Report ---");

            PrintReport(catalog, p =>
            {
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            });

            #endregion

            ///////////////////////////////////////////////////////////////////////////////////////

            #region Transform Products

            // Func is used because we transform each Product into a String

            static List<string> TransformProducts(List<Product> products, Func<Product, string> func)
            {
                List<string> result = new();

                foreach (Product p in products)
                {
                    result.Add(func(p));
                }

                return result;
            }

            
            Console.WriteLine("\n--- Summary List ---");

            List<string> summary = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");

            foreach (string item in summary)
            {
                Console.WriteLine(item);
            }


            
            Console.WriteLine("\n--- Price Labels ---");

            List<string> labels = TransformProducts(catalog, p =>
                $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");

            foreach (string item in labels)
            {
                Console.WriteLine(item);
            }
            #endregion

            ///////////////////////////////////////////////////////////////////////////////////////

            #region Filter Products

            // Predicate is used because we need to check a condition
            // and return true or false for each product

            static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
            {
                List<Product> result = new();

                foreach (Product p in products)
                {
                    if (condition(p))
                    {
                        result.Add(p);
                    }
                }

                return result;
            }

            
            Console.WriteLine("\n--- Low-Stock Alert ---");

            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);

            foreach (Product p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            } 
            #endregion



        }
    }
}
