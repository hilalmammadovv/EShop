using MediatR;
using EShop.Application.DTOS.Category;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Category.Add;

public class AddCategoryCommandHandler : IRequestHandler<AddCategoryRequest, AddCategoryResponse>
{
    private readonly ICategoryService _categoryService;

    public AddCategoryCommandHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<AddCategoryResponse> Handle(
        AddCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _categoryService.AddAsync(new UpdateCategoryDto
        {
            Name = request.Name,
            Description = request.Description
        });

        return new AddCategoryResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
