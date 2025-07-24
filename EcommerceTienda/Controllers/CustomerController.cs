using DataModel.Dtos;
using DataModel.Models;
using DataService.Interfaces;
using DataService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerDto>>>> GetAllCustomers()
    {
        var customers = await _customerService.GetAllCustomersAsync();
        return Ok(new ApiResponse<IEnumerable<CustomerDto>>
        {
            Data = customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Username = c.Username
            }),
            InternalCode = 200,
            Message = "Clientes obtenidos con éxito"
        });
    }

    [HttpPost("create")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> CreateCustomer([FromBody] CustomerDto customerDto)
    {
        if (customerDto == null)
        {
            return BadRequest(new ApiResponse<CustomerDto>
            {
                Data = null,
                InternalCode = 400,
                Message = "Datos inválidos"
            });
        }

        var customer = new Customer
        {
            Name = customerDto.Name,
            Username = customerDto.Username,
            Password = customerDto.Password
        };

        await _customerService.AddCustomerAsync(customer);

        return Ok(new ApiResponse<CustomerDto>
        {
            Data = customerDto,
            InternalCode = 200,
            Message = "Cliente creado correctamente"
        });
    }

    [HttpPut("update")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> UpdateCustomer([FromBody] CustomerDto customer)
    {
        var existing = await _customerService.GetCustomerByIdAsync(customer.Id);
        if (existing == null)
        {
            return NotFound(new ApiResponse<CustomerDto>
            {
                Data = null,
                InternalCode = 404,
                Message = "Cliente no encontrado"
            });
        }

        var updated = new Customer
        {
            Id = customer.Id,
            Name = customer.Name,
            Username = customer.Username,
            Password = customer.Password
        };

        await _customerService.UpdateCustomer(updated);

        return Ok(new ApiResponse<CustomerDto>
        {
            Data = customer,
            InternalCode = 200,
            Message = "Cliente actualizado"
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteCustomer(int id)
    {
        var success = await _customerService.DeleteCustomerAsync(id);
        if (!success)
        {
            return NotFound(new ApiResponse<bool>
            {
                Data = false,
                InternalCode = 404,
                Message = "Cliente no encontrado"
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Data = true,
            InternalCode = 200,
            Message = "Cliente eliminado"
        });
    }
}
