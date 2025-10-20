namespace Examples.Domain.Models
{
    public class Order
    {
        public Product Product { get; }
        public int Quantity { get; }
        public Address DeliveryAddress { get; }
        public decimal TotalPrice => Product.Price * Quantity;

        public Order(Product product, int quantity, Address address)
        {
            Product = product;
            Quantity = quantity;
            DeliveryAddress = address;
        }
    }
}
