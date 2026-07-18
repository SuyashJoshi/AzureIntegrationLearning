using ERP360.Domain.Entities;
using ERP360.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ERP360.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Infrastructure.Repositories
{

    public class InventoryRepository : IInventoryRepository
    {
        private readonly ERPDbContext _dbContext;

        public InventoryRepository(
            ERPDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Inventory?> GetByIdAsync(
            int id)
        {
            return await _dbContext.Inventories
                .Include(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Inventory?> GetByProductIdAsync(
            int productId)
        {
            return await _dbContext.Inventories
                .Include(x => x.Product)
                .FirstOrDefaultAsync(
                    x => x.ProductId == productId);
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync()
        {
            return await _dbContext.Inventories
                .Include(x => x.Product)
                .AsNoTracking()
                .OrderBy(x => x.Product.Name)
                .ToListAsync();
        }

        public async Task AddAsync(
            Inventory inventory)
        {
            await _dbContext.Inventories
                .AddAsync(inventory);
        }

        public void Update(
            Inventory inventory)
        {
            _dbContext.Inventories
                .Update(inventory);
        }

        public void Delete(
            Inventory inventory)
        {
            _dbContext.Inventories
                .Remove(inventory);
        }

        public async Task<bool> ExistsForProductAsync(
            int productId)
        {
            return await _dbContext.Inventories
                .AnyAsync(x => x.ProductId == productId);
        }
    }

}
