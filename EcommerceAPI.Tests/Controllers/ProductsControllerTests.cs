using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;
using EcommerceAPI.Controllers;
using EcommerceAPI.Models;
using EcommerceAPI.Services;

namespace EcommerceAPI.Tests.Controllers
{
    /// <summary>
    /// Unit tests for ProductsController
    /// Tests all controller endpoints and error scenarios
    /// </summary>
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _mockProductService;
        private readonly Mock<ILogger<ProductsController>> _mockLogger;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockProductService = new Mock<IProductService>();
            _mockLogger = new Mock<ILogger<ProductsController>>();
            _controller = new ProductsController(_mockProductService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task SearchProducts_WithValidRequest_ReturnsOkResult()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Keyword = "test",
                Page = 1,
                PageSize = 10
            };

            var expectedResponse = new ProductSearchResponse
            {
                Products = new List<Product>
                {
                    new Product { Id = 1, Name = "Test Product", Price = 99.99m }
                },
                TotalCount = 1,
                Page = 1,
                PageSize = 10
            };

            _mockProductService.Setup(x => x.SearchProductsAsync(request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SearchProducts(request);

            // Assert
            result.Should().BeOfType<ActionResult<ProductSearchResponse>>();
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task SearchProducts_WithInvalidPage_ReturnsBadRequest()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Keyword = "test",
                Page = 0, // Invalid page
                PageSize = 10
            };

            // Act
            var result = await _controller.SearchProducts(request);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task SearchProducts_WithInvalidPageSize_ReturnsBadRequest()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Keyword = "test",
                Page = 1,
                PageSize = 101 // Invalid page size
            };

            // Act
            var result = await _controller.SearchProducts(request);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task GetProduct_WithValidId_ReturnsProduct()
        {
            // Arrange
            var productId = 1;
            var expectedProduct = new Product
            {
                Id = productId,
                Name = "Test Product",
                Price = 99.99m,
                Description = "Test Description"
            };

            _mockProductService.Setup(x => x.GetProductByIdAsync(productId))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            result.Should().BeOfType<ActionResult<Product>>();
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.Value.Should().BeEquivalentTo(expectedProduct);
        }

        [Fact]
        public async Task GetProduct_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var productId = 999;
            _mockProductService.Setup(x => x.GetProductByIdAsync(productId))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task GetCategories_ReturnsCategoriesList()
        {
            // Arrange
            var expectedCategories = new List<string> { "Electronics", "Gaming", "Office" };
            _mockProductService.Setup(x => x.GetCategoriesAsync())
                .ReturnsAsync(expectedCategories);

            // Act
            var result = await _controller.GetCategories();

            // Assert
            result.Should().BeOfType<ActionResult<List<string>>>();
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.Value.Should().BeEquivalentTo(expectedCategories);
        }

        [Fact]
        public async Task QuickSearch_WithKeyword_ReturnsSearchResults()
        {
            // Arrange
            var keyword = "test";
            var page = 1;
            var pageSize = 10;

            var expectedResponse = new ProductSearchResponse
            {
                Products = new List<Product>
                {
                    new Product { Id = 1, Name = "Test Product", Price = 99.99m }
                },
                TotalCount = 1,
                Page = 1,
                PageSize = 10
            };

            _mockProductService.Setup(x => x.SearchProductsAsync(It.IsAny<ProductSearchRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.QuickSearch(keyword, page, pageSize);

            // Assert
            result.Should().BeOfType<ActionResult<ProductSearchResponse>>();
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task SearchProducts_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var request = new ProductSearchRequest
            {
                Keyword = "test",
                Page = 1,
                PageSize = 10
            };

            _mockProductService.Setup(x => x.SearchProductsAsync(request))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.SearchProducts(request);

            // Assert
            result.Result.Should().BeOfType<ObjectResult>();
            var objectResult = result.Result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
        }
    }
}
