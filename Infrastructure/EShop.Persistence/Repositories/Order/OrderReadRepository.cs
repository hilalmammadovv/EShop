using EShop.Application.Repositories;
using EShop.Domain.Entities.Concretes;
using EShop.Persistence.Datas;
using EShop.Persistence.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace EShop.Persistence.Repositories;

public class OrderReadRepository : ReadGenericRepository<Order>, IOrderReadRepository
{
    public OrderReadRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<Order>> GetOrdersWithCustomerAsync()
    {
        return await _context.Orders.Include(x => x.Customer).ToListAsync();
    }
    
}

