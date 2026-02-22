using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Order;
using EShop.Application.Response;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Services.Abstracts;

public interface IOrderService
{
    Task<Response<bool>> AddAsync(UpdateOrderDto model);
    Task<Response<bool>> UpdateAsync(int id, UpdateOrderDto model);
    Task<Response<bool>> DeleteAsync(int id);

    Task<Response<IEnumerable<AllOrderDto>>> GetAllAsync(PaginationDTO model);
    Task<Response<AllOrderDto?>> GetByIdAsync(int id);

    Task<Response<IEnumerable<AllOrderDto>>> GetOrdersWithCustomerAsync();
}