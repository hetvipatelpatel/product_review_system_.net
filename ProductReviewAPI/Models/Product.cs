using System.ComponentModel.DataAnnotations;

namespace ProductReviewAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Url]
        public string? ImageUrl { get; set; }

        // Navigation property
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Computed property
        public double AverageRating
        {
            get
            {
                if (Reviews == null || Reviews.Count == 0)
                    return 0;
                return Math.Round(Reviews.Average(r => r.Rating), 2);
            }
        }

        public int ReviewCount
        {
            get { return Reviews?.Count ?? 0; }
        }
    }
}
