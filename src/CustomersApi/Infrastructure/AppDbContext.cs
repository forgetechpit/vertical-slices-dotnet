using CustomersApi.Features.Customers;
using Microsoft.EntityFrameworkCore;

namespace CustomersApi.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
}
