using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);

        Task<IEnumerable<Order>> GetAllAsync();

        Task AddAsync(Order order);

        void Update(Order order);

        void Delete(Order order);
    }

}
