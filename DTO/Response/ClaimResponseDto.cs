using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.DTO.Response
{
    public class ClaimResponseDto
    {
        public int ClaimId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string PolicyNumber { get; set; } = string.Empty;

        public string InsuredName { get; set; } = string.Empty;

        public ClaimStatus ClaimStatus { get; set; }

        public decimal ClaimAmount { get; set; }

        public DateTime DateOfLoss { get; set; }
    }
}
