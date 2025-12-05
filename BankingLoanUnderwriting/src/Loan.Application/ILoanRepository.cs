using Loan.Domain;
namespace Loan.Application;
public interface ILoanRepository{
 Task AddAsync(LoanApplication l);
 Task<LoanApplication?> GetAsync(Guid id);
 Task<List<LoanApplication>> GetAllAsync();
 Task SaveAsync();
}
