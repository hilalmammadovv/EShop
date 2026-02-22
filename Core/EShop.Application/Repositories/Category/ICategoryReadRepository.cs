using EShop.Domain.Entities.Concretes;
using EShop.Application.Repositories.Common;

namespace EShop.Application.Repositories;

public interface ICategoryReadRepository : IReadGenericRepository<Category>
{
    Task<List<Category>> GetCategoryWithProduct();


}
