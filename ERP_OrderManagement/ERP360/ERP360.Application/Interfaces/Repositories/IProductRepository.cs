using ERP360.Domain.Entities;

namespace ERP360.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);

    Task<IEnumerable<Product>> GetAllAsync();

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);

    Task<bool> ExistsAsync(int id);

    Task<Product?> GetByProductCodeAsync(string productCode);
}