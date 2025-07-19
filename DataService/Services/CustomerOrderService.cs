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

  public class CustomerOrderService : ICustomerOrderService
  {
     private readonly ICustomerOrderRepository _customerOrderRepository;
     public CustomerOrderService(ICustomerOrderRepository customerOrderRepository)
     {
         _customerOrderRepository = customerOrderRepository;
     }

     public async Task AddOrderAsync(CustomerOrder order)
     {
         await _customerOrderRepository.AddAsync(order);
         await _customerOrderRepository.SaveAsync();
     }

     public async Task<bool> DeleteOrderAsync(int id)
     {
        var order = await _customerOrderRepository.GetByIdAsync(id);
        if (order == null)
        {
            return false;
        }

        await _customerOrderRepository.RemoveAsync(order);
        await _customerOrderRepository.SaveAsync();
        return true;
     }

     public async Task<IEnumerable<CustomerOrder>> GetAllOrdersAsync()
     {
         return await _customerOrderRepository.GetAllAsync();
     }

     public async Task<CustomerOrder?> GetOrderById(int id)
     {
        var order = await _customerOrderRepository.GetByIdAsync(id);
        return order;
     }

  } 
