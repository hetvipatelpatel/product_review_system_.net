using Microsoft.EntityFrameworkCore;
using ProductReviewAPI.Models;

namespace ProductReviewAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product-Review relationship
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop Pro",
                    Description = "High-performance laptop suitable for professionals and developers",
                    Price = 1299.99m,
                    ImageUrl = "/assets/laptop.jpg"
                },
                new Product
                {
                    Id = 2,
                    Name = "Smartphone X",
                    Description = "Latest smartphone with advanced features and excellent camera",
                    Price = 899.99m,
                    ImageUrl = "/assets/phone.jpg"
                },
                new Product
                {
                    Id = 3,
                    Name = "Wireless Headphones",
                    Description = "Premium wireless headphones with noise cancellation",
                    Price = 199.99m,
                    ImageUrl = "/assets/headphone.jpg"
                },
                new Product
                {
                    Id = 4,
                    Name = "Digital Camera",
                    Description = "Professional digital camera with 4K video recording",
                    Price = 799.99m,
                    ImageUrl = "/assets/camera.jpg"
                },
                new Product
                {
                    Id = 5,
                    Name = "Smartwatch",
                    Description = "Feature-rich smartwatch with fitness tracking and notifications",
                    Price = 299.99m,
                    ImageUrl = "/assets/smartwatch.jpg"
                },
                new Product
                {
                    Id = 6,
                    Name = "Tablet Plus",
                    Description = "Large display tablet perfect for entertainment and productivity",
                    Price = 499.99m,
                    ImageUrl = "/assets/tablet.jpg"
                },
                new Product
                {
                    Id = 7,
                    Name = "Gaming Mouse",
                    Description = "High-precision gaming mouse with customizable buttons",
                    Price = 59.99m,
                    ImageUrl = "/assets/mouse.jpg"
                },
                new Product
                {
                    Id = 8,
                    Name = "Mechanical Keyboard",
                    Description = "Premium mechanical keyboard with RGB lighting",
                    Price = 149.99m,
                    ImageUrl = "/assets/keyboard.jpg"
                },
                new Product
                {
                    Id = 9,
                    Name = "4K Monitor",
                    Description = "Ultra HD monitor perfect for designers and gamers",
                    Price = 399.99m,
                    ImageUrl = "/assets/moniter.jpg"
                },
                new Product
                {
                    Id = 10,
                    Name = "Wireless Printer",
                    Description = "All-in-one wireless printer with scanning and copying",
                    Price = 249.99m,
                    ImageUrl = "/assets/printer.jpg"
                },
                new Product
                {
                    Id = 11,
                    Name = "Bluetooth Speaker",
                    Description = "Portable Bluetooth speaker with excellent sound quality",
                    Price = 79.99m,
                    ImageUrl = "/assets/speaker.jpg"
                },
                new Product
                {
                    Id = 12,
                    Name = "Power Bank",
                    Description = "High-capacity power bank for charging multiple devices",
                    Price = 49.99m,
                    ImageUrl = "/assets/powerbank.jpg"
                }
            );

            // Seed Sample Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, ProductId = 1, CustomerName = "John Doe", Rating = 5, Comment = "Excellent laptop! Very fast and reliable.", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 8, 0, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 2, ProductId = 1, CustomerName = "Jane Smith", Rating = 4, Comment = "Good performance but a bit heavy.", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 3, ProductId = 2, CustomerName = "Mike Johnson", Rating = 5, Comment = "Best smartphone I've ever used!", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 6, 0, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 4, ProductId = 2, CustomerName = "Sarah Williams", Rating = 4, Comment = "Great phone, battery could be better.", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 5, ProductId = 3, CustomerName = "Tom Brown", Rating = 5, Comment = "Noise cancellation is amazing!", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 6, ProductId = 4, CustomerName = "Emily Davis", Rating = 5, Comment = "Perfect for professional photography.", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 7, 0, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 7, ProductId = 5, CustomerName = "Chris Wilson", Rating = 4, Comment = "Good smartwatch overall.", PhotoUrl = null, CreatedAt = new DateTime(2026, 3, 12, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }
}
