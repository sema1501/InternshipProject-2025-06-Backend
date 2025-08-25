using Microsoft.AspNetCore.Mvc;
using InternshipBackend.Models;
using InternshipBackend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserService _userService;

        public FeedbackController(IFeedbackService feedbackService, IUserService userService)
        {
            _feedbackService = feedbackService;
            _userService = userService;
        }

    [HttpPost]
    [AllowAnonymous] // Hem login hem anonim kullanıcılar feedback gönderebilir
    public async Task<IActionResult> SubmitFeedback([FromBody] Feedback feedback)
        {
            if (string.IsNullOrWhiteSpace(feedback.Message))
                return BadRequest(new { message = "Feedback message is required." });

            // If user is authenticated, attach user info
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    feedback.UserId = userId;
                    var user = await _userService.GetUserByIdAsync(userId);
                    feedback.Username = user?.Username;
                }
            }

            var created = await _feedbackService.AddFeedbackAsync(feedback);
            await _feedbackService.SendFeedbackToTelegramAsync(created);
            return Ok(new { message = "Feedback submitted successfully.", feedback = created });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllFeedbacks()
        {
            var feedbacks = await _feedbackService.GetAllFeedbacksAsync();
            return Ok(feedbacks);
        }

            // GET /api/users/{userId}/feedback
            [HttpGet("/api/users/{userId}/feedback")]
            [Authorize] // Auth required
            public async Task<IActionResult> GetUserFeedbacks(int userId)
            {
                // Get logged-in user's id
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedInUserId))
                    return Unauthorized();

                // Only allow user to see their own feedbacks
                if (loggedInUserId != userId)
                    return Forbid();

                var feedbacks = await _feedbackService.GetFeedbacksByUserIdAsync(userId);
                return Ok(feedbacks);
            }
    }
}