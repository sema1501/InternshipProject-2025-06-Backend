using InternshipBackend.Models;

namespace InternshipBackend.Repositories
{
    public interface IWithdrawalRepository
    {
        Task<WithdrawResponseDto> ProcessWithdrawalAsync(WithdrawRequestDto request);
    }
}