using System.ComponentModel.DataAnnotations;
using Shared.Models;

namespace Shared.DTOs
{
    public class SaleDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public SaleStatus Status { get; set; }
        public List<SaleItemDto> Items { get; set; } = new List<SaleItemDto>();
    }
    
    public class SaleItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
    
    public class CreateSaleDto
    {
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Required]
        [MinLength(1, ErrorMessage = "A venda deve conter pelo menos um item")]
        public List<CreateSaleItemDto> Items { get; set; } = new List<CreateSaleItemDto>();
    }
    
    public class CreateSaleItemDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ID do produto deve ser válido")]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero")]
        public int Quantity { get; set; }
    }
    
    public class UpdateSaleStatusDto
    {
        [Required]
        public SaleStatus Status { get; set; }
    }
}