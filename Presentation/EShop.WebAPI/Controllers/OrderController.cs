using EShop.Application.DTOS;
using EShop.Application.DTOS.Order;
using EShop.Application.Services.Abstracts;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTO model)
    {
        var response = await _orderService.GetAllAsync(model);
        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _orderService.GetByIdAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpPost("AddOrder")]
    public async Task<IActionResult> Add([FromBody] UpdateOrderDto model)
    {
        var response = await _orderService.AddAsync(model);

        return response.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = model }, response)
            : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto model)
    {
        var response = await _orderService.UpdateAsync(id, model);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _orderService.DeleteAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpGet("WithCustomer")]
    public async Task<IActionResult> GetOrdersWithCustomer()
    {
        var response = await _orderService.GetOrdersWithCustomerAsync();
        return Ok(response);
    }
}
