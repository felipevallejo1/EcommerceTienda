using DataContext.Data;
using DataService.Interfaces;
using DataModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DataService.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    private readonly EcommerceDbContext _context;

    public CustomerRepository(EcommerceDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Customer?> GetCustomerByNameAsync(string name)
    {
        var customer = await _context.Customers
       .FirstOrDefaultAsync(u => u.Name == name);

        return customer;
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers
        .FirstOrDefaultAsync(u => u.Id == id);

        return customer;

    }
    public async Task<Customer?> GetCustomerByUsernameAsync(string username)
    {
        var customer = await _context.Customers
        .FirstOrDefaultAsync(u => u.Username == username);

        return customer;
    }

    public override async Task<Customer> AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public override async Task<Customer> RemoveAsync(Customer customer)
    {
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return customer;

    }

    public override async Task<Customer> UpdateAsync(Customer customer)
    {
        var existingCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == customer.Id);
        if (existingCustomer == null)
        {
            return null;
        }
        
        existingCustomer.Name = customer.Name;
        existingCustomer.Username = customer.Username;
        existingCustomer.Password = customer.Password;

        await _context.SaveChangesAsync();
        return existingCustomer;
    }
}