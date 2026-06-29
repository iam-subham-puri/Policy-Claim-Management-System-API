using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyClaimsSystemAPI.Models
{
    public enum ClaimStatus
    {
        Pending,Close,Open
    }
    public class PolicyClaim
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Number { get; set; } = string.Empty;
        [Required]
        public string PolicyNumber { get; set; } = string.Empty;
        [Required]
        public string InsuredName { get; set; } = string.Empty;
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateTime DateOfLoss { get; set; }
        // One Claim -> Many Claimant
        public ICollection<Claimant> Claimants { get; set; } = new List<Claimant>();
    }
}
