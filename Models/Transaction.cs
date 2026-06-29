using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyClaimsSystemAPI.Models
{
    public enum TransactionStatus
    {
        Pending, Approved
    }
    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        public int ClaimantId { get; set; }
        [ForeignKey("ClaimantId")]
        public Claimant? Claimant { get; set; } 
        public DateTime TransactionDate { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal ReserveAmount { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    }
}
