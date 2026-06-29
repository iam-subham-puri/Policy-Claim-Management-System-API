using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Services
{
    public interface ITransactionsService
    {
        Task<IEnumerable<Transaction>> GetByclaimantsId(int claimantsId);
        Task<Transaction> Add(Transaction transaction);
        Task<bool> Delete(int Id);
        Task<IEnumerable<Transaction>> GetById(int id);
    }
}
