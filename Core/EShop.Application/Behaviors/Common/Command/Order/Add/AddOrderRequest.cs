using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Order.Add;

public class AddOrderRequest : IRequest<AddOrderResponse>
{
    public string? OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public string? OrderNote { get; set; }
    public decimal? Total { get; set; }
    public int CustomerId { get; set; }
}
