using MediatR;
using EShop.Application.DTOS.Order;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Order.Update;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderRequest, UpdateOrderResponse>
{
    private readonly IOrderService _orderService;

    public UpdateOrderCommandHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<UpdateOrderResponse> Handle(
        UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _orderService.UpdateAsync(request.Id, new UpdateOrderDto
        {
            OrderNumber = request.OrderNumber,
            OrderDate = request.OrderDate,
            OrderNote = request.OrderNote,
            Total = request.Total,
            CustomerId = request.CustomerId
        });

        return new UpdateOrderResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
