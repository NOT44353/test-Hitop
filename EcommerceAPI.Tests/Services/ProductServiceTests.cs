using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Services;

namespace EcommerceAPI.Tests.Services
{
    /// <summary>
    /// Unit tests for ProductService
    /// Tests business logic, caching, and database operations
    /// </summary>
    public class ProductServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly Mock<ILogger<ProductService>> _mockLogger;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            // Setup in-memory database for testing
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _cache = new MemoryCache(new MemoryCacheOptions());
            _mockLogger = new Mock<ILogger<ProductService>>();
            _service = new ProductService(_context, _cache, _mockLogger.Object);

            // Seed test data
            SeedTestData();
        }

        [Fact]
        public async Task SearchProductsAsync_WithKeyword_ReturnsMatchingProducts()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Keyword = "Headphones",
                Page = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.SearchProductsAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Products.Should().HaveCount(1);
            result.Products.First().Name.Should().Contain("Headphones");
            result.TotalCount.Should().Be(1);
        }

        [Fact]
        public async Task SearchProductsAsync_WithCategory_ReturnsFilteredProducts()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Category = "Electronics",
                Page = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.SearchProductsAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Products.Should().HaveCount(2); // 2 electronics products in test data
            result.Products.Should().OnlyContain(p => p.Category == "Electronics");
        }

        [Fact]
        public async Task SearchProductsAsync_WithPriceRange_ReturnsFilteredProducts()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                MinPrice = 100,
                MaxPrice = 200,
                Page = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.SearchProductsAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Products.Should().OnlyContain(p => p.Price >= 100 && p.Price <= 200);
        }

        [Fact]
        public async Task SearchProductsAsync_WithPagination_ReturnsCorrectPage()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Page = 2,
                PageSize = 2
            };

            // Act
            var result = await _service.SearchProductsAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Page.Should().Be(2);
            result.PageSize.Should().Be(2);
            result.Products.Should().HaveCountLessOrEqualTo(2);
        }

        [Fact]
        public async Task SearchProductsAsync_WithSorting_ReturnsSortedProducts()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                SortBy = "price",
                SortDirection = "desc",
                Page = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.SearchProductsAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Products.Should().BeInDescendingOrder(p => p.Price);
        }

        [Fact]
        public async Task SearchProductsAsync_WithCaching_ReturnsCachedResult()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Keyword = "test",
                Page = 1,
                PageSize = 10
            };

            // Act - First call
            var result1 = await _service.SearchProductsAsync(request);
            
            // Act - Second call (should use cache)
            var result2 = await _service.SearchProductsAsync(request);

            // Assert
            result1.Should().NotBeNull();
            result2.Should().NotBeNull();
            result1.Products.Should().BeEquivalentTo(result2.Products);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
        {
            // Arrange
            var productId = 1;

            // Act
            var result = await _service.GetProductByIdAsync(productId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(productId);
        }

        [Fact]
        public async Task GetProductByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var productId = 999;

            // Act
            var result = await _service.GetProductByIdAsync(productId);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetProductByIdAsync_WithCaching_ReturnsCachedProduct()
        {
            // Arrange
            var productId = 1;

            // Act - First call
            var result1 = await _service.GetProductByIdAsync(productId);
            
            // Act - Second call (should use cache)
            var result2 = await _service.GetProductByIdAsync(productId);

            // Assert
            result1.Should().NotBeNull();
            result2.Should().NotBeNull();
            result1.Should().BeSameAs(result2); // Should be the same cached object
        }

        [Fact]
        public async Task GetCategoriesAsync_ReturnsAllCategories()
        {
            // Act
            var result = await _service.GetCategoriesAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(4); // 4 unique categories in test data
            result.Should().Contain("Electronics");
            result.Should().Contain("Accessories");
            result.Should().Contain("Office");
            result.Should().Contain("Gaming");
        }

        [Fact]
        public async Task GetCategoriesAsync_WithCaching_ReturnsCachedCategories()
        {
            // Act - First call
            var result1 = await _service.GetCategoriesAsync();
            
            // Act - Second call (should use cache)
            var result2 = await _service.GetCategoriesAsync();

            // Assert
            result1.Should().NotBeNull();
            result2.Should().NotBeNull();
            result1.Should().BeSameAs(result2); // Should be the same cached object
        }

        /// <summary>
        /// Seeds test data for unit tests
        /// </summary>
        private void SeedTestData()
        {
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Wireless Bluetooth Headphones",
                    Description = "High-quality wireless headphones with noise cancellation",
                    Price = 199.99m,
                    Category = "Electronics",
                    ImageUrl = "https://via.placeholder.com/300x300?text=Headphones",
                    StockQuantity = 50,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new Product
                {
                    Id = 2,
                    Name = "Smartphone Case",
                    Description = "Protective case for latest smartphone models",
                    Price = 29.99m,
                    Category = "Accessories",
                    ImageUrl = "https://via.placeholder.com/300x300?text=Phone+Case",
                    StockQuantity = 100,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Product
                {
                    Id = 3,
                    Name = "Laptop Stand",
                    Description = "Adjustable aluminum laptop stand for better ergonomics",
                    Price = 79.99m,
                    Category = "Office",
                    ImageUrl = "https://via.placeholder.com/300x300?text=Laptop+Stand",
                    StockQuantity = 25,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new Product
                {
                    Id = 4,
                    Name = "Mechanical Keyboard",
                    Description = "RGB mechanical keyboard with blue switches",
                    Price = 149.99m,
                    Category = "Electronics",
                    ImageUrl = "https://via.placeholder.com/300x300?text=Keyboard",
                    StockQuantity = 30,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 5,
                    Name = "Gaming Mouse",
                    Description = "High-precision gaming mouse with customizable buttons",
                    Price = 89.99m,
                    Category = "Gaming",
                    ImageUrl = "https://via.placeholder.com/300x300?text=Gaming+Mouse",
                    StockQuantity = 40,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow
                }
            };

            _context.Products.AddRange(products);
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
            _cache.Dispose();
        }
    }
}
