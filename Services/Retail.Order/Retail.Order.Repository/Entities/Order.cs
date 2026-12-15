using System;
using System.Collections.Generic;

namespace Retail.Order.Repository.Entities;

public partial class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public int OrderStatusId { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus OrderStatus { get; set; } = null!;
}
