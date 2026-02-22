using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Category.GetWithProducts;

public class GetCategoryWithProductsQueryHandler : IRequestHandler<GetCategoryWithProductsRequest, GetCategoryWithProductsResponse>
{
    private readonly ICategoryService _categoryService;

    public GetCategoryWithProductsQueryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<GetCategoryWithProductsResponse> Handle(
        GetCategoryWithProductsRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _categoryService.GetCategoryWithProduct();

        return new GetCategoryWithProductsResponse
        {
            Categories = response.Data
        };
    }
}
