namespace PolicyClaimsSystemAPI.DTO.Response
{
    public class ClaimantResponseDto
    {
        public int ClaimantId { get; set; }

        public int ClaimId { get; set; }

        public string ClaimantName { get; set; } = string.Empty;

        public string ReserveType { get; set; } = string.Empty;

        public decimal PaidAmount { get; set; }

        public decimal ReserveAmount { get; set; }

        public ClaimMiniResponseDto? Claim { get; set; }
    }
}
