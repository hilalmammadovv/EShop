using EShop.Application.DTOS.Order;

namespace EShop.Application.Behaviors.Common.Query.Order.GetWithCustomer;

public class GetOrderWithCustomerResponse
{
    public IEnumerable<AllOrderDto>? Orders { get; set; }
}
