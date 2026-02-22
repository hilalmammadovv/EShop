using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Customer.GetAll;

public class GetAllCustomerRequest : IRequest<GetAllCustomerResponse>
{
    public int Page { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}
