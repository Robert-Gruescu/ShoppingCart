using System;
using Examples.Domain.Operations;
using Examples.Domain.Workflows;

namespace Examples.Domain
{
    class Program
    {
        static void Main(string[] args)
        {
            var productService = new ProductService();
            var workflow = new OrderWorkflow(productService);

            productService.ShowAllProducts();

            Console.Write("Cod produs: ");
            var code = Console.ReadLine();

            Console.Write("Cantitate: ");
            int quantity = int.TryParse(Console.ReadLine(), out var q) ? q : 0;

            Console.Write("Stradă: ");
            var street = Console.ReadLine();

            Console.Write("Oraș: ");
            var city = Console.ReadLine();

            Console.Write("Țară: ");
            var country = Console.ReadLine();

            var result = workflow.PlaceOrder(code, quantity, street, city, country);
            Console.WriteLine($"\nRezultat: {result.Message}");

            Console.WriteLine("\nStocuri actualizate:");
            productService.ShowAllProducts();
        }
    }
}
