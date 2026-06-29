namespace PolicyClaimsSystemAPI.DTO.Response
{
    public class ClaimMiniResponseDto
    {
        public int ClaimId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string PolicyNumber { get; set; } = string.Empty;
    }
}
