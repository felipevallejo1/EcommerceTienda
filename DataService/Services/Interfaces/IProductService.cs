using DataModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataService.Services.Interfaces;

public interface IProductService
{
    Task AddProductAsync(Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<Product> UpdateProductAsync(Product product);
    Task<Product?> GetProductByNameAsync(string name);
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
}
