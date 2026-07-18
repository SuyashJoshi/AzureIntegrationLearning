using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Repositories;
using ERP360.Application.Interfaces.Services;
using ERP360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Services
{

    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(
            IInventoryRepository inventoryRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _inventoryRepository = inventoryRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateAsync(
            CreateInventoryRequest request)
        {
            var product =
                await _productRepository.GetByIdAsync(
                    request.ProductId);

            if (product is null)
            {
                throw new KeyNotFoundException(
                    $"Product {request.ProductId} not found.");
            }

            var inventoryExists =
                await _inventoryRepository
                    .ExistsForProductAsync(request.ProductId);

            if (inventoryExists)
            {
                throw new InvalidOperationException(
                    $"Inventory already exists for Product {request.ProductId}");
            }

            var inventory = new Inventory
            {
                ProductId = request.ProductId,
                AvailableQuantity = request.AvailableQuantity
            };

            await _inventoryRepository.AddAsync(inventory);

            await _unitOfWork.SaveChangesAsync();

            return inventory.Id;
        }

        public async Task UpdateAsync(
            int id,
            UpdateInventoryRequest request)
        {
            var inventory =
                await _inventoryRepository.GetByIdAsync(id);

            if (inventory is null)
            {
                throw new KeyNotFoundException(
                    $"Inventory {id} not found.");
            }

            inventory.AvailableQuantity =
                request.AvailableQuantity;

            _inventoryRepository.Update(inventory);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<InventoryResponse?> GetByIdAsync(
            int id)
        {
            var inventory =
                await _inventoryRepository.GetByIdAsync(id);

            if (inventory is null)
            {
                return null;
            }

            return MapToResponse(inventory);
        }

        public async Task<InventoryResponse?> GetByProductIdAsync(
            int productId)
        {
            var inventory =
                await _inventoryRepository
                    .GetByProductIdAsync(productId);

            if (inventory is null)
            {
                return null;
            }

            return MapToResponse(inventory);
        }

        public async Task<IEnumerable<InventoryResponse>>
            GetAllAsync()
        {
            var inventories =
                await _inventoryRepository.GetAllAsync();

            return inventories.Select(MapToResponse);
        }

        public async Task IncreaseStockAsync(
            int productId,
            int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            var inventory =
                await _inventoryRepository
                    .GetByProductIdAsync(productId);

            if (inventory is null)
            {
                throw new KeyNotFoundException(
                    $"Inventory not found for Product {productId}");
            }

            inventory.AvailableQuantity += quantity;

            _inventoryRepository.Update(inventory);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DecreaseStockAsync(
            int productId,
            int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            var inventory =
                await _inventoryRepository
                    .GetByProductIdAsync(productId);

            if (inventory is null)
            {
                throw new KeyNotFoundException(
                    $"Inventory not found for Product {productId}");
            }

            if (inventory.AvailableQuantity < quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for Product {productId}");
            }

            inventory.AvailableQuantity -= quantity;

            _inventoryRepository.Update(inventory);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> IsStockAvailableAsync(
            int productId,
            int quantity)
        {
            var inventory =
                await _inventoryRepository
                    .GetByProductIdAsync(productId);

            if (inventory is null)
            {
                return false;
            }

            return inventory.AvailableQuantity >= quantity;
        }

        private static InventoryResponse MapToResponse(
            Inventory inventory)
        {
            return new InventoryResponse
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                ProductName = inventory.Product?.Name ?? string.Empty,
                AvailableQuantity = inventory.AvailableQuantity
            };
        }
    }

}
