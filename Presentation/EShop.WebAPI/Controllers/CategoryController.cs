using EShop.Application.DTOS;
using EShop.Application.DTOS.Category;
using EShop.Application.Services.Abstracts;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTO model)
    {
        var response = await _categoryService.GetAllAsync(model);
        return Ok(response);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _categoryService.GetByIdAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpPost("AddCategory")]
    public async Task<IActionResult> Add([FromBody] UpdateCategoryDto model)
    {
        var response = await _categoryService.AddAsync(model);

        return response.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = model }, response)
            : BadRequest(response);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto model)
    {
        var response = await _categoryService.UpdateAsync(id, model);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _categoryService.DeleteAsync(id);
        return response.IsSuccess ? Ok(response) : NotFound(response);
    }

    [HttpGet("WithProducts")]
    public async Task<IActionResult> GetCategoryWithProducts()
    {
        var response = await _categoryService.GetCategoryWithProduct();
        return Ok(response);
    }
}