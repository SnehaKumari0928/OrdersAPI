using OrdersAPI.Models;

namespace OrdersAPI.Repositories
{
    public interface IOrderRepository
    {

        Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Order order, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
