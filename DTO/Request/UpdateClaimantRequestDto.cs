namespace PolicyClaimsSystemAPI.DTO.Request
{
    public class UpdateClaimantRequestDto
    {
        public int ClaimId { get; set; }

        public string ClaimantName { get; set; } = string.Empty;

        public string ReserveType { get; set; } = string.Empty;

        public decimal PaidAmount { get; set; }

        public decimal ReserveAmount { get; set; }
    }
}
