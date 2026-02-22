using EShop.Application.DTOS.Category;

namespace EShop.Application.Behaviors.Common.Query.Category.GetAll;

public class GetAllCategoryResponse
{
    public IEnumerable<AllCategoryDto>? Categories { get; set; }
}
