using ERP360.Application.Interfaces.Repositories;
using ERP360.Domain.Entities;
using ERP360.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Infrastructure.Repositories
{

    public class CustomerRepository : ICustomerRepository
    {
        private readonly ERPDbContext _dbContext;

        public CustomerRepository(
            ERPDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Customer?> GetByIdAsync(
            int id)
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToListAsync();
        }

        public async Task AddAsync(
            Customer customer)
        {
            await _dbContext.Customers
                .AddAsync(customer);
        }

        public void Update(
            Customer customer)
        {
            _dbContext.Customers
                .Update(customer);
        }

        public void Delete(
            Customer customer)
        {
            _dbContext.Customers
                .Remove(customer);
        }

        public async Task<bool> ExistsAsync(
            int id)
        {
            return await _dbContext.Customers
                .AnyAsync(x => x.Id == id);
        }

        public async Task<bool> EmailExistsAsync(
            string email)
        {
            return await _dbContext.Customers
                .AnyAsync(x => x.Email == email);
        }

        public async Task<Customer?> GetByEmailAsync(
            string email)
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Email == email);
        }

        public async Task<Customer?> GetByCustomerCodeAsync(
            string customerCode)
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.CustomerCode == customerCode);
        }
    }

}
