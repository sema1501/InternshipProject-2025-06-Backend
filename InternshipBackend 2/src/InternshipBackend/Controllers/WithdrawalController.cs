using InternshipBackend.Models;
using InternshipBackend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WithdrawalController : ControllerBase
    {
        private readonly IWithdrawalService _withdrawalService;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WithdrawalController(IWithdrawalService withdrawalService, HttpClient httpClient, IConfiguration configuration)
        {
            _withdrawalService = withdrawalService;
            _httpClient = httpClient;
            _configuration = configuration;
        }

        [HttpPost("withdraw")]
        public async Task<ActionResult<WithdrawResponseDto>> Withdraw([FromBody] WithdrawRequestDto request)
        {
            var response = await _withdrawalService.ProcessWithdrawalAsync(request);
            await SendToSiteAsync(response);
            return Ok(response);
        }

        private async Task SendToSiteAsync(WithdrawResponseDto response)
        {
            var siteUrl = _configuration["Site:Url"] ?? "http://localhost:3000/api/transactions"; 
            var content = new StringContent(
                JsonSerializer.Serialize(response),
                Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"));
            await _httpClient.PostAsync(siteUrl, content);
        }
    }
}