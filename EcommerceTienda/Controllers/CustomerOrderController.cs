using DataModel.Models;
using DataService.Interfaces;
using DataService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerOrderController : ControllerBase
{
    private readonly ICustomerOrderService _customerOrderService;

    public CustomerOrderController(ICustomerOrderService customerOrderService)
    {
        _customerOrderService = customerOrderService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerOrder>>>> GetAllOrders()
    {
        var orders = await _customerOrderService.GetAllOrdersAsync();

        if (orders == null || !orders.Any())
        {
            return NotFound(new ApiResponse<IEnumerable<CustomerOrder>>
            {
                Data = null,
                InternalCode = 400,
                Message = "No hay ordenes para mostrar"
            });
        }

        return Ok(new ApiResponse<IEnumerable<CustomerOrder>>
        {
            Data = orders,
            InternalCode = 200,
            Message = "Órdenes obtenidas correctamente"
        });
    }

    [HttpPost("create")]
    public async Task<ActionResult<ApiResponse<CustomerOrder>>> CreateOrder([FromBody] CustomerOrder order)
    {
        if (order == null)
        {
            return BadRequest(new ApiResponse<CustomerOrder>
            {
                Data = null,
                InternalCode = 400,
                Message = "Datos inválidos"
            });
        }

        await _customerOrderService.AddOrderAsync(order);

        return Ok(new ApiResponse<CustomerOrder>
        {
            Data = order,
            InternalCode = 200,
            Message = "Orden creada correctamente"
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteOrder(int id)
    {
        var success = await _customerOrderService.DeleteOrderAsync(id);

        if (!success)
        {
            return NotFound(new ApiResponse<bool>
            {
                Data = false,
                InternalCode = 404,
                Message = "Orden no encontrada"
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Data = true,
            InternalCode = 200,
            Message = "Orden eliminada correctamente"
        });
    }
}
