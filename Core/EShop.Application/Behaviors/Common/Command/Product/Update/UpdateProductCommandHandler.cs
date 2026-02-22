using MediatR;
using EShop.Application.DTOS.Product;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Product.Update;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductRequest, UpdateProductResponse>
{
    private readonly IProductService _productService;

    public UpdateProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<UpdateProductResponse> Handle(
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _productService.UpdateAsync(request.Id, new UpdateProductDTO
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        });

        return new UpdateProductResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
