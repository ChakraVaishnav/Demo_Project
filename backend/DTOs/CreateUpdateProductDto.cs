using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class CreateUpdateProductDto
    {
        [Required]
        [StringLength(40)]
        public string ProductName { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public int? CategoryId { get; set; }
        [StringLength(20)]
        public string? QuantityPerUnit { get; set; }
        public decimal? UnitPrice { get; set; }
        public short? UnitsInStock { get; set; }
        public short? UnitsOnOrder { get; set; }
        public short? ReorderLevel { get; set; }
        public bool Discontinued { get; set; }
    }
}
