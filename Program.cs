namespace G_NET_12_Adv02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product_Model> catalog = new()

            {            
               new Product_Model { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, stock = 10 },
               new Product_Model { Id = 2, Name = "Smartphone", Category = "Electronics", Price = 800, stock = 20 },
               new Product_Model { Id = 3, Name = "Headphones", Category = "Electronics", Price = 150, stock = 30 },
               new Product_Model { Id = 4, Name = "T-shirt", Category = "Clothes", Price = 30, stock = 100 },
               new Product_Model { Id = 5, Name = "Jeans", Category = "Clothes", Price = 60, stock = 50 },
               new Product_Model { Id = 6, Name = "Chocolate", Category = "Food", Price = 5, stock = 200 },
               new Product_Model { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, stock = 80 },
               new Product_Model { Id = 6, Name = "Coffee ", Category = "Food", Price = 15, stock = 5 },
               new Product_Model { Id = 6, Name = "C# Book", Category = "Books", Price = 45, stock = 80 },
               new Product_Model { Id = 6, Name = "Novel", Category = "Books", Price = 20, stock = 60 },
               new Product_Model { Id = 6, Name = "Jacket", Category = "Clothes", Price = 120, stock = 15 },

            };

            #region Task 1
            //Processes process = new Processes();
            //Console.WriteLine("--- Electronics ---");
            //Console.WriteLine();
            //Func<Product_Model, bool> filterElc = Processes.IsElctronic;
            //var result = process.SearchProduct(catalog, filterElc);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price}$ : Stock ({item.stock})");
            //}
            //Console.WriteLine("----------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("--- Under 50$ ---");
            //Console.WriteLine();
            //Func<Product_Model, bool> filter50 = Processes.Cheaper50;
            //var result1 = process.SearchProduct(catalog, filter50);
            //foreach (var item in result1)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price}$ : Stock ({item.stock})");
            //}
            //Console.WriteLine("----------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("--- In Stock ---");
            //Console.WriteLine();
            //Func<Product_Model, bool> filterStock = Processes.InStock;
            //var result2 = process.SearchProduct(catalog, filterStock);
            //foreach (var item in result2)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price}$ : Stock ({item.stock})");
            //}
            //Console.WriteLine("----------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("--- Clothes Under 100$ ---");
            //Console.WriteLine();
            //Func<Product_Model, bool> filter100 = Processes.Under100;
            //var result3 = process.SearchProduct(catalog, filter100);
            //foreach (var item in result3)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price}$ : Stock ({item.stock})");
            //}
            //Console.WriteLine("----------------------------------------------------------"); 
            #endregion

            #region Task2.1

            //Processes process = new Processes();
            //Console.WriteLine("--- Short Report ---");
            //process.PrintReport(catalog, Product => Console.WriteLine($"{Product.Name} - {Product.Price}$"));
            //Console.WriteLine();
            //Console.WriteLine("----------------------------------------------------------------------------------");
            //Console.WriteLine("--- Detailed Report ---");
            //process.PrintReport(catalog, Product => Console.WriteLine($" [{Product.Category}] {Product.Name} | Price:{Product.Price}$ | Stock:{Product.stock}"));



            #endregion

            #region Task 2.2


            //Processes process = new Processes();
            //Console.WriteLine("--- Summary List ---");
            //List<string> SummaryList = process.TransformProducts(catalog, product => $"{product.Name} - {product.Price}");
            //foreach (var item in SummaryList)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------------");
            //Console.WriteLine("--- Price Labels ---");
            //List<string> PriceLabels = process.TransformProducts(catalog, product => product.Price > 100 ? "Expensive!" : "Affordable");
            //for (int i = 0; i < catalog.Count; i++)
            //{
            //    Console.WriteLine($"{catalog[i].Name}: {PriceLabels[i]}");
            //}


            #endregion

            #region Task 3


            //Processes process = new Processes();
            //Console.WriteLine("-- Low-Stock Alert --");
            //List<Product_Model> LowStock = process.FilterProducts(catalog, product => product.stock < 20);
            //foreach (var item in LowStock)
            //{
            //    Console.WriteLine($"[LOW STOCK] {item.Name}: Only {item.stock} Left!");
            //}

            #endregion

        }
    }
}
