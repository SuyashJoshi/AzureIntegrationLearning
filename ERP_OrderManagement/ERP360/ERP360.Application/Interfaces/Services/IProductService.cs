using ERP360.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<int> CreateAsync(
            CreateProductRequest request);

        Task UpdateAsync(
            int id,
            UpdateProductRequest request);

        Task DeleteAsync(int id);

        Task<ProductResponse?> GetByIdAsync(
            int id);

        Task<IEnumerable<ProductResponse>> GetAllAsync();
    }
}
