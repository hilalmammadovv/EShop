using System.Collections.Generic;
using AutoMapper;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Product;
using EShop.Application.Repositories;
using EShop.Application.Response;
using EShop.Application.Services.Abstracts;
using EShop.Domain.Entities.Concretes;

namespace EShop.Persistence.Services.Concretes;

public class ProductService : IProductService
{
    private readonly IProductReadRepository _productReadRepository;
    private readonly IProductWriteRepository _productWriteRepository;
    private readonly IMapper _mapper;

    public ProductService(
        IProductReadRepository productReadRepository,
        IProductWriteRepository productWriteRepository,
        IMapper mapper)
    {
        _productReadRepository = productReadRepository;
        _productWriteRepository = productWriteRepository;
        _mapper = mapper;
    }

    public async Task<Response<bool>> AddAsync(AddProductDto model)
    {
        var product = _mapper.Map<Product>(model);

        await _productWriteRepository.AddAsync(product);
        await _productWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateProductDTO model)
    {
        var product = await _productReadRepository.GetByIdAsync(id);

        if (product is null)
            return Response<bool>.Fail();

        _mapper.Map(model, product);
        await _productWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        var product = await _productReadRepository.GetByIdAsync(id);

        if (product is null)
            return Response<bool>.Fail();

        await _productWriteRepository.Delete(id);
        await _productWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<IEnumerable<AllProductDTO>>> GetAllAsync(PaginationDTO model)
    {
        var products = await _productReadRepository.GetAllAsync();

        var paginated = products
            .Skip(model.Page * model.PageSize)
            .Take(model.PageSize);

        var dto = _mapper.Map<IEnumerable<AllProductDTO>>(paginated);

        return Response<IEnumerable<AllProductDTO>>.Success(dto);
    }

    public async Task<Response<AllProductDTO?>> GetByIdAsync(int id)
    {
        var product = await _productReadRepository.GetByIdAsync(id);

        if (product is null)
            return Response<AllProductDTO?>.Fail();

        var dto = _mapper.Map<AllProductDTO>(product);

        return Response<AllProductDTO?>.Success(dto);
    }

    public async Task<Response<List<AllProductDTO>>> GetProductsByCategoryId(int categoryId)
    {
        var products = await _productReadRepository.GetProductsByCategoryId(categoryId);

        var dto = _mapper.Map<List<AllProductDTO>>(products);

        return Response<List<AllProductDTO>>.Success(dto);
    }
}
