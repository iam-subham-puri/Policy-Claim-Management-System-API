using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.DTO.Response
{
    public class TransactionResponseDto
    {
        public int TransactionId { get; set; }

        public int ClaimantId { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal ReserveAmount { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        public ClaimantMiniResponseDto? Claimant { get; set; }
    }
}
