namespace G_ASP_NET_96_ADV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = ProductCatalog.GetProducts();


            // =====================================================
            // Task 01 : Smart Product Search
            // =====================================================

            Console.WriteLine("========================================");
            Console.WriteLine("Task 01 : Smart Product Search");
            Console.WriteLine("========================================");


            // 1. All Electronics products
            List<Product> electronics =
                ProductOperations.SearchProducts(
                    catalog,
                    p => p.Category == "Electronics"
                );

            Console.WriteLine("\n1. Electronics Products:");

            foreach (Product product in electronics)
            {
                Console.WriteLine(
                    $"{product.Name} - ${product.Price} - Stock: {product.Stock}"
                );
            }


            // 2. Products cheaper than $50
            List<Product> cheaperThan50 =
                ProductOperations.SearchProducts(
                    catalog,
                    p => p.Price < 50
                );

            Console.WriteLine("\n2. Products cheaper than $50:");

            foreach (Product product in cheaperThan50)
            {
                Console.WriteLine(
                    $"{product.Name} - ${product.Price}"
                );
            }


            // 3. Products that are in stock
            List<Product> inStock =
                ProductOperations.SearchProducts(
                    catalog,
                    p => p.Stock > 0
                );

            Console.WriteLine("\n3. Products in stock:");

            foreach (Product product in inStock)
            {
                Console.WriteLine(
                    $"{product.Name} - Stock: {product.Stock}"
                );
            }


            // 4. Clothing products under $100
            List<Product> clothingUnder100 =
                ProductOperations.SearchProducts(
                    catalog,
                    p => p.Category == "Clothing" && p.Price < 100
                );

            Console.WriteLine("\n4. Clothing products under $100:");

            foreach (Product product in clothingUnder100)
            {
                Console.WriteLine(
                    $"{product.Name} - ${product.Price}"
                );
            }



            
            // Task 03.1 : Custom Report Generator
            

            Console.WriteLine("\n\n========================================");
            Console.WriteLine("Task 03.1 : Custom Report Generator");
            Console.WriteLine("========================================");


            // Scenario 1 : Short Report

            Console.WriteLine("\nScenario 1 : Short Report");

            ProductOperations.PrintReport(
                catalog,
                p =>
                {
                    Console.WriteLine(
                        $"{p.Name} - ${p.Price}"
                    );
                }
            );


            // Scenario 2 : Detailed Report

            Console.WriteLine("\nScenario 2 : Detailed Report");

            ProductOperations.PrintReport(
                catalog,
                p =>
                {
                    Console.WriteLine(
                        $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"
                    );
                }
            );



            // =====================================================
            // Task 03.2 : Transform Products
            // =====================================================

            Console.WriteLine("\n\n========================================");
            Console.WriteLine("Task 03.2 : Transform Products");
            Console.WriteLine("========================================");


            // Scenario 3 : Summary List

            Console.WriteLine("\nScenario 3 : Summary List");

            List<string> summaryList =
                ProductOperations.TransformProducts(
                    catalog,
                    p => $"{p.Name} (${p.Price})"
                );

            foreach (string summary in summaryList)
            {
                Console.WriteLine(summary);
            }


            // Scenario 4 : Price Label

            Console.WriteLine("\nScenario 4 : Price Label");

            List<string> priceLabels =
                ProductOperations.TransformProducts(
                    catalog,
                    p => p.Price > 100
                        ? $"{p.Name}: Expensive!"
                        : $"{p.Name}: Affordable"
                );

            foreach (string label in priceLabels)
            {
                Console.WriteLine(label);
            }



            // =====================================================
            // Task 03.3 : Filter Products
            // =====================================================

            Console.WriteLine("\n\n========================================");
            Console.WriteLine("Task 03.3 : Filter Products");
            Console.WriteLine("========================================");


            // Scenario 5 : Low-Stock Alert

            List<Product> lowStockProducts =
                ProductOperations.FilterProducts(
                    catalog,
                    p => p.Stock < 20
                );

            Console.WriteLine("\nScenario 5 : Low-Stock Alert");

            foreach (Product product in lowStockProducts)
            {
                Console.WriteLine(
                    $"[LOW STOCK] {product.Name}: only {product.Stock} left!"
                );
            }


            Console.WriteLine("\n========================================");
            Console.WriteLine("All Tasks Completed");
            Console.WriteLine("========================================");

            Console.ReadKey();
        }
    }
    }

