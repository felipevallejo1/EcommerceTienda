using DataService.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataContext.Data;
using DataModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DataService.Services.Interfaces;
public interface ICustomerService
{
    Task AddCustomerAsync(Customer customer);
    Task<bool> DeleteCustomerAsync(int id);
    Task<Customer> UpdateCustomer(Customer customer);
    Task<Customer?> GetCustomerByNameAsync(string name);
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<IEnumerable<Customer>> GetAllCustomersAsync();
}
