using Shared.DTOs;
using System.Text.Json;

namespace SalesService.Services
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public ProductService(HttpClient httpClient, ILogger<ProductService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/products/{productId}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Produto {ProductId} não encontrado. Status: {StatusCode}", 
                        productId, response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var product = JsonSerializer.Deserialize<ProductDto>(content, _jsonOptions);
                
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar produto {ProductId}", productId);
                throw;
            }
        }

        public async Task<bool> CheckStockAvailabilityAsync(int productId, int quantity)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/products/{productId}/stock/check?quantity={quantity}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Erro ao verificar estoque do produto {ProductId}. Status: {StatusCode}", 
                        productId, response.StatusCode);
                    return false;
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<StockCheckResult>(content, _jsonOptions);
                
                return result?.Available ?? false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar disponibilidade do produto {ProductId}", productId);
                return false;
            }
        }

        public async Task<bool> UpdateStockAsync(int productId, int quantity)
        {
            try
            {
                var json = JsonSerializer.Serialize(quantity);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PatchAsync($"api/products/{productId}/stock", content);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Erro ao atualizar estoque do produto {ProductId}. Status: {StatusCode}", 
                        productId, response.StatusCode);
                    return false;
                }

                _logger.LogInformation("Estoque do produto {ProductId} atualizado com quantidade {Quantity}", 
                    productId, quantity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar estoque do produto {ProductId}", productId);
                return false;
            }
        }

        private class StockCheckResult
        {
            public bool Available { get; set; }
            public int ProductId { get; set; }
            public int RequestedQuantity { get; set; }
        }
    }
}