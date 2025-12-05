namespace Loan.Application;
public record LoanDto(Guid Id,string CustomerName,decimal AnnualIncome,decimal LoanAmount,int CreditScore,string Status,string? Notes);
