using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Product.Delete;

public class DeleteProductRequest : IRequest<DeleteProductResponse>
{
    public int Id { get; set; }
}
