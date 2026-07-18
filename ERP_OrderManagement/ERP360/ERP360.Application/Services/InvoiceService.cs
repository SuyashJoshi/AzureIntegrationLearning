using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Repositories;
using ERP360.Application.Interfaces.Services;
using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Services
{


    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork)
        {
            _invoiceRepository = invoiceRepository;
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> GenerateInvoiceAsync(
            int orderId)
        {
            var order =
                await _orderRepository.GetByIdAsync(orderId);

            if (order is null)
            {
                throw new KeyNotFoundException(
                    $"Order with Id {orderId} was not found.");
            }

            var existingInvoice =
                await _invoiceRepository
                    .GetByOrderIdAsync(orderId);

            if (existingInvoice is not null)
            {
                return existingInvoice.Id;
            }

            var invoice = new Invoice
            {
                OrderId = order.Id,
                InvoiceNumber = GenerateInvoiceNumber(),
                Amount = order.TotalAmount,
                InvoiceDate = DateTime.UtcNow
            };

            await _invoiceRepository.AddAsync(invoice);

            await _unitOfWork.SaveChangesAsync();

            return invoice.Id;
        }

        public async Task<InvoiceResponse?> GetByIdAsync(
            int id)
        {
            var invoice =
                await _invoiceRepository.GetByIdAsync(id);

            if (invoice is null)
            {
                return null;
            }

            return MapInvoiceResponse(invoice);
        }

        public async Task<InvoiceResponse?> GetByOrderIdAsync(
            int orderId)
        {
            var invoice =
                await _invoiceRepository.GetByOrderIdAsync(orderId);

            if (invoice is null)
            {
                return null;
            }

            return MapInvoiceResponse(invoice);
        }

        public async Task<IEnumerable<InvoiceResponse>> GetAllAsync()
        {
            var invoices =
                await _invoiceRepository.GetAllAsync();

            return invoices.Select(MapInvoiceResponse);
        }

        private static InvoiceResponse MapInvoiceResponse(
            Invoice invoice)
        {
            return new InvoiceResponse
            {
                Id = invoice.Id,
                OrderId = invoice.OrderId,
                InvoiceNumber = invoice.InvoiceNumber,
                Amount = invoice.Amount,
                InvoiceDate = invoice.InvoiceDate
            };
        }

        private static string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
        }
    }

}
