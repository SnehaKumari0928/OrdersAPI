using OrdersAPI.Infrastructure;
using OrdersAPI.Models;
using OrdersAPI.Repositories;

namespace OrdersAPI.Services
{
    public class OrderService: IOrderService
    {

        private readonly IOrderRepository _repository;
        private readonly IPricingClient _pricingClient;
        private readonly IClock _clock;
        private readonly DiscountCalculator _discountCalculator;

        public OrderService(
       IOrderRepository repository,
       IPricingClient pricingClient,
       IClock clock,
       DiscountCalculator discountCalculator)
        {
            _repository = repository;
            _pricingClient = pricingClient;
            _clock = clock;
            _discountCalculator = discountCalculator;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
        {
            if (request.Quantity <= 0)
            {
                throw new InvalidOrderException("Quantity must be greater than zero.");
            }

            if (request.UnitPrice <= 0)
            {
                throw new InvalidOrderException("Unit price must be greater than zero.");
            }

            var discountRate = await _pricingClient.GetCurrentDiscountRateAsync(request.Sku, cancellationToken);

            var order = new Order
            {
                CustomerEmail = request.CustomerEmail,
                Sku = request.Sku,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice * (1 - discountRate),
                CreatedAtUtc = _clock.UtcNow,
                Status = OrderStatus.Pending
            };

            await _repository.AddAsync(order, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return order;
        }

        public async Task<Order> GetOrderAsync(int id, CancellationToken cancellationToken = default)
        {
            var order = await _repository.GetByIdAsync(id, cancellationToken);
            if (order is null)
            {
                throw new OrderNotFoundException(id);
            }

            return order;
        }

        public Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default) =>
            _repository.GetAllAsync(cancellationToken);
    }
}
