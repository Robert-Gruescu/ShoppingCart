using Examples.Domain.Models;
using Examples.Domain.Operations;

namespace Examples.Domain.Workflows
{
    public class OrderWorkflow
    {
        private readonly ProductService _productService;

        public OrderWorkflow(ProductService productService)
        {
            _productService = productService;
        }

        public OrderEvent PlaceOrder(string productCode, int quantity, string street, string city, string country)
        {
            if (string.IsNullOrWhiteSpace(productCode) || quantity <= 0)
                return new OrderRejected("Date de intrare invalide.");

            var product = _productService.FindProductByCode(productCode);
            if (product == null)
                return new OrderRejected("Produsul nu există.");

            if (!product.IsInStock(quantity))
                return new OrderRejected("Stoc insuficient.");

            var address = new Address(street, city, country);
            if (!address.IsValid())
                return new OrderRejected("Adresa este invalidă.");

            var order = new Order(product, quantity, address);
            product.DecreaseStock(quantity);

            return new OrderAccepted(order);
        }
    }
}
