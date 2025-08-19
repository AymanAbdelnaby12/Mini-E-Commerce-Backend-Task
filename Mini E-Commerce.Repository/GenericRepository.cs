using Microsoft.EntityFrameworkCore;
using Mini_E_Commerce.Core.Entities;
using Mini_E_Commerce.Core.Repositories;
using Mini_E_Commerce.Core.Specifications;
using Mini_E_Commerce.Repository.Data;
using Mini_E_Commerce.Repository.identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task<T> GetEntityWithSpecAsync(ISpecifications<T> spec)
        {
            return await ApplySpec(spec).FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec)
        {
            return await ApplySpec(spec).ToListAsync();
        }
        private IQueryable<T> ApplySpec(ISpecifications<T> spec)
        {
            return SpecificationEvalutor<T>.GetQuery(_context.Set<T>(), spec);
        }

        public async Task<int> CountAsync(ISpecifications<T> spec)
        {
            return await ApplySpec(spec).CountAsync();
        }

        public async Task AddAsync(T entity)
        => _context.Set<T>().Add(entity);

        public void UpdateAsync(T entity)
        => _context.Set<T>().Update(entity);

        public void DeleteAsync(T entity)
        => _context.Set<T>().Remove(entity);

        public Task SaveChangesAsync()
        {
           return _context.SaveChangesAsync();
        }
    }
}
