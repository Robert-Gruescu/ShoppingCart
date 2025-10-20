namespace Examples.Domain.Models
{
    public class Product
    {
        public string Code { get; }
        public string Name { get; }
        public decimal Price { get; }
        public int Stock { get; private set; }

        public Product(string code, string name, decimal price, int stock)
        {
            Code = code;
            Name = name;
            Price = price;
            Stock = stock;
        }

        public bool IsInStock(int quantity) => Stock >= quantity;

        public void DecreaseStock(int quantity)
        {
            if (IsInStock(quantity))
                Stock -= quantity;
        }
    }
}
