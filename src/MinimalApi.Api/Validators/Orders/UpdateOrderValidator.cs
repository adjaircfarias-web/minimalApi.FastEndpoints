using FastEndpoints;
using FluentValidation;
using MinimalApi.Api.Endpoints.Orders;

namespace MinimalApi.Api.Validators.Orders;

public class UpdateOrderValidator : Validator<UpdateOrderRequest>
{
    public UpdateOrderValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Order ID is required.");

        RuleFor(x => x.OrderDate)
            .NotEmpty().WithMessage("Order date is required.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(200).WithMessage("Customer name must have at most 200 characters.");
    }
}
