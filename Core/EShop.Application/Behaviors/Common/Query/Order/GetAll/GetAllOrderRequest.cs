using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Order.GetAll;

public class GetAllOrderRequest : IRequest<GetAllOrderResponse>
{
    public int Page { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}
