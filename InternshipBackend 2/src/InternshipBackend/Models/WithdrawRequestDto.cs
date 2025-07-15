namespace InternshipBackend.Models
{
    public class WithdrawRequestDto
    {
        public decimal Amount { get; set; }
        public string UserId { get; set; } = string.Empty;
    }

    public class WithdrawResponseDto
    {
        public string TransactionId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}