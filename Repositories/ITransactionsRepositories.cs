using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Repositories
{
    public interface ITransactionsRepositories
    {
        Task<IEnumerable<Transaction>> GetByclaimantsId(int claimantsId);
        Task<Transaction> Add(Transaction transaction);
        Task<bool> Delete(int Id);
        Task<IEnumerable<Transaction>> GetById(int id);

    }
}
