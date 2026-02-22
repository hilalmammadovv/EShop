using AutoMapper;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Category;
using EShop.Application.Repositories;
using EShop.Application.Response;
using EShop.Application.Services.Abstracts;
using EShop.Domain.Entities.Concretes;

namespace EShop.Persistence.Services.Concretes;

public class CategoryService : ICategoryService
{
    private readonly ICategoryReadRepository _categoryReadRepository;
    private readonly ICategoryWriteRepository _categoryWriteRepository;
    private readonly IMapper _mapper;

    public CategoryService(
        ICategoryReadRepository categoryReadRepository,
        ICategoryWriteRepository categoryWriteRepository,
        IMapper mapper)
    {
        _categoryReadRepository = categoryReadRepository;
        _categoryWriteRepository = categoryWriteRepository;
        _mapper = mapper;
    }

    public async Task<Response<bool>> AddAsync(UpdateCategoryDto model)
    {
        var newCategory = _mapper.Map<Category>(model);

        await _categoryWriteRepository.AddAsync(newCategory);
        await _categoryWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        var category = await _categoryReadRepository.GetByIdAsync(id);

        if (category is null)
            return Response<bool>.Fail();

        await _categoryWriteRepository.Delete(id);
        await _categoryWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<IEnumerable<AllCategoryDto>>> GetAllAsync(PaginationDTO model)
    {
        var categories = await _categoryReadRepository.GetAllAsync();

        var paginated = categories
            .Skip(model.Page * model.PageSize)
            .Take(model.PageSize);

        var dto = _mapper.Map<IEnumerable<AllCategoryDto>>(paginated);

        return Response<IEnumerable<AllCategoryDto>>.Success(dto);
    }

    public async Task<Response<AllCategoryDto?>> GetByIdAsync(int id)
    {
        var category = await _categoryReadRepository.GetByIdAsync(id);

        if (category is null)
            return Response<AllCategoryDto?>.Fail();

        var dto = _mapper.Map<AllCategoryDto>(category);

        return Response<AllCategoryDto?>.Success(dto);
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateCategoryDto model)
    {
        var category = await _categoryReadRepository.GetByIdAsync(id);

        if (category is null)
            return Response<bool>.Fail();

        _mapper.Map(model, category);

        await _categoryWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<List<Category>>> GetCategoryWithProduct()
    {
        var data = await _categoryReadRepository.GetCategoryWithProduct();
        return Response<List<Category>>.Success(data);
    }
}