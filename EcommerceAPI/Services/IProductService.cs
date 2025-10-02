using EcommerceAPI.Models;

namespace EcommerceAPI.Services
{
    /// <summary>
    /// Interface for product service operations
    /// Defines contract for product-related business logic
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Searches for products based on the provided criteria
        /// </summary>
        /// <param name="request">Search parameters including keyword, filters, and pagination</param>
        /// <returns>Paginated search results with metadata</returns>
        Task<ProductSearchResponse> SearchProductsAsync(ProductSearchRequest request);

        /// <summary>
        /// Gets a product by its unique identifier
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Product details or null if not found</returns>
        Task<Product?> GetProductByIdAsync(int id);

        /// <summary>
        /// Gets all available product categories
        /// </summary>
        /// <returns>List of unique categories</returns>
        Task<List<string>> GetCategoriesAsync();
    }
}
