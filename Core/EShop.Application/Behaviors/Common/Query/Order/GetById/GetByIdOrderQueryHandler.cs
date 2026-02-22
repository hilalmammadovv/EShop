using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Order.GetById;

public class GetByIdOrderQueryHandler : IRequestHandler<GetByIdOrderRequest, GetByIdOrderResponse>
{
    private readonly IOrderService _orderService;

    public GetByIdOrderQueryHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<GetByIdOrderResponse> Handle(
        GetByIdOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _orderService.GetByIdAsync(request.Id);

        return new GetByIdOrderResponse
        {
            Order = response.Data
        };
    }
}
