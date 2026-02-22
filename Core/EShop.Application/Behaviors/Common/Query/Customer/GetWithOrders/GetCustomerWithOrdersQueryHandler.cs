using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Customer.GetWithOrders;

public class GetCustomerWithOrdersQueryHandler
    : IRequestHandler<GetCustomerWithOrdersRequest, GetCustomerWithOrdersResponse>
{
    private readonly ICustomerService _customerService;

    public GetCustomerWithOrdersQueryHandler(
        ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<GetCustomerWithOrdersResponse> Handle(
        GetCustomerWithOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var response =
            await _customerService.GetCustomersWithOrdersAndProductsAsync();

        return new GetCustomerWithOrdersResponse
        {
            Customers = response.Data
        };
    }
}