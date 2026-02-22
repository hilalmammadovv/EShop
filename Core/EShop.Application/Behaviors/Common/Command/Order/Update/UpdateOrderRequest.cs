using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Order.Update;

public class UpdateOrderRequest : IRequest<UpdateOrderResponse>
{
    public int Id { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public string? OrderNote { get; set; }
    public decimal? Total { get; set; }
    public int CustomerId { get; set; }
}
