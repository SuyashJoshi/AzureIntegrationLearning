using ERP360.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Services
{

    public interface ICustomerService
    {
        Task<int> CreateAsync(
            CreateCustomerRequest request);

        Task UpdateAsync(
            int id,
            UpdateCustomerRequest request);

        Task DeleteAsync(int id);

        Task<CustomerResponse?> GetByIdAsync(
            int id);

        Task<IEnumerable<CustomerResponse>> GetAllAsync();
    }
}
