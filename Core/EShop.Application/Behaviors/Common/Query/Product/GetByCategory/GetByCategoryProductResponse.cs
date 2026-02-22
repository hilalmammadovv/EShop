using EShop.Application.DTOS.Product;

namespace EShop.Application.Behaviors.Common.Query.Product.GetByCategory;

public class GetByCategoryProductResponse
{
    public List<AllProductDTO>? Products { get; set; }
}
