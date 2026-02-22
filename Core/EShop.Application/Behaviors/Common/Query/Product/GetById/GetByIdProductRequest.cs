using MediatR;

namespace EShop.Application.Behaviors.Common.Query.Product.GetById;

public class GetByIdProductRequest : IRequest<GetByIdProductResponse>
{
    public int Id { get; set; }
}
