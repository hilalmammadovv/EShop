using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Category.Delete;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryRequest, DeleteCategoryResponse>
{
    private readonly ICategoryService _categoryService;

    public DeleteCategoryCommandHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<DeleteCategoryResponse> Handle(
        DeleteCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _categoryService.DeleteAsync(request.Id);

        return new DeleteCategoryResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
