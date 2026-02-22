using MediatR;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Behaviors.Common.Query.Order.GetAll;
using EShop.Application.Behaviors.Common.Query.Order.GetById;
using EShop.Application.Behaviors.Common.Query.Order.GetWithCustomer;
using EShop.Application.Behaviors.Common.Command.Order.Add;
using EShop.Application.Behaviors.Common.Command.Order.Update;
using EShop.Application.Behaviors.Common.Command.Order.Delete;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderWithMediatRController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderWithMediatRController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10)
    {
        var response = await _mediator.Send(new GetAllOrderRequest
        {
            Page = page,
            PageSize = pageSize
        });

        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _mediator.Send(new GetByIdOrderRequest { Id = id });
        return Ok(response);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] AddOrderRequest request)
    {
        var response = await _mediator.Send(request);
        return Ok(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderRequest request)
    {
        request.Id = id;
        var response = await _mediator.Send(request);
        return Ok(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new DeleteOrderRequest { Id = id });
        return Ok(response);
    }

    [HttpGet("WithCustomer")]
    public async Task<IActionResult> GetOrdersWithCustomer()
    {
        var response = await _mediator.Send(new GetOrderWithCustomerRequest());
        return Ok(response);
    }
}