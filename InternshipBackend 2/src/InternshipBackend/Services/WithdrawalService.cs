using InternshipBackend.Models;
using InternshipBackend.Repositories;

namespace InternshipBackend.Services
{
    public class WithdrawalService : IWithdrawalService
    {
        private readonly IWithdrawalRepository _withdrawalRepository;

        public WithdrawalService(IWithdrawalRepository withdrawalRepository)
        {
            _withdrawalRepository = withdrawalRepository;
        }

        public async Task<WithdrawResponseDto> ProcessWithdrawalAsync(WithdrawRequestDto request)
        {
            // İş mantığını burada uygulayın
            return await _withdrawalRepository.ProcessWithdrawalAsync(request);
        }
    }
}