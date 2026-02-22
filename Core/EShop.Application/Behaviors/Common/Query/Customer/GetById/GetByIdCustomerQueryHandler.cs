using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Customer.GetById;

public class GetByIdCustomerQueryHandler : IRequestHandler<GetByIdCustomerRequest, GetByIdCustomerResponse>
{
    private readonly ICustomerService _customerService;

    public GetByIdCustomerQueryHandler(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<GetByIdCustomerResponse> Handle(
        GetByIdCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _customerService.GetByIdAsync(request.Id);

        return new GetByIdCustomerResponse
        {
            Customer = response.Data
        };
    }
}
