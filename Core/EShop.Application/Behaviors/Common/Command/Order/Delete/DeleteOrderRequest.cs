using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Order.Delete;

public class DeleteOrderRequest : IRequest<DeleteOrderResponse>
{
    public int Id { get; set; }
}
