using System.ComponentModel.DataAnnotations;

namespace Shared.Models
{
    public class Sale
    {
        public int Id { get; set; }
        
        [Required]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;
        
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor total deve ser maior que zero")]
        public decimal TotalAmount { get; set; }
        
        public SaleStatus Status { get; set; } = SaleStatus.Pending;
        
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();
    }
    
    public class SaleItem
    {
        public int Id { get; set; }
        
        public int SaleId { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public string ProductName { get; set; } = string.Empty;
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero")]
        public int Quantity { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço unitário deve ser maior que zero")]
        public decimal UnitPrice { get; set; }
        
        public decimal TotalPrice { get; set; }
        
        public Sale Sale { get; set; } = null!;
    }
    
    public enum SaleStatus
    {
        Pending = 0,
        Confirmed = 1,
        Processing = 2,
        Shipped = 3,
        Delivered = 4,
        Cancelled = 5,
        Completed = 6
    }
}