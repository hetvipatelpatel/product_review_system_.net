using System.ComponentModel.DataAnnotations;

namespace ProductReviewAPI.DTOs
{
    public class ReviewDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        public string? PhotoUrl { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
