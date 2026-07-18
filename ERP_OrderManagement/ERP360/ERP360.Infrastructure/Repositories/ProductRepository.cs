using ERP360.Application.Interfaces.Repositories;
using ERP360.Domain.Entities;
using ERP360.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Infrastructure.Repositories
{

    public class ProductRepository : IProductRepository
    {
        private readonly ERPDbContext _dbContext;

        public ProductRepository(
            ERPDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Product?> GetByIdAsync(
            int id)
        {
            return await _dbContext.Products
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Product?> GetByProductCodeAsync(
            string productCode)
        {
            return await _dbContext.Products
                .FirstOrDefaultAsync(
                    x => x.ProductCode == productCode);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbContext.Products
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task AddAsync(
            Product product)
        {
            await _dbContext.Products
                .AddAsync(product);
        }

        public void Update(
            Product product)
        {
            _dbContext.Products
                .Update(product);
        }

        public void Delete(
            Product product)
        {
            _dbContext.Products
                .Remove(product);
        }

        public async Task<bool> ExistsAsync(
            int id)
        {
            return await _dbContext.Products
                .AnyAsync(x => x.Id == id);
        }
    }

}
