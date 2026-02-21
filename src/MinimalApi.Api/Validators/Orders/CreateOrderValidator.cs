using FastEndpoints;
using FluentValidation;
using MinimalApi.Application.DTOs.Orders;

namespace MinimalApi.Api.Validators.Orders;

public class CreateOrderValidator : Validator<OrderRequest>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.OrderDate)
            .NotEmpty().WithMessage("Order date is required.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(200).WithMessage("Customer name must have at most 200 characters.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Product is required.");

        RuleFor(x => x.ProductQuantity)
            .GreaterThan(0).WithMessage("Product quantity must be greater than zero.");
    }
}
