using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Order;
using EShop.Application.Repositories;
using EShop.Application.Response;
using EShop.Application.Services.Abstracts;
using EShop.Domain.Entities.Concretes;


namespace EShop.Persistence.Services.Concretes;

public class OrderService : IOrderService
{
    private readonly IOrderReadRepository _orderReadRepository;
    private readonly IOrderWriteRepository _orderWriteRepository;
    private readonly IMapper _mapper;

    public OrderService(
        IOrderReadRepository orderReadRepository,
        IOrderWriteRepository orderWriteRepository,
        IMapper mapper)
    {
        _orderReadRepository = orderReadRepository;
        _orderWriteRepository = orderWriteRepository;
        _mapper = mapper;
    }

    public async Task<Response<bool>> AddAsync(UpdateOrderDto model)
    {
        var order = _mapper.Map<Order>(model);

        await _orderWriteRepository.AddAsync(order);
        await _orderWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        var order = await _orderReadRepository.GetByIdAsync(id);

        if (order is null)
            return Response<bool>.Fail();

        await _orderWriteRepository.Delete(id);
        await _orderWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<IEnumerable<AllOrderDto>>> GetAllAsync(PaginationDTO model)
    {
        var orders = await _orderReadRepository.GetAllAsync();

        var paginated = orders
            .Skip(model.Page * model.PageSize)
            .Take(model.PageSize);

        var dto = _mapper.Map<IEnumerable<AllOrderDto>>(paginated);

        return Response<IEnumerable<AllOrderDto>>.Success(dto);
    }

    public async Task<Response<AllOrderDto?>> GetByIdAsync(int id)
    {
        var order = await _orderReadRepository.GetByIdAsync(id);

        if (order is null)
            return Response<AllOrderDto?>.Fail();

        var dto = _mapper.Map<AllOrderDto>(order);

        return Response<AllOrderDto?>.Success(dto);
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateOrderDto model)
    {
        var order = await _orderReadRepository.GetByIdAsync(id);

        if (order is null)
            return Response<bool>.Fail();

        _mapper.Map(model, order);

        await _orderWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<IEnumerable<AllOrderDto>>> GetOrdersWithCustomerAsync()
    {
        var orders = await _orderReadRepository.GetOrdersWithCustomerAsync();

        var dto = _mapper.Map<IEnumerable<AllOrderDto>>(orders);

        return Response<IEnumerable<AllOrderDto>>.Success(dto);
    }

    
}