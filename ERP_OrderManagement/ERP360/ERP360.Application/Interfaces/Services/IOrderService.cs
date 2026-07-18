using ERP360.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Services
{

    public interface IOrderService
    {
        Task<int> CreateAsync(
            CreateOrderRequest request);

        Task ConfirmAsync(int id);

        Task CancelAsync(int id);

        Task<OrderResponse?> GetByIdAsync(
            int id);

        Task<IEnumerable<OrderResponse>> GetAllAsync();
    }

}
