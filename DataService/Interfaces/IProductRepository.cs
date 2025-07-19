using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataModel.Models;

namespace DataService.Interfaces;
public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductByCategoryAsync(string category);
    Task<Product?> GetProductByNameAsync(string name);
    Task<Product?> GetProductByIdAsync(int id);
}
