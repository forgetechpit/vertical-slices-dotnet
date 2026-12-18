using CustomersApi.Features.Customers;
using CustomersApi.Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("customers"));
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddCustomerSlices();   // cada feature registra os próprios handlers

var app = builder.Build();

app.MapCustomers();                     // e os próprios endpoints

app.Run();

public partial class Program;
