using FluentValidation;

namespace CustomersApi.Features.Customers.CreateCustomer;

public static class CreateCustomerEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", async (
            CreateCustomerCommand command,
            IValidator<CreateCustomerCommand> validator,
            CreateCustomerHandler handler,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var result = await handler.HandleAsync(command, ct);

            return result is null
                ? Results.Conflict(new { error = "Já existe um cliente com este e-mail." })
                : Results.Created($"/customers/{result.Id}", result);
        });
}
