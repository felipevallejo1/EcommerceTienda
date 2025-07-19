using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DataService.Interfaces;
public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetCustomerByNameAsync(string name);
    Task<Customer?> GetCustomerByUsernameAsync(string username);
    Task<Customer?> GetCustomerByIdAsync(int id);
}
