using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Category.GetById;

public class GetByIdCategoryRequest : IRequest<GetByIdCategoryResponse>
{
    public int Id { get; set; }
}
