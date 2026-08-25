using Microsoft.EntityFrameworkCore;
using OrdersAPI.Infrastructure;
using OrdersAPI.Models;

namespace OrdersAPI.Repositories
{
    public class OrderRepository: IOrderRepository
    {

        private readonly OrdersDbContext _dbContext;

        public OrderRepository(OrdersDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default) =>
            await _dbContext.Orders.AsNoTracking().ToListAsync(cancellationToken);

        public async Task AddAsync(Order order, CancellationToken cancellationToken = default) =>
            await _dbContext.Orders.AddAsync(order, cancellationToken);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            _dbContext.SaveChangesAsync(cancellationToken);
    }
}
