using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Customer.GetById;

public class GetByIdCustomerRequest : IRequest<GetByIdCustomerResponse>
{
    public int Id { get; set; }
}
