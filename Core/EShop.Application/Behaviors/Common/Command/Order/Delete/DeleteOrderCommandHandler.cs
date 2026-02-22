using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Order.Delete;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderRequest, DeleteOrderResponse>
{
    private readonly IOrderService _orderService;

    public DeleteOrderCommandHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<DeleteOrderResponse> Handle(
        DeleteOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _orderService.DeleteAsync(request.Id);

        return new DeleteOrderResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
