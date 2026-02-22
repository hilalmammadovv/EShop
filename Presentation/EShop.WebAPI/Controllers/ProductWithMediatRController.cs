using MediatR;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Behaviors.Common.Query.Product.GetAll;
using EShop.Application.Behaviors.Common.Query.Product.GetById;
using EShop.Application.Behaviors.Common.Query.Product.GetByCategory;
using EShop.Application.Behaviors.Common.Command.Product.Add;
using EShop.Application.Behaviors.Common.Command.Product.Update;
using EShop.Application.Behaviors.Common.Command.Product.Delete;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductWithMediatRController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductWithMediatRController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10)
    {
        var response = await _mediator.Send(new GetAllProductRequest
        {
            Page = page,
            PageSize = pageSize
        });

        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _mediator.Send(new GetByIdProductRequest { Id = id });
        return Ok(response);
    }

    [HttpGet("ByCategory/{categoryId}")]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var response = await _mediator.Send(new GetByCategoryProductRequest { CategoryId = categoryId });
        return Ok(response);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] AddProductRequest request)
    {
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        request.Id = id;
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new DeleteProductRequest { Id = id });
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }
}
