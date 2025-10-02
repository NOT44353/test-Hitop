namespace EcommerceAPI.Models
{
    /// <summary>
    /// Response model for product search results
    /// Contains paginated results and metadata
    /// </summary>
    public class ProductSearchResponse
    {
        /// <summary>
        /// List of products matching the search criteria
        /// </summary>
        public List<Product> Products { get; set; } = new List<Product>();

        /// <summary>
        /// Total number of products matching the search criteria
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Current page number
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Number of items per page
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Total number of pages available
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        /// <summary>
        /// Indicates if there are more pages available
        /// </summary>
        public bool HasNextPage => Page < TotalPages;

        /// <summary>
        /// Indicates if there are previous pages available
        /// </summary>
        public bool HasPreviousPage => Page > 1;
    }
}
