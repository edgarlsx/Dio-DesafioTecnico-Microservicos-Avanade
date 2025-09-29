using Shared.DTOs;
using Shared.Models;

namespace SalesService.Services
{
    public interface ISalesService
    {
        Task<IEnumerable<SaleDto>> GetAllSalesAsync();
        Task<SaleDto?> GetSaleByIdAsync(int id);
        Task<SaleDto> CreateSaleAsync(CreateSaleDto createSaleDto);
        Task<SaleDto?> UpdateSaleStatusAsync(int id, UpdateSaleStatusDto updateStatusDto);
        Task<bool> CancelSaleAsync(int id);
        Task<IEnumerable<SaleDto>> GetSalesByCustomerEmailAsync(string customerEmail);
        Task<IEnumerable<SaleDto>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalSalesAmountAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}