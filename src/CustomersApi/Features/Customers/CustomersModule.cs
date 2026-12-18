using CustomersApi.Features.Customers.CreateCustomer;
using CustomersApi.Features.Customers.GetCustomerById;

namespace CustomersApi.Features.Customers;

public static class CustomersModule
{
    // Registro dos handlers da feature (no lugar do MediatR, para o exemplo não ter dependência extra).
    public static IServiceCollection AddCustomerSlices(this IServiceCollection services)
    {
        services.AddScoped<CreateCustomerHandler>();
        services.AddScoped<GetCustomerByIdHandler>();
        return services;
    }

    public static IEndpointRouteBuilder MapCustomers(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/customers").WithTags("Customers");

        CreateCustomerEndpoint.Map(group);
        GetCustomerByIdEndpoint.Map(group);

        return app;
    }
}
