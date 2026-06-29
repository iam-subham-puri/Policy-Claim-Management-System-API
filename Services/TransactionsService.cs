using PolicyClaimsSystemAPI.Repositories;
using PolicyClaimsSystemAPI.Models;
namespace PolicyClaimsSystemAPI.Services
{
    public class TransactionsService : ITransactionsService
    {
        private readonly ITransactionsRepositories _repositories;
        public TransactionsService(ITransactionsRepositories repositories)
        {
            _repositories = repositories;
        }
        public async Task<Transaction> Add(Transaction transaction)
        {
            return await _repositories.Add(transaction);
        }

        public async Task<bool> Delete(int Id)
        {
           return await _repositories.Delete(Id);
        }

        public async Task<IEnumerable<Transaction>> GetByclaimantsId(int claimantsId)
        {
            return await _repositories.GetByclaimantsId(claimantsId);
        }

        public Task<IEnumerable<Transaction>> GetById(int id)
        {
            return _repositories.GetById(id);
        }
    }
}
