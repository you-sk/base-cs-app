using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HelloWorld
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public static class LinqSample
    {
        public static void RunSample()
        {
            Console.WriteLine("\n=== LINQ Sample: CSV Processing ===\n");

            string csvFile = "products.csv";
            
            if (!File.Exists(csvFile))
            {
                Console.WriteLine($"Error: {csvFile} not found!");
                return;
            }

            var products = ReadProductsFromCsv(csvFile);
            
            Console.WriteLine($"Total products loaded: {products.Count}\n");

            Console.WriteLine("1. Products sorted by price (ascending):");
            var sortedByPrice = products.OrderBy(p => p.Price);
            PrintProducts(sortedByPrice.Take(5));

            Console.WriteLine("\n2. Top 5 most expensive products:");
            var topExpensive = products.OrderByDescending(p => p.Price).Take(5);
            PrintProducts(topExpensive);

            Console.WriteLine("\n3. Products grouped by category:");
            var groupedByCategory = products.GroupBy(p => p.Category)
                                          .Select(g => new { 
                                              Category = g.Key, 
                                              Count = g.Count(),
                                              AvgPrice = g.Average(p => p.Price)
                                          });
            foreach (var group in groupedByCategory.OrderBy(g => g.Category))
            {
                Console.WriteLine($"  {group.Category}: {group.Count} products, Avg Price: ${group.AvgPrice:F2}");
            }

            Console.WriteLine("\n4. Low stock products (less than 20 units):");
            var lowStock = products.Where(p => p.Stock < 20)
                                 .OrderBy(p => p.Stock);
            PrintProducts(lowStock);

            Console.WriteLine("\n5. Category with highest total value:");
            var categoryValues = products.GroupBy(p => p.Category)
                                       .Select(g => new {
                                           Category = g.Key,
                                           TotalValue = g.Sum(p => p.Price * p.Stock)
                                       })
                                       .OrderByDescending(c => c.TotalValue)
                                       .First();
            Console.WriteLine($"  {categoryValues.Category}: ${categoryValues.TotalValue:F2}");
        }

        private static List<Product> ReadProductsFromCsv(string filename)
        {
            var products = new List<Product>();
            var lines = File.ReadAllLines(filename);
            
            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');
                if (parts.Length == 5)
                {
                    products.Add(new Product
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Category = parts[2],
                        Price = decimal.Parse(parts[3]),
                        Stock = int.Parse(parts[4])
                    });
                }
            }
            
            return products;
        }

        private static void PrintProducts(IEnumerable<Product> products)
        {
            foreach (var p in products)
            {
                Console.WriteLine($"  ID: {p.Id}, {p.Name} ({p.Category}) - ${p.Price:F2}, Stock: {p.Stock}");
            }
        }
    }
}