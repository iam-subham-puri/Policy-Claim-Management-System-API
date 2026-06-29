using Microsoft.EntityFrameworkCore;
using PolicyClaimsSystemAPI.Data;
using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Repositories
{
    public class ClaimsRepositories : IClaimsRepositories
    {
        private readonly AppDbContext _context;
        public ClaimsRepositories(AppDbContext context)
        {
            _context = context;
        }
        public async Task<PolicyClaim> Add(PolicyClaim claim)
        {
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<bool> Delete(int id)
        {
            var clams = await _context.Claims.FirstOrDefaultAsync(x=>x.Id == id);
            if( clams == null )
            {
                return false;
            }
            _context.Claims.Remove(clams);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PolicyClaim>> GetAll()
        {
            return await _context.Claims.ToListAsync();
        }

        public async Task<PolicyClaim?> GetById(int id)
        {
            return await _context.Claims.FirstOrDefaultAsync(x=>x.Id == id);
        }

        public async Task<PolicyClaim?> Update(int id, PolicyClaim claim)
        {
            var ExClaim = await _context.Claims.FirstOrDefaultAsync(x=>x.Id == id);
            if( ExClaim == null )
            {
                return null;
            }
            ExClaim.Number = claim.Number;
            ExClaim.PolicyNumber = claim.PolicyNumber;
            ExClaim.InsuredName = claim.InsuredName;
            ExClaim.Status = claim.Status;
            ExClaim.Amount = claim.Amount;
            ExClaim.DateOfLoss = claim.DateOfLoss;
            await _context.SaveChangesAsync();
            return ExClaim;

        }
    }
}
