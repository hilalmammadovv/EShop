using MediatR;
using EShop.Application.DTOS.Order;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Order.Add;

public class AddOrderCommandHandler : IRequestHandler<AddOrderRequest, AddOrderResponse>
{
    private readonly IOrderService _orderService;

    public AddOrderCommandHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<AddOrderResponse> Handle(
        AddOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _orderService.AddAsync(new UpdateOrderDto
        {
            OrderNumber = request.OrderNumber,
            OrderDate = request.OrderDate,
            OrderNote = request.OrderNote,
            Total = request.Total,
            CustomerId = request.CustomerId
        });

        return new AddOrderResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
