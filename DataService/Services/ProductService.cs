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
   public class ProductService : IProductService
   {
      private readonly IProductRepository _productRepository;

      public ProductService(IProductRepository productRepository)
      {
          _productRepository = productRepository;
      }
      
      public async Task AddProductAsync(Product product)
      {
         await _productRepository.AddAsync(product);
         await _productRepository.SaveAsync();
      }  
     
      public async Task<Product> UpdateProductAsync(Product product)
      {
         await _productRepository.UpdateAsync(product);
         await _productRepository.SaveAsync();
         return product;

      }

      public async Task<bool> DeleteProductAsync(int id)
      {
          var product = await _productRepository.GetByIdAsync(id);
          
          if (product == null)
          {
            return false;
          }

          await _productRepository.RemoveAsync(product);
          await _productRepository.SaveAsync();
          return true;
      }

      public async Task<IEnumerable<Product>> GetAllProductsAsync()
      {
         return await _productRepository.GetAllAsync();
      }

      public async Task<Product?> GetProductByNameAsync(string name)
      {
         return await _productRepository.GetProductByNameAsync(name);
      }
      public async Task<Product?> GetProductByIdAsync(int id)
      {
        return await _productRepository.GetProductByIdAsync(id);
      }

   }
