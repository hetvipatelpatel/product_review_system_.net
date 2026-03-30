using Microsoft.AspNetCore.Mvc;
using ProductReviewAPI.DTOs;
using ProductReviewAPI.Services;

namespace ProductReviewAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // POST /api/reviews
        [HttpPost]
        public async Task<ActionResult<ReviewDTO>> AddReview([FromBody] ReviewDTO reviewDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var review = await _reviewService.AddReviewAsync(reviewDTO);
                return CreatedAtAction(nameof(GetReviewById), new { id = review.Id }, review);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error adding review", error = ex.Message });
            }
        }

        // GET /api/reviews/product/{productId}
        [HttpGet("product/{productId}")]
        public async Task<ActionResult<IEnumerable<ReviewDTO>>> GetReviewsByProductId(int productId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByProductIdAsync(productId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching reviews", error = ex.Message });
            }
        }

        // GET /api/reviews/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDTO>> GetReviewById(int id)
        {
            try
            {
                var review = await _reviewService.GetReviewByIdAsync(id);
                return Ok(review);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching review", error = ex.Message });
            }
        }

        // DELETE /api/reviews/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            try
            {
                var result = await _reviewService.DeleteReviewAsync(id);
                if (!result)
                    return NotFound(new { message = "Review not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting review", error = ex.Message });
            }
        }

        // GET /api/reviews/distribution/{productId}
        [HttpGet("distribution/{productId}")]
        public async Task<ActionResult<IEnumerable<int>>> GetRatingDistribution(int productId)
        {
            try
            {
                var distribution = await _reviewService.GetRatingDistributionAsync(productId);
                return Ok(distribution);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching rating distribution", error = ex.Message });
            }
        }
    }
}
