using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Order.Repository.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Retail.Order.Repository.Entities.Order>> GetAllAsync();

        Task<Retail.Order.Repository.Entities.Order?> GetByIdAsync(int orderId);

        Task<Retail.Order.Repository.Entities.Order> CreateAsync(Retail.Order.Repository.Entities.Order order);

        Task<bool> UpdateAsync(Retail.Order.Repository.Entities.Order order);
    }
}
