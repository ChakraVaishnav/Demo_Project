using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.DTOs;
using Backend.Interfaces;
using Backend.Models;

namespace Backend.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<ProductDto>> SearchProductsAsync(ProductSearchDto searchDto)
        {
            var pagedProducts = await _repository.SearchProductsAsync(searchDto);
            
            var dtos = pagedProducts.Items.Select(MapToDto).ToList();

            return new PagedResult<ProductDto>
            {
                Items = dtos,
                TotalRecords = pagedProducts.TotalRecords,
                CurrentPage = pagedProducts.CurrentPage,
                TotalPages = pagedProducts.TotalPages
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(CreateUpdateProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                SupplierId = dto.SupplierId,
                CategoryId = dto.CategoryId,
                QuantityPerUnit = dto.QuantityPerUnit,
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                UnitsOnOrder = dto.UnitsOnOrder,
                ReorderLevel = dto.ReorderLevel,
                Discontinued = dto.Discontinued
            };

            var createdProduct = await _repository.CreateProductAsync(product);
            
            // Re-fetch to get included Category and Supplier names if needed,
            // or just return minimal DTO
            return MapToDto(createdProduct);
        }

        public async Task<bool> UpdateProductAsync(int id, CreateUpdateProductDto dto)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null)
            {
                return false;
            }

            product.ProductName = dto.ProductName;
            product.SupplierId = dto.SupplierId;
            product.CategoryId = dto.CategoryId;
            product.QuantityPerUnit = dto.QuantityPerUnit;
            product.UnitPrice = dto.UnitPrice;
            product.UnitsInStock = dto.UnitsInStock;
            product.UnitsOnOrder = dto.UnitsOnOrder;
            product.ReorderLevel = dto.ReorderLevel;
            product.Discontinued = dto.Discontinued;

            await _repository.UpdateProductAsync(product);
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null)
            {
                return false;
            }

            await _repository.DeleteProductAsync(id);
            return true;
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _repository.GetCategoriesAsync();
        }

        public async Task<IEnumerable<Supplier>> GetSuppliersAsync()
        {
            return await _repository.GetSuppliersAsync();
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier?.CompanyName,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.CategoryName,
                QuantityPerUnit = product.QuantityPerUnit,
                UnitPrice = product.UnitPrice,
                UnitsInStock = product.UnitsInStock,
                UnitsOnOrder = product.UnitsOnOrder,
                ReorderLevel = product.ReorderLevel,
                Discontinued = product.Discontinued
            };
        }
    }
}
