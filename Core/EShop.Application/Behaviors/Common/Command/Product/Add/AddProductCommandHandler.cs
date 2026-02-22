using MediatR;
using EShop.Application.DTOS.Product;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Product.Add;

public class AddProductCommandHandler : IRequestHandler<AddProductRequest, AddProductResponse>
{
    private readonly IProductService _productService;

    public AddProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<AddProductResponse> Handle(
        AddProductRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _productService.AddAsync(new AddProductDto
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        });

        return new AddProductResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
