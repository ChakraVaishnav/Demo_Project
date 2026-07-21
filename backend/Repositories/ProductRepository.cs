using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs;
using Backend.Interfaces;
using Backend.Models;

namespace Backend.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly NorthwindContext _context;

        public ProductRepository(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Product>> SearchProductsAsync(ProductSearchDto search)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .AsQueryable();

            if (search.ProductId.HasValue)
                query = query.Where(p => p.ProductId == search.ProductId.Value);
            
            if (!string.IsNullOrEmpty(search.ProductName))
                query = query.Where(p => p.ProductName.Contains(search.ProductName));

            if (search.SupplierId.HasValue)
                query = query.Where(p => p.SupplierId == search.SupplierId.Value);

            if (search.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == search.CategoryId.Value);

            if (!string.IsNullOrEmpty(search.QuantityPerUnit))
                query = query.Where(p => p.QuantityPerUnit.Contains(search.QuantityPerUnit));

            if (search.UnitPrice.HasValue)
                query = query.Where(p => p.UnitPrice == search.UnitPrice.Value);

            if (search.UnitsInStock.HasValue)
                query = query.Where(p => p.UnitsInStock == search.UnitsInStock.Value);

            if (search.UnitsOnOrder.HasValue)
                query = query.Where(p => p.UnitsOnOrder == search.UnitsOnOrder.Value);

            if (search.ReorderLevel.HasValue)
                query = query.Where(p => p.ReorderLevel == search.ReorderLevel.Value);

            if (search.Discontinued.HasValue)
                query = query.Where(p => p.Discontinued == search.Discontinued.Value);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)search.PageSize);

            var items = await query
                .OrderBy(p => p.ProductId)
                .Skip((search.Page - 1) * search.PageSize)
                .Take(search.PageSize)
                .ToListAsync();

            return new PagedResult<Product>
            {
                Items = items,
                TotalRecords = totalRecords,
                CurrentPage = search.Page,
                TotalPages = totalPages
            };
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<IEnumerable<Supplier>> GetSuppliersAsync()
        {
            return await _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();
        }
    }
}
