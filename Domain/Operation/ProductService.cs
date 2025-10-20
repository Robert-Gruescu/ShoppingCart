using Examples.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Examples.Domain.Operations
{
    public class ProductService
    {
        private readonly List<Product> _products = new()
        {
            new Product("P001", "Laptop Lenovo", 3500, 5),
            new Product("P002", "Mouse Logitech", 150, 10),
            new Product("P003", "Monitor Dell", 800, 3)
        };

        public Product? FindProductByCode(string code) =>
            _products.FirstOrDefault(p => p.Code == code);

        public void ShowAllProducts()
        {
            Console.WriteLine("=== Produse disponibile ===");
            foreach (var p in _products)
            {
                Console.WriteLine($"{p.Code} | {p.Name} | {p.Price} RON | Stoc: {p.Stock}");
            }
            Console.WriteLine();
        }
    }
}
