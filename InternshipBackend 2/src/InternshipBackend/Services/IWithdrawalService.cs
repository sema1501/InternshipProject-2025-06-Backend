using InternshipBackend.Models;

namespace InternshipBackend.Services
{
    public interface IWithdrawalService
    {
        Task<WithdrawResponseDto> ProcessWithdrawalAsync(WithdrawRequestDto request);
    }
}