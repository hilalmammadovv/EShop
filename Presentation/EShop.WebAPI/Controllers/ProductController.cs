using EShop.Application.DTOS;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.DTOS.Product;
using EShop.Application.Services.Abstracts;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]

public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTO model)
    {
        var response = await _productService.GetAllAsync(model);
        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _productService.GetByIdAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpPost("AddProduct")]
    public async Task<IActionResult> Add([FromBody] AddProductDto model)
    {
        var response = await _productService.AddAsync(model);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDTO model)
    {
        var response = await _productService.UpdateAsync(id, model);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _productService.DeleteAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpGet("ByCategory/{categoryId}")]
    public async Task<IActionResult> GetProductsByCategoryId(int categoryId)
    {
        var response = await _productService.GetProductsByCategoryId(categoryId);
        return Ok(response);
    }
}
