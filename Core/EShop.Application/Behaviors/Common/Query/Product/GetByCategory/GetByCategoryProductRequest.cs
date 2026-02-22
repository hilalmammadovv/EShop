using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Product.GetByCategory;

public class GetByCategoryProductRequest : IRequest<GetByCategoryProductResponse>
{
    public int CategoryId { get; set; }
}
