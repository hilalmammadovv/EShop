using MediatR;
using EShop.Application.DTOS;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Customer.GetAll;

public class GetAllCustomerQueryHandler : IRequestHandler<GetAllCustomerRequest, GetAllCustomerResponse>
{
    private readonly ICustomerService _customerService;

    public GetAllCustomerQueryHandler(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<GetAllCustomerResponse> Handle(
        GetAllCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.GetAllAsync(new PaginationDTO
        {
            Page = request.Page,
            PageSize = request.PageSize
        });

        return new GetAllCustomerResponse
        {
            Customers = response.Data
        };
    }
}
