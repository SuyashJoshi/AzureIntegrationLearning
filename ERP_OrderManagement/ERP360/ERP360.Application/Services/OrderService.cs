using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Repositories;
using ERP360.Application.Interfaces.Services;
using ERP360.Domain.Entities;
using ERP360.Domain.Enums;

namespace ERP360.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IInventoryRepository inventoryRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _inventoryRepository = inventoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> CreateAsync(
    CreateOrderRequest request)
    {
        var customer =
            await _customerRepository.GetByIdAsync(
                request.CustomerId);

        if (customer is null)
        {
            throw new Exception(
                $"Customer {request.CustomerId} not found.");
        }

        var order = new Order
        {
            CustomerId = request.CustomerId,
            Status = OrderStatus.Created,
            OrderDate = DateTime.UtcNow
        };

        decimal totalAmount = 0;

        foreach (var item in request.Items)
        {
            var product =
                await _productRepository.GetByIdAsync(
                    item.ProductId);

            if (product is null)
            {
                throw new Exception(
                    $"Product {item.ProductId} not found.");
            }

            var inventory =
                await _inventoryRepository
                    .GetByProductIdAsync(
                        item.ProductId);

            if (inventory is null)
            {
                throw new Exception(
                    $"Inventory not found for Product {item.ProductId}");
            }

            if (inventory.AvailableQuantity < item.Quantity)
            {
                throw new Exception(
                    $"Insufficient inventory for Product {item.ProductId}");
            }

            inventory.AvailableQuantity -= item.Quantity;

            _inventoryRepository.Update(inventory);

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };

            order.OrderItems.Add(orderItem);

            totalAmount +=
                product.Price * item.Quantity;
        }

        order.TotalAmount = totalAmount;

        await _orderRepository.AddAsync(order);

        await _unitOfWork.SaveChangesAsync();

        return order.Id;
    }

    public async Task ConfirmAsync(int id)
    {
        var order =
            await _orderRepository.GetByIdAsync(id)
            ?? throw new Exception("Order not found");

        order.Status = OrderStatus.Confirmed;

        _orderRepository.Update(order);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAsync(int id)
    {
        var order =
            await _orderRepository.GetByIdAsync(id)
            ?? throw new Exception("Order not found");

        if (order.Status == OrderStatus.Cancelled)
        {
            return;
        }

        foreach (var item in order.OrderItems)
        {
            var inventory =
                await _inventoryRepository
                    .GetByProductIdAsync(
                        item.ProductId);

            if (inventory != null)
            {
                inventory.AvailableQuantity += item.Quantity;

                _inventoryRepository.Update(
                    inventory);
            }
        }

        order.Status = OrderStatus.Cancelled;

        _orderRepository.Update(order);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<OrderResponse?> GetByIdAsync(
    int id)
    {
        var order =
            await _orderRepository.GetByIdAsync(id);

        if (order == null)
            return null;

        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString(),
            OrderDate = order.OrderDate,
            Items = order.OrderItems
                .Select(x => new OrderItemResponse
                {
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice
                })
                .ToList()
        };
    }

    public async Task<IEnumerable<OrderResponse>>
    GetAllAsync()
    {
        var orders =
            await _orderRepository.GetAllAsync();

        return orders.Select(order =>
            new OrderResponse
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                OrderDate = order.OrderDate,
                Items = order.OrderItems
                    .Select(item =>
                        new OrderItemResponse
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice
                        })
                    .ToList()
            });
    }
}