using Microsoft.EntityFrameworkCore;
using SalesService.Data;
using Shared.DTOs;
using Shared.Models;

namespace SalesService.Services
{
    public class SalesService : ISalesService
    {
        private readonly SalesContext _context;
        private readonly IProductService _productService;
        private readonly ILogger<SalesService> _logger;

        public SalesService(SalesContext context, IProductService productService, ILogger<SalesService> logger)
        {
            _context = context;
            _productService = productService;
            _logger = logger;
        }

        public async Task<IEnumerable<SaleDto>> GetAllSalesAsync()
        {
            try
            {
                var sales = await _context.Sales
                    .Include(s => s.Items)
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync();

                return sales.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todas as vendas");
                throw;
            }
        }

        public async Task<SaleDto?> GetSaleByIdAsync(int id)
        {
            try
            {
                var sale = await _context.Sales
                    .Include(s => s.Items)
                    .FirstOrDefaultAsync(s => s.Id == id);

                return sale != null ? MapToDto(sale) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar venda com ID {SaleId}", id);
                throw;
            }
        }

        public async Task<SaleDto> CreateSaleAsync(CreateSaleDto createSaleDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // Validar e processar itens da venda
                var saleItems = new List<SaleItem>();
                decimal totalAmount = 0;

                foreach (var itemDto in createSaleDto.Items)
                {
                    // Buscar informações do produto
                    var product = await _productService.GetProductByIdAsync(itemDto.ProductId);
                    if (product == null)
                    {
                        throw new ArgumentException($"Produto com ID {itemDto.ProductId} não encontrado");
                    }

                    // Verificar disponibilidade de estoque
                    var stockAvailable = await _productService.CheckStockAvailabilityAsync(itemDto.ProductId, itemDto.Quantity);
                    if (!stockAvailable)
                    {
                        throw new InvalidOperationException($"Estoque insuficiente para o produto {product.Name}");
                    }

                    // Criar item da venda
                    var saleItem = new SaleItem
                    {
                        ProductId = itemDto.ProductId,
                        ProductName = product.Name,
                        Quantity = itemDto.Quantity,
                        UnitPrice = product.Price,
                        TotalPrice = product.Price * itemDto.Quantity
                    };

                    saleItems.Add(saleItem);
                    totalAmount += saleItem.TotalPrice;
                }

                // Criar a venda
                var sale = new Sale
                {
                    CustomerName = createSaleDto.CustomerName,
                    CustomerEmail = createSaleDto.CustomerEmail,
                    SaleDate = DateTime.UtcNow,
                    TotalAmount = totalAmount,
                    Status = SaleStatus.Processing,
                    Items = saleItems
                };

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();

                // Atualizar estoque dos produtos
                foreach (var item in saleItems)
                {
                    var stockUpdated = await _productService.UpdateStockAsync(item.ProductId, -item.Quantity);
                    if (!stockUpdated)
                    {
                        throw new InvalidOperationException($"Erro ao atualizar estoque do produto {item.ProductName}");
                    }
                }

                // Atualizar status da venda para concluída
                sale.Status = SaleStatus.Completed;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation("Venda criada com sucesso: {SaleId} para cliente {CustomerName}", 
                    sale.Id, sale.CustomerName);

                return MapToDto(sale);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Erro ao criar venda para cliente {CustomerName}", createSaleDto.CustomerName);
                throw;
            }
        }

        public async Task<SaleDto?> UpdateSaleStatusAsync(int id, UpdateSaleStatusDto updateStatusDto)
        {
            try
            {
                var sale = await _context.Sales
                    .Include(s => s.Items)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (sale == null)
                    return null;

                // Validar transição de status
                if (!IsValidStatusTransition(sale.Status, updateStatusDto.Status))
                {
                    throw new InvalidOperationException($"Transição de status inválida: {sale.Status} -> {updateStatusDto.Status}");
                }

                sale.Status = updateStatusDto.Status;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Status da venda {SaleId} atualizado para {Status}", id, updateStatusDto.Status);
                return MapToDto(sale);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status da venda {SaleId}", id);
                throw;
            }
        }

        public async Task<bool> CancelSaleAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var sale = await _context.Sales
                    .Include(s => s.Items)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (sale == null)
                    return false;

                if (sale.Status == SaleStatus.Cancelled)
                    return true; // Já cancelada

                if (sale.Status == SaleStatus.Completed)
                {
                    // Reverter estoque se a venda estava concluída
                    foreach (var item in sale.Items)
                    {
                        await _productService.UpdateStockAsync(item.ProductId, item.Quantity);
                    }
                }

                sale.Status = SaleStatus.Cancelled;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Venda {SaleId} cancelada com sucesso", id);
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Erro ao cancelar venda {SaleId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<SaleDto>> GetSalesByCustomerEmailAsync(string customerEmail)
        {
            try
            {
                var sales = await _context.Sales
                    .Include(s => s.Items)
                    .Where(s => s.CustomerEmail.ToLower() == customerEmail.ToLower())
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync();

                return sales.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar vendas do cliente {CustomerEmail}", customerEmail);
                throw;
            }
        }

        public async Task<IEnumerable<SaleDto>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var sales = await _context.Sales
                    .Include(s => s.Items)
                    .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync();

                return sales.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar vendas no período {StartDate} - {EndDate}", startDate, endDate);
                throw;
            }
        }

        public async Task<decimal> GetTotalSalesAmountAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var query = _context.Sales.Where(s => s.Status == SaleStatus.Completed);

                if (startDate.HasValue)
                    query = query.Where(s => s.SaleDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(s => s.SaleDate <= endDate.Value);

                return await query.SumAsync(s => s.TotalAmount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao calcular total de vendas");
                throw;
            }
        }

        private static bool IsValidStatusTransition(SaleStatus currentStatus, SaleStatus newStatus)
        {
            return currentStatus switch
            {
                SaleStatus.Processing => newStatus == SaleStatus.Completed || newStatus == SaleStatus.Cancelled,
                SaleStatus.Completed => newStatus == SaleStatus.Cancelled,
                SaleStatus.Cancelled => false, // Não pode sair do status cancelado
                _ => false
            };
        }

        private static SaleDto MapToDto(Sale sale)
        {
            return new SaleDto
            {
                Id = sale.Id,
                CustomerName = sale.CustomerName,
                CustomerEmail = sale.CustomerEmail,
                SaleDate = sale.SaleDate,
                TotalAmount = sale.TotalAmount,
                Status = sale.Status,
                Items = sale.Items.Select(item => new SaleItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };
        }
    }
}