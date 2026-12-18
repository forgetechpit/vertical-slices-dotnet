using FluentValidation;

namespace CustomersApi.Features.Customers.CreateCustomer;

public sealed record CreateCustomerCommand(string Name, string Email);

public sealed record CreateCustomerResult(Guid Id);

public sealed class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
