using OrdersAPI.Models;

namespace OrdersAPI.Services
{
    public interface IOrderService
    {

        Task<Order> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
        Task<Order> GetOrderAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default);

    }
}
