using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataContext.Data;
using Microsoft.EntityFrameworkCore;
using DataService.Services.Interfaces;
using DataService.Interfaces;
using DataModel.Models;

namespace DataService.Services;
public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task AddCustomerAsync(Customer customer)
    {
        await _customerRepository.AddAsync(customer);
        await _customerRepository.SaveAsync();
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
        {
            return false;
        }

        await _customerRepository.RemoveAsync(customer);
        await _customerRepository.SaveAsync();

        return true;
    }

    public async Task<Customer?> UpdateCustomer(Customer customer)
    {
        var existingCustomer = await _customerRepository.GetByIdAsync(customer.Id);
        if (existingCustomer == null)
        {
            return null;
        }

        return await _customerRepository.UpdateAsync(customer);
    }

    public async Task<Customer?> GetCustomerByNameAsync(string name)
    {
        return await _customerRepository.GetCustomerByNameAsync(name);
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await _customerRepository.GetCustomerByIdAsync(id);
    }

}

