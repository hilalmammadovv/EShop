using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Category.GetAll;

public class GetAllCategoryRequest : IRequest<GetAllCategoryResponse>
{
    public int Page { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}
