using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataService.Interfaces;
using Microsoft.EntityFrameworkCore;
using DataContext.Data;

namespace DataService.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly EcommerceDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(EcommerceDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            throw new NotImplementedException(); ;
        }

        public virtual async Task<T> RemoveAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<T?> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

    }
}
