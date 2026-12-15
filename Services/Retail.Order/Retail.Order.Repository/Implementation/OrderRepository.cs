using Retail.Order.Repository.Data;
using Retail.Order.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.Order.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace Retail.Order.Repository.Implementation
{
    public class OrderRepository : IOrderRepository
    {
        private readonly RetailOrderDbContext _context;

        public OrderRepository(RetailOrderDbContext context)
        {
            _context = context;
        }

        public async Task<List<Retail.Order.Repository.Entities.Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(x => x.OrderItems)
                .Include(x => x.OrderStatus)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Retail.Order.Repository.Entities.Order?> GetByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(x => x.OrderItems)
                .Include(x => x.OrderStatus)
                .FirstOrDefaultAsync(x => x.OrderId == orderId);
        }

        public async Task<Retail.Order.Repository.Entities.Order> CreateAsync(Retail.Order.Repository.Entities.Order order)
        {
            await _context.Orders.AddAsync(order);

            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<bool> UpdateAsync(Retail.Order.Repository.Entities.Order order)
        {
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
