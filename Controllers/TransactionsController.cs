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
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsService _service;
        public TransactionsController(ITransactionsService service)
        {
            _service = service;
        }

        [HttpGet("claimant/{claimantId}")]
        public async Task<IActionResult> GetTransactionByClaimantId(int claimantId)
        {
            var result = await _service.GetByclaimantsId(claimantId);
            if(result == null) return NotFound();
            var response = result.Select( x => new TransactionResponseDto
            {
                TransactionId = x.Id,
                ClaimantId = x.ClaimantId,
                TransactionDate = x.TransactionDate,
                PaidAmount = x.PaidAmount,
                ReserveAmount = x.ReserveAmount,
                Status = x.Status,

                Claimant = x.Claimant == null ? null : new ClaimantMiniResponseDto
                {
                    ClaimantId = x.Claimant.Id,
                    ClaimantName = x.Claimant.Name,
                    ReserveType = x.Claimant.ReserveType
                }
            });
            return Ok(response);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Addtransaction([FromBody] CreateTransactionRequestDto dto)
        {
            var transaction = new Transaction
            {
                ClaimantId = dto.ClaimantId,
                TransactionDate = dto.TransactionDate,
                PaidAmount = dto.PaidAmount,
                ReserveAmount = dto.ReserveAmount,
                Status = dto.Status
            };

            var result = await _service.Add(transaction);

            var response = new TransactionResponseDto
            {
                TransactionId = result.Id,
                ClaimantId = result.ClaimantId,
                TransactionDate = result.TransactionDate,
                PaidAmount = result.PaidAmount,
                ReserveAmount = result.ReserveAmount,
                Status = result.Status,

                Claimant = result.Claimant == null ? null : new ClaimantMiniResponseDto
                {
                    ClaimantId = result.Claimant.Id,
                    ClaimantName = result.Claimant.Name,
                    ReserveType = result.Claimant.ReserveType
                }
            };

            return Ok(response);
        }
        [HttpDelete("TransactionId/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            return Ok(result);
        }

        [HttpGet("{TransactionId}")]
        public async Task<IActionResult> GetById(int TransactionId)
        {
            var result = await _service.GetById(TransactionId);
            if (result == null) return NotFound();
            var response = result.Select(x => new TransactionResponseDto
            {
                TransactionId = x.Id,
                ClaimantId = x.ClaimantId,
                TransactionDate = x.TransactionDate,
                PaidAmount = x.PaidAmount,
                ReserveAmount = x.ReserveAmount,
                Status = x.Status,

                Claimant = x.Claimant == null ? null : new ClaimantMiniResponseDto
                {
                    ClaimantId = x.Claimant.Id,
                    ClaimantName = x.Claimant.Name,
                    ReserveType = x.Claimant.ReserveType
                }
            });
            return Ok(response);
        }

    }
}
