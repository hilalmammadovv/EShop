using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Customer;
using EShop.Application.Response;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Services.Abstracts;

public interface ICustomerService
{
    Task<Response<bool>> AddAsync(UpdateCustomerDto model);
    Task<Response<bool>> UpdateAsync(int id, UpdateCustomerDto model);
    Task<Response<bool>> DeleteAsync(int id);

    Task<Response<IEnumerable<AllCustomerDto>>> GetAllAsync(PaginationDTO model);
    Task<Response<AllCustomerDto?>> GetByIdAsync(int id);

    Task<Response<List<Customer>>> GetCustomersWithOrdersAndProductsAsync();
}