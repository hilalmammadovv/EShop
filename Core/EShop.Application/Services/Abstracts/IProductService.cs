using EShop.Application.DTOS;
using EShop.Application.DTOS.Product;
using EShop.Application.Response;

namespace EShop.Application.Services.Abstracts;

public interface IProductService
{
    Task<Response<bool>> AddAsync(AddProductDto model);
    Task<Response<bool>> UpdateAsync(int id, UpdateProductDTO model);
    Task<Response<bool>> DeleteAsync(int id);
    Task<Response<IEnumerable<AllProductDTO>>> GetAllAsync(PaginationDTO model);
    Task<Response<AllProductDTO?>> GetByIdAsync(int id);
    Task<Response<List<AllProductDTO>>> GetProductsByCategoryId(int categoryId);
}
