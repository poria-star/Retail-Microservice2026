using Retail.ProductCatalog.Repository.Entities;
using Retail.ProductCatalog.Repository.Interfaces;
using Retail.ProductCatalog.Service.DTOs;
using Retail.ProductCatalog.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ProductCatalog.Service.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ProductName))
                throw new ArgumentException("Product name is required.");

            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative.");

            var product = new Product
            {
                ProductName = dto.ProductName,
                Sku = dto.SKU,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                Price = dto.Price,
                CostPrice = dto.CostPrice,
                Barcode = dto.Barcode,
                IsActive = true
            };

            var result = await _repository.AddAsync(product);

            return MapToDto(result);
        }

        public async Task<bool> UpdateAsync(int id, CreateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return false;

            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative.");

            product.ProductName = dto.ProductName;
            product.Sku = dto.SKU;
            product.Description = dto.Description;
            product.CategoryId = dto.CategoryId;
            product.BrandId = dto.BrandId;
            product.Price = dto.Price;
            product.CostPrice = dto.CostPrice;
            product.Barcode = dto.Barcode;

            return await _repository.UpdateAsync(product);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

        private static ProductDto MapToDto(Product p)
        {
            return new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                SKU = p.Sku,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.CategoryName,
                BrandId = p.BrandId,
                BrandName = p.Brand?.BrandName,
                Price = p.Price,
                IsActive = p.IsActive
            };
        }
    }
}
