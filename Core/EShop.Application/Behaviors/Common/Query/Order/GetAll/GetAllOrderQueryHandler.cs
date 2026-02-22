using MediatR;
using EShop.Application.DTOS;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Order.GetAll;

public class GetAllOrderQueryHandler : IRequestHandler<GetAllOrderRequest, GetAllOrderResponse>
{
    private readonly IOrderService _orderService;

    public GetAllOrderQueryHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<GetAllOrderResponse> Handle(
        GetAllOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _orderService.GetAllAsync(new PaginationDTO
        {
            Page = request.Page,
            PageSize = request.PageSize
        });

        return new GetAllOrderResponse
        {
            Orders = response.Data
        };
    }
}
