using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Services;
using Moq;
using Microsoft.Extensions.Logging;
using Shared.Models;
using Shared.DTOs;

namespace ProductService.Tests;

public class ProductServiceTests
{
    private ProductContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ProductContext(options);
    }

    [Fact]
    public async Task GetAllProductsAsync_ShouldReturnAllProducts()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);
        
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Product 1", Price = 10.0m, Stock = 5, IsActive = true },
            new Product { Id = 2, Name = "Product 2", Price = 20.0m, Stock = 10, IsActive = true }
        };
        
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllProductsAsync();

        // Assert
        Assert.Equal(2, result.Count());
        Assert.Contains(result, p => p.Name == "Product 1");
        Assert.Contains(result, p => p.Name == "Product 2");
    }

    [Fact]
    public async Task GetProductByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);
        
        var product = new Product { Id = 1, Name = "Test Product", Price = 15.0m, Stock = 3, IsActive = true };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetProductByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Product", result.Name);
        Assert.Equal(15.0m, result.Price);
    }

    [Fact]
    public async Task GetProductByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);

        // Act
        var result = await service.GetProductByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldAddProduct()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);
        
        var createDto = new CreateProductDto
        {
            Name = "New Product",
            Description = "Test Description",
            Price = 25.0m,
            Stock = 8,
            Category = "Test Category"
        };

        // Act
        var result = await service.CreateProductAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Product", result.Name);
        Assert.Equal(25.0m, result.Price);
        Assert.Equal(8, result.Stock);
        Assert.True(result.IsActive);
        
        var productInDb = await context.Products.FindAsync(result.Id);
        Assert.NotNull(productInDb);
    }

    [Fact]
    public async Task UpdateProductAsync_ShouldUpdateProduct_WhenProductExists()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);
        
        var product = new Product { Id = 1, Name = "Original", Price = 10.0m, Stock = 5, IsActive = true };
        context.Products.Add(product);
        await context.SaveChangesAsync();
        
        var updateDto = new UpdateProductDto
        {
            Name = "Updated Product",
            Price = 30.0m,
            Stock = 15
        };

        // Act
        var result = await service.UpdateProductAsync(1, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Product", result.Name);
        Assert.Equal(30.0m, result.Price);
        Assert.Equal(15, result.Stock);
    }

    [Fact]
    public async Task UpdateProductAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);
        
        var updateDto = new UpdateProductDto
        {
            Name = "Updated Product",
            Price = 30.0m,
            Stock = 15
        };

        // Act
        var result = await service.UpdateProductAsync(999, updateDto);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteProductAsync_ShouldReturnTrue_WhenProductExists()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);
        
        var product = new Product { Id = 1, Name = "To Delete", Price = 10.0m, Stock = 5, IsActive = true };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        // Act
        var result = await service.DeleteProductAsync(1);

        // Assert
        Assert.True(result);
        var deletedProduct = await context.Products.FindAsync(1);
        Assert.False(deletedProduct.IsActive);
    }

    [Fact]
    public async Task DeleteProductAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<Services.ProductService>>();
        var service = new Services.ProductService(context, mockLogger.Object);

        // Act
        var result = await service.DeleteProductAsync(999);

        // Assert
        Assert.False(result);
    }
}
