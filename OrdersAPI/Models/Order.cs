using System.ComponentModel.DataAnnotations;

namespace OrdersAPI.Models
{
    public class Order
    {

        public int Id { get; set; }
        [Required]
        public string CustomerEmail { get; set; } = string.Empty;

        public string Sku { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total => Quantity * UnitPrice;

        public DateTime CreatedAtUtc { get; set; }

        public OrderStatus Status = OrderStatus.Pending;
    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }


    public class CreateOrderRequest
    {
        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        public string Sku { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Range(0.01, 100000)]
        public decimal UnitPrice { get; set; }


    }
}
