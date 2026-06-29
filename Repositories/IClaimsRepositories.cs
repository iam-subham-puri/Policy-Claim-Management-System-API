using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Repositories
{
    public interface IClaimsRepositories
    {
        Task<IEnumerable<PolicyClaim>> GetAll();
        Task<PolicyClaim?> GetById(int  id);
        Task<PolicyClaim> Add(PolicyClaim claim);
        Task<PolicyClaim?> Update(int id,PolicyClaim claim);
        Task<bool> Delete(int id);
    }
}
