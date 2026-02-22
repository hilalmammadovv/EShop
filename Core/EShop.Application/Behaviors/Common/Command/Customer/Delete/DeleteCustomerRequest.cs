using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Customer.Delete;

public class DeleteCustomerRequest : IRequest<DeleteCustomerResponse>
{
    public int Id { get; set; }
}
