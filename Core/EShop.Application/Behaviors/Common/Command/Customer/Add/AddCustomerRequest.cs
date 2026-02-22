using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Customer.Add;

public class AddCustomerRequest : IRequest<AddCustomerResponse>
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? ImageUrl { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
}
