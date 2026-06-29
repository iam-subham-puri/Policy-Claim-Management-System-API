using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyClaimsSystemAPI.Models
{
    public class Claimant
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key
        public int ClaimId { get; set; }

        [ForeignKey("ClaimId")]
        public PolicyClaim? Claim { get; set; } 

        [Required]
        public string Name { get; set; } = string.Empty;

        public string ReserveType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ReserveAmount { get; set; }

        // One Claimant -> Many Transactions
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    }
}
