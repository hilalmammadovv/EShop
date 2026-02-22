using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Order.GetWithCustomer;

public class GetOrderWithCustomerQueryHandler
    : IRequestHandler<GetOrderWithCustomerRequest, GetOrderWithCustomerResponse>
{
    private readonly IOrderService _orderService;

    public GetOrderWithCustomerQueryHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<GetOrderWithCustomerResponse> Handle(
        GetOrderWithCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _orderService.GetOrdersWithCustomerAsync();

        return new GetOrderWithCustomerResponse
        {
            Orders = response.Data
        };
    }
}