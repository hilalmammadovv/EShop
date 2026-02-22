using MediatR;
using EShop.Application.DTOS.Category;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Category.Update;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryRequest, UpdateCategoryResponse>
{
    private readonly ICategoryService _categoryService;

    public UpdateCategoryCommandHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<UpdateCategoryResponse> Handle(
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _categoryService.UpdateAsync(request.Id, new UpdateCategoryDto
        {
            Name = request.Name,
            Description = request.Description
        });

        return new UpdateCategoryResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
