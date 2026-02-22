using EShop.Application.DTOS.Customer;

namespace EShop.Application.Behaviors.Common.Query.Customer.GetAll;

public class GetAllCustomerResponse
{
    public IEnumerable<AllCustomerDto>? Customers { get; set; }
}
