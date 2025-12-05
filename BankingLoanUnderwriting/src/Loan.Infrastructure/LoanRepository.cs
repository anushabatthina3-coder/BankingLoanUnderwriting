using Loan.Application;
using Loan.Domain;
using Microsoft.EntityFrameworkCore;
namespace Loan.Infrastructure;
public class LoanRepository:ILoanRepository{
 private readonly LoanDb _db;
 public LoanRepository(LoanDb db)=>_db=db;
 public async Task AddAsync(LoanApplication l)=>await _db.LoanApplications.AddAsync(l);
 public Task<LoanApplication?> GetAsync(Guid id)=>_db.LoanApplications.FirstOrDefaultAsync(x=>x.Id==id).AsTask();
 public Task<List<LoanApplication>> GetAllAsync()=>_db.LoanApplications.ToListAsync();
 public Task SaveAsync()=>_db.SaveChangesAsync();
}
