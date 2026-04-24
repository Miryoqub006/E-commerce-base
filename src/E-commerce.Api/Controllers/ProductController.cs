using E_commerce.Application.DTOs;
using E_commerce.Application.DTOs.Product;
using E_commerce.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductController(IProductService productService)
    {
        _productService = productService;
    }
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _productService.GetAllAsync();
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

        var result = await _productService.GetByIdAsync(id);
        if (result != null)
        {
            return Ok(result);
        }
        return NotFound();
    }
    [HttpPost]
    public async Task<ActionResult<ServiceResponse>> AddAsync([FromBody] CreateProduct entity)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _productService.AddAsync(entity);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
    [HttpPut]
    public async Task<ActionResult<ServiceResponse>> UpdateAsync([FromBody] UpdateProduct entity)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _productService.UpdateAsync(entity);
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

        var result = await _productService.DeleteAsync(id);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);

    }
}
