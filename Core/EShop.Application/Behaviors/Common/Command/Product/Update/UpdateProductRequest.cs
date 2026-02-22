using MediatR;

namespace EShop.Application.Behaviors.Common.Command.Product.Update;

public class UpdateProductRequest : IRequest<UpdateProductResponse>
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public double? Price { get; set; }
    public int? Stock { get; set; }
    public int CategoryId { get; set; }
}
