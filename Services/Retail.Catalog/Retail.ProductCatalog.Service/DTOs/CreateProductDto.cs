using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ProductCatalog.Service.DTOs
{
    public class CreateProductDto
    {
        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int CategoryId { get; set; }

        public int? BrandId { get; set; }

        public decimal Price { get; set; }

        public decimal? CostPrice { get; set; }

        public string? Barcode { get; set; }
    }
}
