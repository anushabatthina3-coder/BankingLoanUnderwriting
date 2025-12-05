using Loan.Application;
using Loan.Infrastructure;
using Microsoft.EntityFrameworkCore;

var b=WebApplication.CreateBuilder(args);
b.Services.AddDbContext<LoanDb>(o=>o.UseInMemoryDatabase("LoanDB"));
b.Services.AddScoped<ILoanRepository,LoanRepository>();
b.Services.AddScoped<ILoanService,LoanService>();
b.Services.AddEndpointsApiExplorer();
b.Services.AddSwaggerGen();
var app=b.Build();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}

app.MapPost("/api/loan",async(ILoanService s,string customer,decimal income,decimal amount,int score)=>
 Results.Ok(await s.SubmitAsync(customer,income,amount,score)));

app.MapGet("/api/loan",async(ILoanService s)=>
 Results.Ok(await s.GetAllAsync()));

app.MapPost("/api/loan/{id}/underwrite",async(ILoanService s,Guid id)=>
 Results.Ok(await s.UnderwriteAsync(id)));

app.Run();
