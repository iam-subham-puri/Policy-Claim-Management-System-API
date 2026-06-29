using PolicyClaimsSystemAPI.Data;
using PolicyClaimsSystemAPI.Models;
using Microsoft.EntityFrameworkCore;
using PolicyClaimsSystemAPI.Repositories;
namespace PolicyClaimsSystemAPI.Services
{
    public class ClaimantsService : IClaimantsService
    {
        private readonly IClaimantsRepositories _repositories;
        public ClaimantsService(IClaimantsRepositories repositories)
        {
            _repositories = repositories;
        }
        public async Task<Claimant> Add(Claimant claimant)
        {
            return await _repositories.Add(claimant);
        }

        public async Task<bool> Delete(int claimantId)
        {
            return await _repositories.Delete(claimantId);
        }

        public async Task<IEnumerable<Claimant>> GetAll()
        {
            return await _repositories.GetAll();
        }

        public async Task<Claimant?> GetByClaimantId(int claimantId)
        {
            return await _repositories.GetByClaimantId(claimantId);
        }

        public async Task<IEnumerable<Claimant>> GetByClaimId(int claimId)
        {
            return await _repositories.GetByClaimId(claimId);
        }

        public async Task<Claimant?> Update(int id, Claimant claimant)
        {
            return await _repositories.Update(id, claimant);
        }
    }
}
