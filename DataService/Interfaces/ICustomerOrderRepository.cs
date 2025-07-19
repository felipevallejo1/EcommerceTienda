using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataModel.Models;
using DataService.Repositories;

namespace DataService.Interfaces;
public interface ICustomerOrderRepository : IRepository<CustomerOrder>
{
    Task<IEnumerable<CustomerOrder>> GetOrdersByCustomerIdAsync(int customerId);
    Task<IEnumerable<CustomerOrder>> GetOrdersWithDetailsByIdAsync(int customerId);

}
