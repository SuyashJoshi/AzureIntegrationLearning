using ERP360.Application.Interfaces.Repositories;
using ERP360.Domain.Entities;
using ERP360.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ERPDbContext _dbContext;

        public OrderRepository(
            ERPDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _dbContext.Orders
                .Include(x => x.Customer)
                .Include(x => x.OrderItems)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _dbContext.Orders
                .Include(x => x.Customer)
                .Include(x => x.OrderItems)
                    .ThenInclude(x => x.Product)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(Order order)
        {
            await _dbContext.Orders.AddAsync(order);
        }

        public void Update(Order order)
        {
            _dbContext.Orders.Update(order);
        }

        public void Delete(Order order)
        {
            _dbContext.Orders.Remove(order);
        }
    }


}
