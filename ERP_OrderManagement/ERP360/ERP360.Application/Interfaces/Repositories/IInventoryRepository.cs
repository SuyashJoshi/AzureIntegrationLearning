using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Repositories
{

    public interface IInventoryRepository
    {
        Task<Inventory?> GetByIdAsync(int id);

        Task<Inventory?> GetByProductIdAsync(int productId);

        Task<IEnumerable<Inventory>> GetAllAsync();

        Task AddAsync(Inventory inventory);

        void Update(Inventory inventory);

        void Delete(Inventory inventory);

        Task<bool> ExistsForProductAsync(int productId);
    }

}
