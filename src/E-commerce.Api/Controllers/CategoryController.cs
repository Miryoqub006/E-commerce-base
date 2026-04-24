using E_commerce.Application.DTOs.Category;
using E_commerce.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _categoryService.GetAllAsync();
        if (result.Count() > 0)
        {
            return Ok(result);
        }
        return NotFound();
    }
    [HttpGet("{id}")]   
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _categoryService.GetByIdAsync(id);
        if (result != null)
        {
            return Ok(result);
        }
        return NotFound();
    }
    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] CreateCategory entity)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var result = await _categoryService.AddAsync(entity);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
    [HttpPut]
    public async Task<IActionResult> UpdateAsync([FromBody] UpdateCategory entity)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _categoryService.UpdateAsync(entity);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _categoryService.DeleteAsync(id);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

}