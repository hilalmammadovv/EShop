using EShop.Application.DTOS;
using EShop.Application.DTOS.Customer;
using EShop.Application.Services.Abstracts;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTO model)
    {
        var response = await _customerService.GetAllAsync(model);
        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _customerService.GetByIdAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] UpdateCustomerDto model)
    {
        var response = await _customerService.AddAsync(model);

        return response.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = model }, response)
            : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerDto model)
    {
        var response = await _customerService.UpdateAsync(id, model);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _customerService.DeleteAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpGet("WithOrdersAndProducts")]
    public async Task<IActionResult> GetCustomersWithOrdersAndProducts()
    {
        var response = await _customerService.GetCustomersWithOrdersAndProductsAsync();
        return Ok(response);
    }
}