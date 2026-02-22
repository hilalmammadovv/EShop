using EShop.Application.DTOS.Order;

namespace EShop.Application.Behaviors.Common.Query.Order.GetAll;

public class GetAllOrderResponse
{
    public IEnumerable<AllOrderDto>? Orders { get; set; }
}
