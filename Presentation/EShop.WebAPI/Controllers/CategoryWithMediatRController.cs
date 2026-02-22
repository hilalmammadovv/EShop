using EShop.Application.Behaviors.Common.Command.Category.Add;
using EShop.Application.Behaviors.Common.Command.Category.Delete;
using EShop.Application.Behaviors.Common.Command.Category.Update;
using EShop.Application.Behaviors.Common.Query.Category.GetAll;
using EShop.Application.Behaviors.Common.Query.Category.GetById;
using EShop.Application.Behaviors.Common.Query.Category.GetWithProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryWithMediatRController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoryWithMediatRController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10)
    {
        var response = await _mediator.Send(new GetAllCategoryRequest
        {
            Page = page,
            PageSize = pageSize
        });

        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _mediator.Send(new GetByIdCategoryRequest { Id = id });
        return Ok(response);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] AddCategoryRequest request)
    {
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request)
    {
        request.Id = id;
        var response = await _mediator.Send(request);

        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new DeleteCategoryRequest
        {
            Id = id
        });

        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpGet("WithProducts")]
    public async Task<IActionResult> GetWithProducts()
    {
        var response = await _mediator.Send(new GetCategoryWithProductsRequest());
        return Ok(response);
    }
}