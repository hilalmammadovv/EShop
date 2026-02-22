using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Category.GetById;

public class GetByIdCategoryQueryHandler : IRequestHandler<GetByIdCategoryRequest, GetByIdCategoryResponse>
{
    private readonly ICategoryService _categoryService;

    public GetByIdCategoryQueryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<GetByIdCategoryResponse> Handle(
        GetByIdCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _categoryService.GetByIdAsync(request.Id);

        return new GetByIdCategoryResponse
        {
            Category = response.Data
        };
    }
}
