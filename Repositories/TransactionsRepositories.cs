using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PolicyClaimsSystemAPI.Data;
using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Repositories
{
    public class TransactionsRepositories : ITransactionsRepositories
    {
        private readonly AppDbContext _context;
        public TransactionsRepositories(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Transaction> Add(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return await _context.Transactions
                .Include(t => t.Claimant)
                .FirstAsync(x => x.Id == transaction.Id);
        }

        public async Task<bool> Delete(int Id)
        {
            var result = await _context.Transactions.FirstOrDefaultAsync(x => x.Id == Id);
            if (result == null) return false;
            _context.Remove(result);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Transaction>> GetByclaimantsId(int claimantsId)
        {
            return await _context.Transactions.Include(t => t.Claimant).Where(x => x.ClaimantId == claimantsId).ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetById(int id)
        {
            var result = await _context.Transactions.Where(x => x.Id == id).ToListAsync();
            return result;
        }
    }
}
