using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Category;
using EShop.Application.Response;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Services.Abstracts;

public interface ICategoryService
{
    Task<Response<IEnumerable<AllCategoryDto>>> GetAllAsync(PaginationDTO model);

    Task<Response<bool>> AddAsync(UpdateCategoryDto model);

    Task<Response<bool>> DeleteAsync(int id);

    Task<Response<AllCategoryDto?>> GetByIdAsync(int id);

    Task<Response<bool>> UpdateAsync(int id, UpdateCategoryDto model);

    Task<Response<List<Category>>> GetCategoryWithProduct();
}