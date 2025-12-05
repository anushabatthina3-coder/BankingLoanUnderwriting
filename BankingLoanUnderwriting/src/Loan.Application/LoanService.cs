using Loan.Domain;
namespace Loan.Application;
public class LoanService:ILoanService{
 private readonly ILoanRepository _repo;
 public LoanService(ILoanRepository repo)=>_repo=repo;
 public async Task<LoanDto> SubmitAsync(string customer,decimal income,decimal amount,int score){
  var l=new LoanApplication(customer,income,amount,score);
  await _repo.AddAsync(l); await _repo.SaveAsync();
  return Map(l);
 }
 public async Task<List<LoanDto>> GetAllAsync()=>(await _repo.GetAllAsync()).Select(Map).ToList();
 public async Task<LoanDto> UnderwriteAsync(Guid id){
  var l=await _repo.GetAsync(id)??throw new Exception("Not found");
  // simple underwriting logic
  if(l.CreditScore>=700 and l.AnnualIncome>=l.LoanAmount*0.3m):
      l.Approve("Strong credit profile");
  else:
      l.Reject("Risk too high");
  await _repo.SaveAsync();
  return Map(l);
 }
 private static LoanDto Map(LoanApplication l)=>new(l.Id,l.CustomerName,l.AnnualIncome,l.LoanAmount,l.CreditScore,l.Status.ToString(),l.DecisionNotes);
}
