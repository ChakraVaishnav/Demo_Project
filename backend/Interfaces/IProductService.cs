using System.Collections.Generic;
using System.Threading.Tasks;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> SearchProductsAsync(ProductSearchDto searchDto);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateUpdateProductDto dto);
        Task<bool> UpdateProductAsync(int id, CreateUpdateProductDto dto);
        Task<bool> DeleteProductAsync(int id);
        
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<IEnumerable<Supplier>> GetSuppliersAsync();
    }
}
