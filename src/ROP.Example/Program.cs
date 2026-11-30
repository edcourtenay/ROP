using EdCourtenay.ROP;
using EdCourtenay.ROP.Example.Models;
using EdCourtenay.ROP.Example.Services;

using Microsoft.AspNetCore.Mvc;

using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<TransferService>();
builder.Services.AddScoped<ValidationService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapPost("/api/transfer", (ValidationService validationService, TransferService transferService, [FromBody] TransferRequest request) =>
    validationService.ValidateAccounts(request)
    .Tee(_ => app.Logger.LogInformation("Accounts validated"))
    .Bind(transferService.CheckSufficientFunds)
    .Bind(transferService.RingfenceSourceAmount)
    .Bind(transferService.TransferRingfencedAmount)
    .TeeFailure(error => app.Logger.LogWarning("Transfer failed: {Error}", error))
    .Map(r => new TransferResponse(r.FromAccount, r.ToAccount, r.TransferAmount, r.RingfenceReference))
    .MapFailure(error => new ProblemDetails
    {
        Title = "Transfer failed",
        Detail = error.ToString(),
        Status = StatusCodes.Status400BadRequest
    })
    .Merge(Results.Ok, Results.BadRequest));

app.Run();

public partial class Program;