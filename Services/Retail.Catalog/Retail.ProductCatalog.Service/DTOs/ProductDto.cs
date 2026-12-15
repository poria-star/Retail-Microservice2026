using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ProductCatalog.Service.DTOs
{
    public class ProductDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public int? BrandId { get; set; }

        public string? BrandName { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }
    }
}
