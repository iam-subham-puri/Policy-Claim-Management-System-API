using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.DTO.Request
{
    public class CreateTransactionRequestDto
    {
        public int ClaimantId { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal ReserveAmount { get; set; }

        public TransactionStatus Status { get; set; }
    }
}
