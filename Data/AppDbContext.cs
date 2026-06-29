using Microsoft.EntityFrameworkCore;
using PolicyClaimsSystemAPI.Models;

namespace PolicyClaimsSystemAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<PolicyClaimsSystemAPI.Models.PolicyClaim> Claims { get; set; }
        public DbSet<Claimant> Claimants { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
