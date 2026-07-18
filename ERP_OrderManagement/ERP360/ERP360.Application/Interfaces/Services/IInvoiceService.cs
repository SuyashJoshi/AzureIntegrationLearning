using ERP360.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Services
{
    public interface IInvoiceService
    {
        Task<int> GenerateInvoiceAsync(
            int orderId);

        Task<InvoiceResponse?> GetByIdAsync(
            int id);

        Task<InvoiceResponse?> GetByOrderIdAsync(
            int orderId);

        Task<IEnumerable<InvoiceResponse>> GetAllAsync();
    }
}
