using Retail.Order.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Order.Service.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetAllAsync();

        Task<OrderDto?> GetByIdAsync(int orderId);

        Task<OrderDto> CreateAsync(CreateOrderDto request);

        Task<bool> UpdateStatusAsync(int orderId, int statusId);
    }
}
