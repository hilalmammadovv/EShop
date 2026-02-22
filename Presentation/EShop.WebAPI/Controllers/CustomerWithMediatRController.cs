using MediatR;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Behaviors.Common.Query.Customer.GetAll;
using EShop.Application.Behaviors.Common.Query.Customer.GetById;
using EShop.Application.Behaviors.Common.Query.Customer.GetWithOrders;
using EShop.Application.Behaviors.Common.Command.Customer.Add;
using EShop.Application.Behaviors.Common.Command.Customer.Update;
using EShop.Application.Behaviors.Common.Command.Customer.Delete;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerWithMediatRController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomerWithMediatRController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10)
    {
        var response = await _mediator.Send(new GetAllCustomerRequest
        {
            Page = page,
            PageSize = pageSize
        });

        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _mediator.Send(new GetByIdCustomerRequest { Id = id });
        return Ok(response);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] AddCustomerRequest request)
    {
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerRequest request)
    {
        request.Id = id;
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new DeleteCustomerRequest { Id = id });
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpGet("WithOrdersAndProducts")]
    public async Task<IActionResult> GetWithOrdersAndProducts()
    {
        var response = await _mediator.Send(new GetCustomerWithOrdersRequest());
        return Ok(response);
    }
}