namespace OrdersAPI.Services
{
    public class DiscountCalculator
    {

        public decimal CalculateDiscountRate(int quantity)
        {
            return quantity switch
            {
                <= 0 => throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive."),
                < 10 => 0.00m,
                < 50 => 0.05m,
                < 100 => 0.10m,
                _ => 0.15m
            };
        }

        public decimal ApplyDiscount(decimal unitPrice, int quantity)
        {
            var rate = CalculateDiscountRate(quantity);
            var total = unitPrice * quantity;
            return Math.Round(total - (total * rate), 2);
        }
    }
}
