using AutoMapper;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Customer;
using EShop.Application.Repositories;
using EShop.Application.Response;
using EShop.Application.Services.Abstracts;
using EShop.Domain.Entities.Concretes;

namespace EShop.Persistence.Services.Concretes;

public class CustomerService : ICustomerService
{
    private readonly ICustomerReadRepository _customerReadRepository;
    private readonly ICustomerWriteRepository _customerWriteRepository;
    private readonly IMapper _mapper;

    public CustomerService(
        ICustomerReadRepository customerReadRepository,
        ICustomerWriteRepository customerWriteRepository,
        IMapper mapper)
    {
        _customerReadRepository = customerReadRepository;
        _customerWriteRepository = customerWriteRepository;
        _mapper = mapper;
    }

    public async Task<Response<bool>> AddAsync(UpdateCustomerDto model)
    {
        var newCustomer = _mapper.Map<Customer>(model);

        await _customerWriteRepository.AddAsync(newCustomer);
        await _customerWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<bool>> UpdateAsync(int id, UpdateCustomerDto model)
    {
        var customer = await _customerReadRepository.GetByIdAsync(id);

        if (customer is null)
            return Response<bool>.Fail();

        _mapper.Map(model, customer);

        await _customerWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<bool>> DeleteAsync(int id)
    {
        var customer = await _customerReadRepository.GetByIdAsync(id);

        if (customer is null)
            return Response<bool>.Fail();

        await _customerWriteRepository.Delete(id);
        await _customerWriteRepository.SaveChangeAsync();

        return Response<bool>.Success(true);
    }

    public async Task<Response<IEnumerable<AllCustomerDto>>> GetAllAsync(PaginationDTO model)
    {
        var customers = await _customerReadRepository.GetAllAsync();

        var paginated = customers
            .Skip(model.Page * model.PageSize)
            .Take(model.PageSize);

        var dto = _mapper.Map<IEnumerable<AllCustomerDto>>(paginated);

        return Response<IEnumerable<AllCustomerDto>>.Success(dto);
    }

    public async Task<Response<AllCustomerDto?>> GetByIdAsync(int id)
    {
        var customer = await _customerReadRepository.GetByIdAsync(id);

        if (customer is null)
            return Response<AllCustomerDto?>.Fail();

        var dto = _mapper.Map<AllCustomerDto>(customer);

        return Response<AllCustomerDto?>.Success(dto);
    }

    public async Task<Response<List<Customer>>> GetCustomersWithOrdersAndProductsAsync()
    {
        var data = await _customerReadRepository.GetCustomersWithOrdersAndProductsAsync();
        return Response<List<Customer>>.Success(data);
    }
}