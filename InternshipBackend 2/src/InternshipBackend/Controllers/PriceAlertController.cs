using InternshipBackend.Models;
using InternshipBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PriceAlertController : ControllerBase
    {
        private readonly IPriceAlertService _priceAlertService;

        public PriceAlertController(IPriceAlertService priceAlertService)
        {
            _priceAlertService = priceAlertService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePriceAlert([FromBody] CreatePriceAlertDto createAlertDto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("User not found");
                }

                if (createAlertDto.TargetPrice <= 0)
                {
                    return BadRequest("Target price must be greater than 0");
                }

                if (createAlertDto.AlertType != "ABOVE" && createAlertDto.AlertType != "BELOW")
                {
                    return BadRequest("Alert type must be 'ABOVE' or 'BELOW'");
                }

                var alert = await _priceAlertService.CreatePriceAlertAsync(userId, createAlertDto);
                return Ok(alert);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMyPriceAlerts()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("User not found");
                }

                var alerts = await _priceAlertService.GetUserPriceAlertsAsync(userId);
                return Ok(alerts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpDelete("{alertId}")]
        public async Task<IActionResult> DeletePriceAlert(int alertId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("User not found");
                }

                var success = await _priceAlertService.DeletePriceAlertAsync(userId, alertId);
                if (!success)
                {
                    return NotFound("Price alert not found");
                }

                return Ok(new { Message = "Price alert deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpPut("{alertId}/status")]
        public async Task<IActionResult> UpdateAlertStatus(int alertId, [FromBody] bool isActive)
        {
            try
            {
                var success = await _priceAlertService.UpdatePriceAlertStatusAsync(alertId, isActive);
                if (!success)
                {
                    return NotFound("Price alert not found");
                }

                return Ok(new { Message = "Alert status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpGet("coins-with-alerts")]
        public async Task<IActionResult> GetCoinsWithAlerts()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("User not found");
                }

                var coins = await _priceAlertService.GetCoinsWithUserAlertsAsync(userId);
                return Ok(coins);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpDelete("all")]
        public async Task<IActionResult> DeleteAllPriceAlerts()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("User not found");
                }

                var deletedCount = await _priceAlertService.DeleteAllUserPriceAlertsAsync(userId);
                return Ok(new { Message = $"{deletedCount} price alerts deleted successfully", DeletedCount = deletedCount });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error", Error = ex.Message });
            }
        }
    }
}
