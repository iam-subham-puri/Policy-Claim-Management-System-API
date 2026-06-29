using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PolicyClaimsSystemAPI.DTO.Request;
using PolicyClaimsSystemAPI.DTO.Response;
using PolicyClaimsSystemAPI.Models;
using PolicyClaimsSystemAPI.Services;
using System.Security.Claims;

namespace PolicyClaimsSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimsService _service;
        public ClaimsController(IClaimsService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetClaims()
        {
            var result = await _service.GetAll();
            var response = result.Select(x => new ClaimResponseDto
            {
                ClaimId = x.Id,
                ClaimNumber = x.Number,
                PolicyNumber = x.PolicyNumber,
                InsuredName = x.InsuredName,
                ClaimStatus = x.Status,
                ClaimAmount = x.Amount,
                DateOfLoss = x.DateOfLoss,
            });

            return Ok(response);

        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClaims(int id)
        {
            var Claims = await _service.GetById(id);

            if (Claims == null)
            {
                return NotFound();
            }
            var response = new ClaimResponseDto
            {
                ClaimId = Claims.Id,
                ClaimNumber = Claims.Number,
                PolicyNumber = Claims.PolicyNumber,
                InsuredName = Claims.InsuredName,
                ClaimStatus = Claims.Status,
                ClaimAmount = Claims.Amount,
                DateOfLoss = Claims.DateOfLoss,
            };

            return Ok(response);
        }

        // POST: api/products
        [HttpPost("Create")]
        public async Task<IActionResult> CreateClaims([FromBody] CreateClaimRequestDto dto)
        {
            var Claim = new PolicyClaim
            {
                Number = dto.ClaimNumber,
                PolicyNumber = dto.PolicyNumber,
                InsuredName = dto.InsuredName,
                Status = dto.ClaimStatus,
                Amount = dto.ClaimAmount,
                DateOfLoss = dto.DateOfLoss,
            };

            var result = await _service.Add(Claim);

            var response = new ClaimResponseDto
            {
                ClaimId = result.Id,
                ClaimNumber = result.Number,
                PolicyNumber = result.PolicyNumber,
                InsuredName= result.InsuredName,
                ClaimStatus = result.Status,
                ClaimAmount = result.Amount,
                DateOfLoss= result.DateOfLoss,
            };

            return Ok(response);
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClaims(int id, [FromBody] UpdateClaimRequestDto dto)
        {
            var claim = new PolicyClaim
            {
                Number = dto.ClaimNumber,
                PolicyNumber = dto.PolicyNumber,
                InsuredName = dto.InsuredName,
                Status = dto.ClaimStatus,
                Amount = dto.ClaimAmount,
                DateOfLoss = dto.DateOfLoss
            };
            var updated = await _service.Update(id, claim);

            if (updated == null)
            {
                return NotFound();
            }
            var response = new ClaimResponseDto
            {
                ClaimId = updated.Id,
                ClaimNumber = updated.Number,
                PolicyNumber = updated.PolicyNumber,
                InsuredName = updated.InsuredName,
                ClaimStatus = updated.Status,
                ClaimAmount = updated.Amount,
                DateOfLoss = updated.DateOfLoss
            };

            return Ok(response);
        }

        // DELETE: api/products/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClaims(int id)
        {
            var deleted = await _service.Delete(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
