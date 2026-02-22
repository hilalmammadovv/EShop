using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Category.Update;

public class UpdateCategoryRequest : IRequest<UpdateCategoryResponse>
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}
