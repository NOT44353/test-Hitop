namespace EcommerceAPI.Models
{
    /// <summary>
    /// Request model for product search functionality
    /// Contains search parameters and pagination options
    /// </summary>
    public class ProductSearchRequest
    {
        /// <summary>
        /// Search keyword to filter products by name or description
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// Category filter for narrowing down search results
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Page number for pagination (starts from 1)
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Number of items per page
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Sort field (name, price, createdat)
        /// </summary>
        public string? SortBy { get; set; } = "name";

        /// <summary>
        /// Sort direction (asc, desc)
        /// </summary>
        public string? SortDirection { get; set; } = "asc";
    }
}
