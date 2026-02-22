using MediatR;
using EShop.Application.Services.Abstracts;

namespace EShop.Application.Behaviors.Common.Command.Product.Delete;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductRequest, DeleteProductResponse>
{
    private readonly IProductService _productService;

    public DeleteProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<DeleteProductResponse> Handle(
        DeleteProductRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _productService.DeleteAsync(request.Id);

        return new DeleteProductResponse
        {
            IsSuccess = response.IsSuccess,
            Message = response.Message
        };
    }
}
