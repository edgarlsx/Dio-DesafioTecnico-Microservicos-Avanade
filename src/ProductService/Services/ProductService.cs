using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using Shared.DTOs;
using Shared.Models;

namespace ProductService.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ProductContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os produtos");
                throw;
            }
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

                return product != null ? MapToDto(product) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar produto com ID {ProductId}", id);
                throw;
            }
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            try
            {
                var product = new Product
                {
                    Name = createProductDto.Name,
                    Description = createProductDto.Description,
                    Price = createProductDto.Price,
                    Stock = createProductDto.Stock,
                    Category = createProductDto.Category,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Produto criado com sucesso: {ProductName}", product.Name);
                return MapToDto(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar produto");
                throw;
            }
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null || !product.IsActive)
                    return null;

                // Atualizar apenas os campos fornecidos
                if (!string.IsNullOrEmpty(updateProductDto.Name))
                    product.Name = updateProductDto.Name;
                
                if (!string.IsNullOrEmpty(updateProductDto.Description))
                    product.Description = updateProductDto.Description;
                
                if (updateProductDto.Price.HasValue)
                    product.Price = updateProductDto.Price.Value;
                
                if (updateProductDto.Stock.HasValue)
                    product.Stock = updateProductDto.Stock.Value;
                
                if (!string.IsNullOrEmpty(updateProductDto.Category))
                    product.Category = updateProductDto.Category;
                
                if (updateProductDto.IsActive.HasValue)
                    product.IsActive = updateProductDto.IsActive.Value;

                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Produto atualizado com sucesso: {ProductId}", id);
                return MapToDto(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar produto com ID {ProductId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return false;

                // Soft delete
                product.IsActive = false;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Produto removido com sucesso: {ProductId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover produto com ID {ProductId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.IsActive && p.Category.ToLower().Contains(category.ToLower()))
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar produtos da categoria {Category}", category);
                throw;
            }
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.IsActive && 
                               (p.Name.ToLower().Contains(searchTerm.ToLower()) ||
                                p.Description.ToLower().Contains(searchTerm.ToLower())))
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao pesquisar produtos com termo {SearchTerm}", searchTerm);
                throw;
            }
        }

        public async Task<bool> UpdateStockAsync(int productId, int quantity)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null || !product.IsActive)
                    return false;

                if (product.Stock + quantity < 0)
                    return false; // Estoque insuficiente

                product.Stock += quantity;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Estoque atualizado para produto {ProductId}: {NewStock}", productId, product.Stock);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar estoque do produto {ProductId}", productId);
                throw;
            }
        }

        public async Task<bool> CheckStockAvailabilityAsync(int productId, int requiredQuantity)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                return product != null && product.IsActive && product.Stock >= requiredQuantity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar disponibilidade do produto {ProductId}", productId);
                throw;
            }
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                Category = product.Category,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsActive = product.IsActive
            };
        }
    }
}