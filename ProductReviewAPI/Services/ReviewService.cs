using Microsoft.EntityFrameworkCore;
using ProductReviewAPI.Data;
using ProductReviewAPI.DTOs;
using ProductReviewAPI.Models;

namespace ProductReviewAPI.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDTO>> GetReviewsByProductIdAsync(int productId);
        Task<ReviewDTO> AddReviewAsync(ReviewDTO reviewDTO);
        Task<ReviewDTO> GetReviewByIdAsync(int id);
        Task<bool> DeleteReviewAsync(int id);
        Task<IEnumerable<int>> GetRatingDistributionAsync(int productId);
    }

    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _context;

        public ReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReviewDTO>> GetReviewsByProductIdAsync(int productId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return reviews.Select(r => MapToDTO(r));
        }

        public async Task<ReviewDTO> AddReviewAsync(ReviewDTO reviewDTO)
        {
            // Check for duplicate review by same customer
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == reviewDTO.ProductId && 
                    r.CustomerName.ToLower() == reviewDTO.CustomerName.ToLower());

            if (existingReview != null)
                throw new InvalidOperationException("This customer has already reviewed this product.");

            var review = new Review
            {
                ProductId = reviewDTO.ProductId,
                CustomerName = reviewDTO.CustomerName,
                Rating = reviewDTO.Rating,
                Comment = reviewDTO.Comment,
                PhotoUrl = reviewDTO.PhotoUrl,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return MapToDTO(review);
        }

        public async Task<ReviewDTO> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                throw new KeyNotFoundException($"Review with ID {id} not found.");

            return MapToDTO(review);
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<int>> GetRatingDistributionAsync(int productId)
        {
            var distribution = new int[5]; // Index 0-4 for ratings 1-5

            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId)
                .ToListAsync();

            foreach (var review in reviews)
            {
                distribution[review.Rating - 1]++;
            }

            return distribution;
        }

        private static ReviewDTO MapToDTO(Review review)
        {
            return new ReviewDTO
            {
                Id = review.Id,
                ProductId = review.ProductId,
                CustomerName = review.CustomerName,
                Rating = review.Rating,
                Comment = review.Comment,
                PhotoUrl = review.PhotoUrl,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
