namespace Examples.Domain.Models
{
    public abstract class OrderEvent
    {
        public string Message { get; protected set; } = string.Empty;
    }

    public class OrderAccepted : OrderEvent
    {
        public Order Order { get; }
        public OrderAccepted(Order order)
        {
            Order = order;
            Message = $"✅ Comanda acceptată pentru {order.Product.Name}, total {order.TotalPrice} RON";
        }
    }

    public class OrderRejected : OrderEvent
    {
        public OrderRejected(string reason)
        {
            Message = $"❌ Comanda respinsă: {reason}";
        }
    }
}
