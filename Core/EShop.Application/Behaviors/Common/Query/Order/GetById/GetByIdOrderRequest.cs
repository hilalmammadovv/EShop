using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Order.GetById;

public class GetByIdOrderRequest : IRequest<GetByIdOrderResponse>
{
    public int Id { get; set; }
}
