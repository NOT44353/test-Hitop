using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using EcommerceAPI.Data;
using EcommerceAPI.Models;

namespace EcommerceAPI.Services
{
    /// <summary>
    /// Service class for product-related operations
    /// Implements business logic for product search and retrieval with caching
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ProductService> _logger;
        private const int CacheExpirationMinutes = 15; // Cache for 15 minutes

        public ProductService(
            ApplicationDbContext context, 
            IMemoryCache cache, 
            ILogger<ProductService> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        /// <summary>
        /// Searches for products with caching support
        /// Implements caching strategy to improve performance for repeated searches
        /// </summary>
        public async Task<ProductSearchResponse> SearchProductsAsync(ProductSearchRequest request)
        {
            try
            {
                // Create cache key based on search parameters
                var cacheKey = CreateCacheKey(request);
                
                // Try to get from cache first
                if (_cache.TryGetValue(cacheKey, out ProductSearchResponse? cachedResult))
                {
                    _logger.LogInformation("Cache hit for search key: {CacheKey}", cacheKey);
                    return cachedResult!;
                }

                _logger.LogInformation("Cache miss for search key: {CacheKey}", cacheKey);

                // Build query with filters
                var query = _context.Products.AsQueryable();

                // Apply keyword search (searches in name and description)
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    var keyword = request.Keyword.Trim().ToLower();
                    query = query.Where(p => 
                        p.Name.ToLower().Contains(keyword) || 
                        p.Description.ToLower().Contains(keyword));
                }

                // Apply category filter
                if (!string.IsNullOrWhiteSpace(request.Category))
                {
                    query = query.Where(p => p.Category.ToLower() == request.Category.ToLower());
                }

                // Apply price range filters
                if (request.MinPrice.HasValue)
                {
                    query = query.Where(p => p.Price >= request.MinPrice.Value);
                }

                if (request.MaxPrice.HasValue)
                {
                    query = query.Where(p => p.Price <= request.MaxPrice.Value);
                }

                // Get total count for pagination
                var totalCount = await query.CountAsync();

                // Apply sorting
                query = ApplySorting(query, request.SortBy, request.SortDirection);

                // Apply pagination
                var skip = (request.Page - 1) * request.PageSize;
                var products = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync();

                // Create response
                var response = new ProductSearchResponse
                {
                    Products = products,
                    TotalCount = totalCount,
                    Page = request.Page,
                    PageSize = request.PageSize
                };

                // Cache the result
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheExpirationMinutes),
                    Priority = CacheItemPriority.Normal
                };
                _cache.Set(cacheKey, response, cacheOptions);

                _logger.LogInformation("Search completed. Found {Count} products for page {Page}", 
                    products.Count, request.Page);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching products");
                throw;
            }
        }

        /// <summary>
        /// Gets a product by ID with caching
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                var cacheKey = $"product_{id}";
                
                if (_cache.TryGetValue(cacheKey, out Product? cachedProduct))
                {
                    return cachedProduct;
                }

                var product = await _context.Products.FindAsync(id);
                
                if (product != null)
                {
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheExpirationMinutes)
                    };
                    _cache.Set(cacheKey, product, cacheOptions);
                }

                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting product by ID: {ProductId}", id);
                throw;
            }
        }

        /// <summary>
        /// Gets all available categories with caching
        /// </summary>
        public async Task<List<string>> GetCategoriesAsync()
        {
            try
            {
                const string cacheKey = "categories";
                
                if (_cache.TryGetValue(cacheKey, out List<string>? cachedCategories))
                {
                    return cachedCategories!;
                }

                var categories = await _context.Products
                    .Select(p => p.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) // Categories change less frequently
                };
                _cache.Set(cacheKey, categories, cacheOptions);

                return categories;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting categories");
                throw;
            }
        }

        /// <summary>
        /// Creates a unique cache key based on search parameters
        /// </summary>
        private static string CreateCacheKey(ProductSearchRequest request)
        {
            return $"search_{request.Keyword}_{request.Category}_{request.MinPrice}_{request.MaxPrice}_{request.Page}_{request.PageSize}_{request.SortBy}_{request.SortDirection}";
        }

        /// <summary>
        /// Applies sorting to the query based on sort parameters
        /// </summary>
        private static IQueryable<Product> ApplySorting(IQueryable<Product> query, string? sortBy, string? sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "price" => isDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "createdat" => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                _ => isDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
            };
        }
    }
}
