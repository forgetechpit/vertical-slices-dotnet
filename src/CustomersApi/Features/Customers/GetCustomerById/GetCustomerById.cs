using CustomersApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CustomersApi.Features.Customers.GetCustomerById;

public sealed record GetCustomerByIdQuery(Guid Id);

public sealed record CustomerResponse(Guid Id, string Name, string Email);

public sealed class GetCustomerByIdHandler(AppDbContext db)
{
    public Task<CustomerResponse?> HandleAsync(GetCustomerByIdQuery query, CancellationToken ct) =>
        db.Customers
            .AsNoTracking()
            .Where(c => c.Id == query.Id)
            .Select(c => new CustomerResponse(c.Id, c.Name, c.Email))
            .FirstOrDefaultAsync(ct);
}

public static class GetCustomerByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/{id:guid}", async (Guid id, GetCustomerByIdHandler handler, CancellationToken ct) =>
            await handler.HandleAsync(new GetCustomerByIdQuery(id), ct) is { } customer
                ? Results.Ok(customer)
                : Results.NotFound());
}
