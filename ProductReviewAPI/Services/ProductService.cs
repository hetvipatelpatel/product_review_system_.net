using Microsoft.EntityFrameworkCore;
using ProductReviewAPI.Data;
using ProductReviewAPI.DTOs;
using ProductReviewAPI.Models;

namespace ProductReviewAPI.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDTO>> GetAllProductsAsync();
        Task<ProductDTO> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductDTO>> SearchProductsAsync(string query);
        Task<IEnumerable<ProductDTO>> GetProductsSortedAsync(string sortBy);
        Task<ProductDTO> AddProductAsync(Product product);
    }

    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDTO>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Reviews)
                .ToListAsync();

            return products.Select(p => MapToDTO(p));
        }

        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found.");

            return MapToDTO(product);
        }

        public async Task<IEnumerable<ProductDTO>> SearchProductsAsync(string query)
        {
            var products = await _context.Products
                .Include(p => p.Reviews)
                .Where(p => p.Name.ToLower().Contains(query.ToLower()))
                .ToListAsync();

            return products.Select(p => MapToDTO(p));
        }

        public async Task<IEnumerable<ProductDTO>> GetProductsSortedAsync(string sortBy)
        {
            var products = await _context.Products
                .Include(p => p.Reviews)
                .ToListAsync();

            return sortBy.ToLower() switch
            {
                "name" => products.OrderBy(p => p.Name).Select(p => MapToDTO(p)),
                "rating" => products.OrderByDescending(p => p.AverageRating).Select(p => MapToDTO(p)),
                "price" => products.OrderBy(p => p.Price).Select(p => MapToDTO(p)),
                _ => products.Select(p => MapToDTO(p))
            };
        }

        public async Task<ProductDTO> AddProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return MapToDTO(product);
        }

        private static ProductDTO MapToDTO(Product product)
        {
            return new ProductDTO
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                AverageRating = product.AverageRating,
                ReviewCount = product.ReviewCount
            };
        }
    }
}
