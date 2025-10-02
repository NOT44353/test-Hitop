using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Models;

namespace EcommerceAPI.Data
{
    /// <summary>
    /// Entity Framework DbContext for the ecommerce application
    /// Manages database operations and entity configurations
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Products table for storing product information
        /// </summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>
        /// Configures entity relationships and constraints
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                
                // Create indexes for better search performance
                entity.HasIndex(e => e.Name).HasDatabaseName("IX_Products_Name");
                entity.HasIndex(e => e.Category).HasDatabaseName("IX_Products_Category");
                entity.HasIndex(e => e.Price).HasDatabaseName("IX_Products_Price");
                entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_Products_CreatedAt");
            });

            // Seed initial data for testing
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seeds the database with initial product data for testing
        /// </summary>
        private static void SeedData(ModelBuilder modelBuilder)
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

            modelBuilder.Entity<Product>().HasData(products);
        }
    }
}
