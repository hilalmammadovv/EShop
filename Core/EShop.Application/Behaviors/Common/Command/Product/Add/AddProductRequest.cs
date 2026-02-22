using MediatR;
using EShop.Application.Response;

namespace EShop.Application.Behaviors.Common.Command.Product.Add;

public class AddProductRequest : IRequest<AddProductResponse>
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public double? Price { get; set; }
    public int? Stock { get; set; }
    public int CategoryId { get; set; }
}
