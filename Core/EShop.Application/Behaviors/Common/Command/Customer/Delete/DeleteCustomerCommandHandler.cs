using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Customer.Delete;

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerRequest, DeleteCustomerResponse>
{
    private readonly ICustomerService _customerService;

    public DeleteCustomerCommandHandler(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<DeleteCustomerResponse> Handle(
        DeleteCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.DeleteAsync(request.Id);

        return new DeleteCustomerResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
