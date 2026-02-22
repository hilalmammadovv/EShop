using MediatR;
using EShop.Application.DTOS;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Query.Category.GetAll;

public class GetAllCategoryQueryHandler : IRequestHandler<GetAllCategoryRequest, GetAllCategoryResponse>
{
    private readonly ICategoryService _categoryService;

    public GetAllCategoryQueryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<GetAllCategoryResponse> Handle(
        GetAllCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _categoryService.GetAllAsync(new PaginationDTO
        {
            Page = request.Page,
            PageSize = request.PageSize
        });

        return new GetAllCategoryResponse
        {
            Categories = response.Data
        };
    }
}
