using CustomersApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CustomersApi.Features.Customers.CreateCustomer;

public sealed class CreateCustomerHandler(AppDbContext db)
{
    // Retorna null quando o e-mail já existe (regra de negócio desta feature).
    public async Task<CreateCustomerResult?> HandleAsync(CreateCustomerCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        if (await db.Customers.AnyAsync(c => c.Email == email, ct))
            return null;

        var customer = new Customer { Name = command.Name.Trim(), Email = email };
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);

        return new CreateCustomerResult(customer.Id);
    }
}
