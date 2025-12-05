using Loan.Domain;
namespace Loan.Application;
public interface ILoanService{
 Task<LoanDto> SubmitAsync(string customer,decimal income,decimal amount,int score);
 Task<List<LoanDto>> GetAllAsync();
 Task<LoanDto> UnderwriteAsync(Guid id);
}
