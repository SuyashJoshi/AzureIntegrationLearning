using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Repositories
{

    public interface IInvoiceRepository
    {
        Task<Invoice?> GetByIdAsync(int id);

        Task<Invoice?> GetByOrderIdAsync(int orderId);

        Task<IEnumerable<Invoice>> GetAllAsync();

        Task AddAsync(Invoice invoice);

        void Update(Invoice invoice);

        void Delete(Invoice invoice);
    }

}
