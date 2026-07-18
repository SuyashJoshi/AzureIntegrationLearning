using ERP360.Application.Interfaces.Repositories;
using ERP360.Domain.Entities;
using ERP360.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Infrastructure.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ERPDbContext _dbContext;

        public InvoiceRepository(
            ERPDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _dbContext.Invoices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Invoice?> GetByOrderIdAsync(
            int orderId)
        {
            return await _dbContext.Invoices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderId == orderId);
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _dbContext.Invoices
                .AsNoTracking()
                .OrderByDescending(x => x.InvoiceDate)
                .ToListAsync();
        }

        public async Task AddAsync(
            Invoice invoice)
        {
            await _dbContext.Invoices.AddAsync(invoice);
        }

        public void Update(
            Invoice invoice)
        {
            _dbContext.Invoices.Update(invoice);
        }

        public void Delete(
            Invoice invoice)
        {
            _dbContext.Invoices.Remove(invoice);
        }
    }

}
