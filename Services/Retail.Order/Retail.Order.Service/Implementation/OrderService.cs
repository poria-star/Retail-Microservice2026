using Retail.Order.Repository.Entities;
using Retail.Order.Repository.Interfaces;
using Retail.Order.Service.DTOs;
using Retail.Order.Service.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Order.Service.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();

                return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto?> GetByIdAsync(int orderId)
        {
            var order = await _repository.GetByIdAsync(orderId);

            return order == null ? null : MapToDto(order);
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto request)
        {
            if (request.CustomerId <= 0)
                throw new ArgumentException("Invalid CustomerId.");

            if (request.Items == null || !request.Items.Any())
                throw new ArgumentException("Order must contain at least one item.");

            if (request.Items.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
                throw new ArgumentException("Invalid product or quantity.");

            // Temporary demo prices.
            // Later, retrieve real prices from Product Catalog API.
            var orderItems = request.Items.Select(item =>
            {
                decimal unitPrice = 100;

                return new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = $"Product {item.ProductId}",
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice * item.Quantity
                };
            }).ToList();

            var order = new Retail.Order.Repository.Entities.Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                OrderStatusId = 1,
                TotalAmount = orderItems.Sum(x => x.TotalPrice),
                OrderItems = orderItems
            };

            var createdOrder = await _repository.CreateAsync(order);

            var result = await _repository.GetByIdAsync(createdOrder.OrderId);

            return MapToDto(result!);
        }

        public async Task<bool> UpdateStatusAsync(int orderId, int statusId)
        {
            var order = await _repository.GetByIdAsync(orderId);

            if (order == null)
                return false;

            if (statusId <= 0)
                throw new ArgumentException("Invalid status.");

            order.OrderStatusId = statusId;

            return await _repository.UpdateAsync(order);
        }

        private static OrderDto MapToDto(Retail.Order.Repository.Entities.Order order)
        {
            return new OrderDto
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                Status = order.OrderStatus?.StatusName ?? string.Empty,
                TotalAmount = order.TotalAmount,

                Items = order.OrderItems.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };
        }
    }
}

