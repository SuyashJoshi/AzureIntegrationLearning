using ERP360.Application.DTOs;
using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Services
{

    public interface IInventoryService
    {
        Task<int> CreateAsync(
            CreateInventoryRequest request);

        Task UpdateAsync(
            int id,
            UpdateInventoryRequest request);

        Task<InventoryResponse?> GetByIdAsync(
            int id);

        Task<InventoryResponse?> GetByProductIdAsync(
            int productId);

        Task<IEnumerable<InventoryResponse>> GetAllAsync();

        Task IncreaseStockAsync(
            int productId,
            int quantity);

        Task DecreaseStockAsync(
            int productId,
            int quantity);

        Task<bool> IsStockAvailableAsync(
            int productId,
            int quantity);
    }

}
