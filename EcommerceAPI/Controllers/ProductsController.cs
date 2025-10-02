using Microsoft.AspNetCore.Mvc;
using EcommerceAPI.Models;
using EcommerceAPI.Services;

namespace EcommerceAPI.Controllers
{
    /// <summary>
    /// RESTful API controller for product operations
    /// Provides endpoints for product search, retrieval, and category management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        /// <summary>
        /// Searches for products based on various criteria
        /// </summary>
        /// <param name="request">Search parameters including keyword, filters, and pagination</param>
        /// <returns>Paginated list of products matching the search criteria</returns>
        /// <response code="200">Returns the search results</response>
        /// <response code="400">If the request parameters are invalid</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpPost("search")]
        [ProducesResponseType(typeof(ProductSearchResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProductSearchResponse>> SearchProducts([FromBody] ProductSearchRequest request)
        {
            try
            {
                // Validate request parameters
                if (request.Page < 1)
                {
                    return BadRequest("Page number must be greater than 0");
                }

                if (request.PageSize < 1 || request.PageSize > 100)
                {
                    return BadRequest("Page size must be between 1 and 100");
                }

                _logger.LogInformation("Searching products with keyword: {Keyword}, page: {Page}", 
                    request.Keyword, request.Page);

                var result = await _productService.SearchProductsAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching products");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Gets a specific product by its ID
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Product details</returns>
        /// <response code="200">Returns the product details</response>
        /// <response code="404">If the product is not found</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            try
            {
                _logger.LogInformation("Getting product with ID: {ProductId}", id);

                var product = await _productService.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting product with ID: {ProductId}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Gets all available product categories
        /// </summary>
        /// <returns>List of unique categories</returns>
        /// <response code="200">Returns the list of categories</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpGet("categories")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<string>>> GetCategories()
        {
            try
            {
                _logger.LogInformation("Getting all product categories");

                var categories = await _productService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting categories");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Simple search endpoint for quick product searches by keyword
        /// </summary>
        /// <param name="keyword">Search keyword</param>
        /// <param name="page">Page number (optional, defaults to 1)</param>
        /// <param name="pageSize">Items per page (optional, defaults to 10)</param>
        /// <returns>Paginated search results</returns>
        /// <response code="200">Returns the search results</response>
        /// <response code="400">If the request parameters are invalid</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ProductSearchResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProductSearchResponse>> QuickSearch(
            [FromQuery] string? keyword = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var request = new ProductSearchRequest
                {
                    Keyword = keyword,
                    Page = page,
                    PageSize = pageSize
                };

                _logger.LogInformation("Quick search with keyword: {Keyword}, page: {Page}", 
                    keyword, page);

                var result = await _productService.SearchProductsAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during quick search");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }
    }
}
