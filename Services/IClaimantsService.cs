using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Services
{
    public interface IClaimantsService
    {
        Task<IEnumerable<Claimant>> GetByClaimId(int claimId);
        Task<Claimant> Add(Claimant claimant);
        Task<Claimant?> Update(int id, Claimant claimant);
        Task<Claimant?> GetByClaimantId(int claimantId);
        Task<bool> Delete(int claimantId);
        Task<IEnumerable<Claimant>> GetAll();
    }
}
