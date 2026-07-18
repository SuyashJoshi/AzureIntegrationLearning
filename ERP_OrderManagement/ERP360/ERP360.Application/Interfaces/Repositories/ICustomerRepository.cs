using ERP360.Domain.Entities;

namespace ERP360.Application.Interfaces.Repositories;


public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);

    Task<IEnumerable<Customer>> GetAllAsync();

    Task AddAsync(Customer customer);

    void Update(Customer customer);

    void Delete(Customer customer);

    Task<bool> ExistsAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    Task<Customer?> GetByEmailAsync(string email);

    Task<Customer?> GetByCustomerCodeAsync(
        string customerCode);
}
