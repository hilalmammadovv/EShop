using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Category.Delete;

public class DeleteCategoryRequest : IRequest<DeleteCategoryResponse>
{
    public int Id { get; set; }
}
