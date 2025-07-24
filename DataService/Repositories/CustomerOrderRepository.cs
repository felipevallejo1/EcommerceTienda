using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataContext.Data;
using DataModel.Models;
using DataService.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataService.Repositories
{
    public class CustomerOrderRepository : Repository<CustomerOrder>, ICustomerOrderRepository
    {
        private readonly EcommerceDbContext _context;

        public CustomerOrderRepository(EcommerceDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CustomerOrder>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _context.CustomerOrders
            .Where(i => i.CustomerId == customerId)
            .ToListAsync();
        }

        public async Task<IEnumerable<CustomerOrder>> GetOrdersWithDetailsByIdAsync(int customerId)
        {
            var orders = await _context.CustomerOrders
            .Where(i => i.CustomerId == customerId)
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .ToListAsync();

            return orders;
        }

        public override async Task<IEnumerable<CustomerOrder>> GetAllAsync()
        {
            return await _context.CustomerOrders.ToListAsync();
        }

    }
}
