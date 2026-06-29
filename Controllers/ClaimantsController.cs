using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PolicyClaimsSystemAPI.DTO.Request;
using PolicyClaimsSystemAPI.DTO.Response;
using PolicyClaimsSystemAPI.Models;
using PolicyClaimsSystemAPI.Services;

namespace PolicyClaimsSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimantsController : ControllerBase
    {
        private readonly IClaimantsService _claimantsService;
        public ClaimantsController(IClaimantsService claimantsService)
        {
            _claimantsService = claimantsService;
        }
        [HttpGet("claim/{id}")]
        public async Task<IActionResult> Get( int id )
        {
            var result = await _claimantsService.GetByClaimId( id );
            if (result == null)
                return NotFound();
            var response = result.Select(x => new ClaimantResponseDto
            {
                ClaimantId = x.Id,
                ClaimId = x.ClaimId,
                ClaimantName = x.Name,
                ReserveType = x.ReserveType,
                PaidAmount = x.PaidAmount,
                ReserveAmount = x.ReserveAmount,

                Claim = x.Claim == null ? null : new ClaimMiniResponseDto
                {
                    ClaimId = x.Claim.Id,
                    ClaimNumber = x.Claim.Number,
                    PolicyNumber = x.Claim.PolicyNumber
                }
            });
            return Ok(response);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateClaimant([FromBody] CreateClaimantRequestDto dto)
        {
            var claimant = new Claimant
            { 
                ClaimId = dto.ClaimId,
                Name = dto.ClaimantName,
                ReserveType = dto.ReserveType,
                PaidAmount = dto.PaidAmount,
                ReserveAmount = dto.ReserveAmount
            };

            var result = await _claimantsService.Add(claimant);

            var response = new ClaimantResponseDto
            {
                ClaimantId = result.Id,
                ClaimId = result.ClaimId,
                ClaimantName = result.Name,
                ReserveType = result.ReserveType,
                PaidAmount = result.PaidAmount,
                ReserveAmount = result.ReserveAmount,

                Claim = result.Claim == null ? null : new ClaimMiniResponseDto
                {
                    ClaimId = result.Claim.Id,
                    ClaimNumber = result.Claim.Number,
                    PolicyNumber = result.Claim.PolicyNumber
                }
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClaimant(int id , [FromBody] UpdateClaimantRequestDto dto )
        {
            var claimant = new Claimant
            {
                ClaimId = dto.ClaimId,
                Name = dto.ClaimantName,
                ReserveType = dto.ReserveType,
                PaidAmount = dto.PaidAmount,
                ReserveAmount = dto.ReserveAmount
            };

            var result = await _claimantsService.Update(id, claimant);

            if(result == null) return NotFound();

            var response = new ClaimantResponseDto
            {
                ClaimantId = result.Id,
                ClaimId = result.ClaimId,
                ClaimantName = result.Name,
                ReserveType = result.ReserveType,
                PaidAmount = result.PaidAmount,
                ReserveAmount = result.ReserveAmount,

                Claim = result.Claim == null ? null : new ClaimMiniResponseDto
                {
                    ClaimId = result.Claim.Id,
                    ClaimNumber = result.Claim.Number,
                    PolicyNumber = result.Claim.PolicyNumber
                }
            };

            return Ok(response);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _claimantsService.GetAll();
            if (result == null)
                return NotFound();
            var response = result.Select(x => new ClaimantResponseDto
            {
                ClaimantId = x.Id,
                ClaimId = x.ClaimId,
                ClaimantName = x.Name,
                ReserveType = x.ReserveType,
                PaidAmount = x.PaidAmount,
                ReserveAmount = x.ReserveAmount,

                Claim = x.Claim == null ? null : new ClaimMiniResponseDto
                {
                    ClaimId = x.Claim.Id,
                    ClaimNumber = x.Claim.Number,
                    PolicyNumber = x.Claim.PolicyNumber
                }
            });
            return Ok(response);
        }
        [HttpGet("claimant/{Claimantid}")]
        public async Task<IActionResult> GeTByClaimant(int Claimantid)
        {
            var result = await _claimantsService.GetByClaimantId(Claimantid);
            if (result == null)
                return NotFound();
            var response = new ClaimantResponseDto
            {
                ClaimantId = result.Id,
                ClaimId = result.ClaimId,
                ClaimantName = result.Name,
                ReserveType = result.ReserveType,
                PaidAmount = result.PaidAmount,
                ReserveAmount = result.ReserveAmount,

                Claim = result.Claim == null ? null : new ClaimMiniResponseDto
                {
                    ClaimId = result.Claim.Id,
                    ClaimNumber = result.Claim.Number,
                    PolicyNumber = result.Claim.PolicyNumber
                }
            };
            return Ok(response);
        }
        [HttpDelete("{Claimantid}")]
        public async Task<IActionResult> Delete(int Claimantid)
        {
            var result = await _claimantsService.Delete(Claimantid);
            return Ok(result);
        }
    }
}
