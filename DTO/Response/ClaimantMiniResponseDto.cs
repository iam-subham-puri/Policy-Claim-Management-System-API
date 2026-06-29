namespace PolicyClaimsSystemAPI.DTO.Response
{
    public class ClaimantMiniResponseDto
    {
        public int ClaimantId { get; set; }

        public string ClaimantName { get; set; } = string.Empty;

        public string ReserveType { get; set; } = string.Empty;
    }
}
