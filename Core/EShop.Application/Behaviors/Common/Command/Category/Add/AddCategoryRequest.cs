using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Category.Add;

public class AddCategoryRequest : IRequest<AddCategoryResponse>
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}
