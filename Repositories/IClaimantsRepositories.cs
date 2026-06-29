using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Repositories
{
    public interface IClaimantsRepositories
    {
        Task<IEnumerable<Claimant>> GetAll();
        Task<IEnumerable<Claimant>> GetByClaimId(int claimId);
        Task<Claimant> Add(Claimant claimant);
        Task<Claimant?> Update(int id, Claimant claimant);
        Task<Claimant?> GetByClaimantId(int claimantId);
        Task<bool> Delete(int claimantId);
    }
}
