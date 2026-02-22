using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Product.GetByCategory;

public class GetByCategoryProductQueryHandler : IRequestHandler<GetByCategoryProductRequest, GetByCategoryProductResponse>
{
    private readonly IProductService _productService;

    public GetByCategoryProductQueryHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<GetByCategoryProductResponse> Handle(
        GetByCategoryProductRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _productService.GetProductsByCategoryId(request.CategoryId);

        return new GetByCategoryProductResponse
        {
            Products = response.Data
        };
    }
}
