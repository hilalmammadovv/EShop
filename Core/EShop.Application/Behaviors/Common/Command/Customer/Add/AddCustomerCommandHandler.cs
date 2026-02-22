using MediatR;
using EShop.Application.DTOS.Customer;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Customer.Add;

public class AddCustomerCommandHandler : IRequestHandler<AddCustomerRequest, AddCustomerResponse>
{
    private readonly ICustomerService _customerService;

    public AddCustomerCommandHandler(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<AddCustomerResponse> Handle(
        AddCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.AddAsync(new UpdateCustomerDto
        {
            Name = request.Name,
            Surname = request.Surname,
            ImageUrl = request.ImageUrl,
            Email = request.Email,
            Password = request.Password
        });

        return new AddCustomerResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
