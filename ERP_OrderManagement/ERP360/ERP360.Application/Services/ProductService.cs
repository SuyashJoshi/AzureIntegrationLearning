using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Repositories;
using ERP360.Application.Interfaces.Services;
using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateAsync(
            CreateProductRequest request)
        {
            var product = new Product
            {
                ProductCode = request.ProductCode,
                Name = request.Name,
                Price = request.Price,
                IsActive = true
            };

            await _productRepository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();

            return product.Id;
        }

        public async Task UpdateAsync(
            int id,
            UpdateProductRequest request)
        {
            var product =
                await _productRepository.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            product.ProductCode = request.ProductCode;
            product.Name = request.Name;
            product.Price = request.Price;
            product.IsActive = request.IsActive;

            _productRepository.Update(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product =
                await _productRepository.GetByIdAsync(id)
                ?? throw new Exception("Product not found");

            _productRepository.Delete(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
                return null;

            return new ProductResponse
            {
                Id = product.Id,
                ProductCode = product.ProductCode,
                Name = product.Name,
                Price = product.Price,
                IsActive = product.IsActive
            };
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products.Select(x => new ProductResponse
            {
                Id = x.Id,
                ProductCode = x.ProductCode,
                Name = x.Name,
                Price = x.Price,
                IsActive = x.IsActive
            });
        }
    }
}
