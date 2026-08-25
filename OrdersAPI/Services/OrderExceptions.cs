namespace OrdersAPI.Services
{
    public class OrderExceptions
    {
    }

    public class InvalidOrderException : Exception
    {
        public InvalidOrderException(string message) : base(message) { }
    }

    public class OrderNotFoundException : Exception
    {
        public int OrderId { get; }

        public OrderNotFoundException(int orderId) : base($"Order {orderId} was not found.")
        {
            OrderId = orderId;
        }
    }

}