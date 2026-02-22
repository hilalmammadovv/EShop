using MediatR;
using EShop.Application.DTOS.Customer;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Customer.Update;

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerRequest, UpdateCustomerResponse>
{
    private readonly ICustomerService _customerService;

    public UpdateCustomerCommandHandler(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<UpdateCustomerResponse> Handle(
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.UpdateAsync(request.Id, new UpdateCustomerDto
        {
            Name = request.Name,
            Surname = request.Surname,
            ImageUrl = request.ImageUrl,
            Email = request.Email,
            Password = request.Password
        });

        return new UpdateCustomerResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
