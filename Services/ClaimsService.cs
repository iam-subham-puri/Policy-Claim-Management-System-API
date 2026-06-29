using PolicyClaimsSystemAPI.Models;
using PolicyClaimsSystemAPI.Repositories;

namespace PolicyClaimsSystemAPI.Services
{
    public class ClaimsService : IClaimsService
    {
        private readonly IClaimsRepositories _repositories;
        public ClaimsService(IClaimsRepositories repositories)
        {
            _repositories = repositories;
        }
        public async Task<PolicyClaim> Add(PolicyClaim claim)
        {
            return await _repositories.Add(claim);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repositories.Delete(id);
        }

        public async Task<IEnumerable<PolicyClaim>> GetAll()
        {
            return await _repositories.GetAll();
        }

        public async Task<PolicyClaim?> GetById(int id)
        {
            return await _repositories.GetById(id);
        }

        public async Task<PolicyClaim?> Update(int id, PolicyClaim claim)
        {
            return await _repositories.Update(id, claim);
        }
    }
}
