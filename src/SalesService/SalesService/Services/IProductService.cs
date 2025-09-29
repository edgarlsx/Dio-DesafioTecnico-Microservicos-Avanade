using Shared.DTOs;

namespace SalesService.Services
{
    public interface IProductService
    {
        Task<ProductDto?> GetProductByIdAsync(int productId);
        Task<bool> CheckStockAvailabilityAsync(int productId, int quantity);
        Task<bool> UpdateStockAsync(int productId, int quantity);
    }
}