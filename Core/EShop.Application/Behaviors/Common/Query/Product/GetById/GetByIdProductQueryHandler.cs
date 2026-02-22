using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Product.GetById;

public class GetByIdProductQueryHandler : IRequestHandler<GetByIdProductRequest, GetByIdProductResponse>
{
    private readonly IProductService _productService;

    public GetByIdProductQueryHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<GetByIdProductResponse> Handle(
        GetByIdProductRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _productService.GetByIdAsync(request.Id);

        return new GetByIdProductResponse
        {
            Product = response.Data
        };
    }
}
