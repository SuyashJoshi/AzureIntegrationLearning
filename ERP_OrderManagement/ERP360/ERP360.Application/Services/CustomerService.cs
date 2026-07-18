using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Repositories;
using ERP360.Application.Interfaces.Services;
using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(
            ICustomerRepository customerRepository,
            IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateAsync(
            CreateCustomerRequest request)
        {
            var customer = new Customer
            {
                CustomerCode = $"CUST-{Guid.NewGuid():N}",
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                CreatedDate = DateTime.UtcNow
            };

            await _customerRepository.AddAsync(customer);

            await _unitOfWork.SaveChangesAsync();

            return customer.Id;
        }

        public async Task UpdateAsync(
            int id,
            UpdateCustomerRequest request)
        {
            var customer =
                await _customerRepository.GetByIdAsync(id)
                ?? throw new Exception("Customer not found");

            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.Email = request.Email;
            customer.PhoneNumber = request.PhoneNumber;

            _customerRepository.Update(customer);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer =
                await _customerRepository.GetByIdAsync(id)
                ?? throw new Exception("Customer not found");

            _customerRepository.Delete(customer);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<CustomerResponse?> GetByIdAsync(int id)
        {
            var customer =
                await _customerRepository.GetByIdAsync(id);

            if (customer is null)
                return null;

            return new CustomerResponse
            {
                Id = customer.Id,
                CustomerCode = customer.CustomerCode,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber
            };
        }

        public async Task<IEnumerable<CustomerResponse>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            return customers.Select(x => new CustomerResponse
            {
                Id = x.Id,
                CustomerCode = x.CustomerCode,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber
            });
        }
    }

}
