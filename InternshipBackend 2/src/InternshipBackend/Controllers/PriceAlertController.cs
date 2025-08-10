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
      [HttpPost]
public async Task<IActionResult> CreatePriceAlert([FromBody] CreatePriceAlertDto createAlertDto)
{
    // Check for automatic validation errors
    if (!ModelState.IsValid)
    {
        // Return all validation errors as JSON
        return BadRequest(ModelState);
    }

    try
    {
        Console.WriteLine("User authenticated: " + User.Identity?.IsAuthenticated);
        Console.WriteLine("NameIdentifier: " + User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        Console.WriteLine($"Received CreatePriceAlert request: CoinId={createAlertDto.CoinId}, TargetPrice={createAlertDto.TargetPrice}, AlertType={createAlertDto.AlertType}");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            Console.WriteLine("User not found in claims");
            return Unauthorized("User not found");
        }

        Console.WriteLine($"User ID found: {userId}");

        // Custom business logic validations
        if (createAlertDto.TargetPrice <= 0)
        {
            Console.WriteLine($"Invalid target price: {createAlertDto.TargetPrice}");
            return BadRequest("Target price must be greater than 0");
        }

        if (createAlertDto.AlertType != "ABOVE" && createAlertDto.AlertType != "BELOW")
        {
            Console.WriteLine($"Invalid alert type: {createAlertDto.AlertType}");
            return BadRequest("Alert type must be 'ABOVE' or 'BELOW'");
        }

        Console.WriteLine("Calling PriceAlertService.CreatePriceAlertAsync");
        var alert = await _priceAlertService.CreatePriceAlertAsync(userId, createAlertDto);
        Console.WriteLine("PriceAlert created successfully");

        return Ok(alert);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"ArgumentException: {ex.Message}");
        return BadRequest(ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Exception: {ex.Message}");
        Console.WriteLine($"StackTrace: {ex.StackTrace}");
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
