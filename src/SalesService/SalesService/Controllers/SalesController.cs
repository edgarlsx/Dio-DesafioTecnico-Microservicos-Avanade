using Microsoft.AspNetCore.Mvc;
using SalesService.Services;
using Shared.DTOs;

namespace SalesService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;
        private readonly ILogger<SalesController> _logger;

        public SalesController(ISalesService salesService, ILogger<SalesController> logger)
        {
            _salesService = salesService;
            _logger = logger;
        }

        /// <summary>
        /// Obtém todas as vendas
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetSales()
        {
            try
            {
                var sales = await _salesService.GetAllSalesAsync();
                return Ok(sales);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar vendas");
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Obtém uma venda específica por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SaleDto>> GetSale(int id)
        {
            try
            {
                var sale = await _salesService.GetSaleByIdAsync(id);
                if (sale == null)
                    return NotFound($"Venda com ID {id} não encontrada");

                return Ok(sale);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar venda {SaleId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Cria uma nova venda
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<SaleDto>> CreateSale(CreateSaleDto createSaleDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var sale = await _salesService.CreateSaleAsync(createSaleDto);
                return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, sale);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para criação de venda");
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Operação inválida ao criar venda");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar venda");
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Atualiza o status de uma venda
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<SaleDto>> UpdateSaleStatus(int id, UpdateSaleStatusDto updateStatusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var sale = await _salesService.UpdateSaleStatusAsync(id, updateStatusDto);
                if (sale == null)
                    return NotFound($"Venda com ID {id} não encontrada");

                return Ok(sale);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Operação inválida ao atualizar status da venda {SaleId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status da venda {SaleId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Cancela uma venda
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> CancelSale(int id)
        {
            try
            {
                var success = await _salesService.CancelSaleAsync(id);
                if (!success)
                    return NotFound($"Venda com ID {id} não encontrada");

                return Ok(new { message = "Venda cancelada com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cancelar venda {SaleId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Busca vendas por email do cliente
        /// </summary>
        [HttpGet("customer/{email}")]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByCustomer(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return BadRequest("Email do cliente é obrigatório");

                var sales = await _salesService.GetSalesByCustomerEmailAsync(email);
                return Ok(sales);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar vendas do cliente {CustomerEmail}", email);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Busca vendas por período
        /// </summary>
        [HttpGet("period")]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByPeriod(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate > endDate)
                    return BadRequest("Data inicial deve ser menor que a data final");

                var sales = await _salesService.GetSalesByDateRangeAsync(startDate, endDate);
                return Ok(sales);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar vendas no período {StartDate} - {EndDate}", startDate, endDate);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Obtém o total de vendas em um período
        /// </summary>
        [HttpGet("total")]
        public async Task<ActionResult<decimal>> GetTotalSales(
            [FromQuery] DateTime? startDate = null, 
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                if (startDate.HasValue && endDate.HasValue && startDate > endDate)
                    return BadRequest("Data inicial deve ser menor que a data final");

                var total = await _salesService.GetTotalSalesAmountAsync(startDate, endDate);
                return Ok(new { totalAmount = total, startDate, endDate });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao calcular total de vendas");
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        /// <summary>
        /// Endpoint de health check
        /// </summary>
        [HttpGet("health")]
        public ActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", service = "SalesService", timestamp = DateTime.UtcNow });
        }
    }
}