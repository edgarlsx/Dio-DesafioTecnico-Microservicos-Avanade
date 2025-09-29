using Microsoft.EntityFrameworkCore;
using Moq;
using SalesService.Data;
using Shared.DTOs;
using SalesService.Services;
using Shared.Models;
using Microsoft.Extensions.Logging;
using Xunit;
using MockQueryable.Moq;

namespace SalesService.Tests
{
    public class SalesServiceTests
    {
        [Fact]
        public async Task GetAllSalesAsync_ShouldReturnAllSales()
        {
            // Arrange
            var mockProductService = new Mock<IProductService>();
            var mockLogger = new Mock<ILogger<Services.SalesService>>();
            var mockContext = new Mock<SalesContext>(new DbContextOptions<SalesContext>());

            var sales = new List<Sale>
            {
                new Sale
                {
                    Id = 1,
                    CustomerName = "John Doe",
                    CustomerEmail = "john@example.com",
                    TotalAmount = 100.00m,
                    SaleDate = DateTime.UtcNow,
                    Status = SaleStatus.Completed,
                    Items = new List<SaleItem>()
                },
                new Sale
                {
                    Id = 2,
                    CustomerName = "Jane Smith",
                    CustomerEmail = "jane@example.com",
                    TotalAmount = 200.00m,
                    SaleDate = DateTime.UtcNow,
                    Status = SaleStatus.Pending,
                    Items = new List<SaleItem>()
                }
            };

            var mockDbSet = sales.AsQueryable().BuildMockDbSet();
            mockContext.Setup(c => c.Sales).Returns(mockDbSet.Object);

            var salesService = new Services.SalesService(mockContext.Object, mockProductService.Object, mockLogger.Object);

            // Act
            var result = await salesService.GetAllSalesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Contains(result, s => s.CustomerName == "John Doe");
            Assert.Contains(result, s => s.CustomerName == "Jane Smith");
        }

        [Fact]
        public async Task GetSaleByIdAsync_ShouldReturnSale_WhenSaleExists()
        {
            // Arrange
            var mockProductService = new Mock<IProductService>();
            var mockLogger = new Mock<ILogger<Services.SalesService>>();
            var mockContext = new Mock<SalesContext>(new DbContextOptions<SalesContext>());

            var sale = new Sale
            {
                Id = 1,
                CustomerName = "Test Customer",
                CustomerEmail = "test@example.com",
                TotalAmount = 150.00m,
                SaleDate = DateTime.UtcNow,
                Status = SaleStatus.Completed,
                Items = new List<SaleItem>()
            };

            var sales = new List<Sale> { sale };
            var mockDbSet = sales.AsQueryable().BuildMockDbSet();
            mockContext.Setup(c => c.Sales).Returns(mockDbSet.Object);

            var salesService = new Services.SalesService(mockContext.Object, mockProductService.Object, mockLogger.Object);

            // Act
            var result = await salesService.GetSaleByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Customer", result.CustomerName);
            Assert.Equal(150.00m, result.TotalAmount);
        }

        [Fact]
        public async Task GetSaleByIdAsync_ShouldReturnNull_WhenSaleDoesNotExist()
        {
            // Arrange
            var mockProductService = new Mock<IProductService>();
            var mockLogger = new Mock<ILogger<Services.SalesService>>();
            var mockContext = new Mock<SalesContext>(new DbContextOptions<SalesContext>());

            var sales = new List<Sale>();
            var mockDbSet = sales.AsQueryable().BuildMockDbSet();
            mockContext.Setup(c => c.Sales).Returns(mockDbSet.Object);

            var salesService = new Services.SalesService(mockContext.Object, mockProductService.Object, mockLogger.Object);

            // Act
            var result = await salesService.GetSaleByIdAsync(999);

            // Assert
            Assert.Null(result);
        }
    }
}
