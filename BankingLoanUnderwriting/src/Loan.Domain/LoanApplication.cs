namespace Loan.Domain;
public enum UnderwritingStatus{Submitted,PendingReview,Approved,Rejected}
public class LoanApplication{
 public Guid Id{get;private set;}=Guid.NewGuid();
 public string CustomerName{get;private set;}="";
 public decimal AnnualIncome{get;private set;}
 public decimal LoanAmount{get;private set;}
 public int CreditScore{get;private set;}
 public UnderwritingStatus Status{get;private set;}=UnderwritingStatus.Submitted;
 public string? DecisionNotes{get;private set;}
 private LoanApplication(){}
 public LoanApplication(string name,decimal income,decimal amount,int score){
  CustomerName=name; AnnualIncome=income; LoanAmount=amount; CreditScore=score;
 }
 public void Approve(string notes){Status=UnderwritingStatus.Approved; DecisionNotes=notes;}
 public void Reject(string notes){Status=UnderwritingStatus.Rejected; DecisionNotes=notes;}
}
