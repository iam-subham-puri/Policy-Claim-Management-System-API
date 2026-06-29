using PolicyClaimsSystemAPI.Data;
using PolicyClaimsSystemAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace PolicyClaimsSystemAPI.Repositories
{
    public class ClaimantsRepositories : IClaimantsRepositories
    {
        private readonly AppDbContext _context;
        public ClaimantsRepositories(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Claimant> Add(Claimant claimant)
        {
            _context.Claimants.Add(claimant);
            await _context.SaveChangesAsync();

            await _context.Claimants
                .Include(c => c.Claim)
                .FirstAsync(x => x.Id == claimant.Id);

            return claimant;
        }

        public async Task<bool> Delete(int claimantId)
        {
            var result = await _context.Claimants.FirstOrDefaultAsync(x=> x.Id == claimantId);
            if(result == null) return false;
            _context.Remove(result);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Claimant>> GetAll()
        {
            return await _context.Claimants.ToListAsync();
        }

        public async Task<Claimant?> GetByClaimantId(int claimantId)
        {
            return await _context.Claimants.Where(x=>x.Id == claimantId).FirstOrDefaultAsync();
            
        }

        public async Task<IEnumerable<Claimant>> GetByClaimId(int claimId)
        {
            return await _context.Claimants.Include(c => c.Claim).Where(x => x.ClaimId == claimId).ToListAsync();
        }

        public async Task<Claimant?> Update(int id, Claimant claimant)
        {
            var exclaimant = await _context.Claimants.FindAsync(id);

            if (exclaimant == null)
            {
                return null;
            }

            exclaimant.Name = claimant.Name;
            exclaimant.ReserveType = claimant.ReserveType;
            exclaimant.PaidAmount = claimant.PaidAmount;
            exclaimant.ReserveAmount = claimant.ReserveAmount;

            await _context.SaveChangesAsync();

            return exclaimant;

        }
    }
}
