using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Models
{
    /// <summary>
    /// Represents a product in the ecommerce system
    /// Contains all necessary product information for display and search
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Unique identifier for the product
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Product name - used for search functionality
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Product description - provides additional details
        /// </summary>
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Product price in decimal format for precise calculations
        /// </summary>
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        /// <summary>
        /// Product category for filtering and organization
        /// </summary>
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Product image URL for display purposes
        /// </summary>
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Stock quantity available for purchase
        /// </summary>
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        /// <summary>
        /// Date when the product was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date when the product was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
