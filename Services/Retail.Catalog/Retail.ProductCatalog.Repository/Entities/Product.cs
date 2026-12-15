using System;
using System.Collections.Generic;

namespace Retail.ProductCatalog.Repository.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public int? BrandId { get; set; }

    public decimal Price { get; set; }

    public decimal? CostPrice { get; set; }

    public string? Barcode { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual Category Category { get; set; } = null!;
}
