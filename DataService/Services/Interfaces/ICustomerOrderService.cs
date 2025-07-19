using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataModel.Models;

namespace DataService.Services.Interfaces;

public interface ICustomerOrderService
{
    Task AddOrderAsync(CustomerOrder order);
    Task<bool> DeleteOrderAsync(int id);
    Task<CustomerOrder?> GetOrderById(int id);
    Task<IEnumerable<CustomerOrder>> GetAllOrdersAsync();
}

