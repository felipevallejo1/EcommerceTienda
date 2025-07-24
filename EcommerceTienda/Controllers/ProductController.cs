using DataModel.Dtos;
using DataModel.Models;
using DataService.Interfaces;
using DataService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<Product>>>> GetAllProducts()
    {
        var products = await _productService.GetAllProductsAsync();

        return Ok(new ApiResponse<IEnumerable<Product>>
        {
            Data = products,
            InternalCode = 200,
            Message = "Productos obtenidos correctamente"
        });
    }

    [HttpPost("create")]
    public async Task<ActionResult<ApiResponse<Product>>> CreateProduct([FromBody] Product product)
    {
        if (product == null)
        {
            return BadRequest(new ApiResponse<Product>
            {
                Data = null,
                InternalCode = 400,
                Message = "Datos inválidos"
            });
        }

        await _productService.AddProductAsync(product);

        return Ok(new ApiResponse<Product>
        {
            Data = product,
            InternalCode = 200,
            Message = "Producto creado correctamente"
        });
    }

    [HttpPut("update")]
    public async Task<ActionResult<ApiResponse<Product>>> UpdateProduct([FromBody] Product product)
    {
        await _productService.UpdateProductAsync(product);

        return Ok(new ApiResponse<Product>
        {
            Data = product,
            InternalCode = 200,
            Message = "Producto actualizado correctamente"
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteProduct(int id)
    {
        var success = await _productService.DeleteProductAsync(id);

        if (!success)
        {
            return NotFound(new ApiResponse<bool>
            {
                Data = false,
                InternalCode = 404,
                Message = "Producto no encontrado"
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Data = true,
            InternalCode = 200,
            Message = "Producto eliminado"
        });
    }
}
