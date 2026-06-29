using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.DTO.Request
{
    public class CreateClaimRequestDto
    {
        public string ClaimNumber { get; set; } = string.Empty;

        public string PolicyNumber { get; set; } = string.Empty;

        public string InsuredName { get; set; } = string.Empty;

        public ClaimStatus ClaimStatus { get; set; } = ClaimStatus.Pending;

        public decimal ClaimAmount { get; set; }

        public DateTime DateOfLoss { get; set; }
    }
}
