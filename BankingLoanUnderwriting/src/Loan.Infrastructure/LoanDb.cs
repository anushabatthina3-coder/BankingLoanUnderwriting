using Microsoft.EntityFrameworkCore;
using Loan.Domain;
namespace Loan.Infrastructure;
public class LoanDb:DbContext{
 public LoanDb(DbContextOptions<LoanDb> opt):base(opt){}
 public DbSet<LoanApplication> LoanApplications=>Set<LoanApplication>();
}
