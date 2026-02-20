using FastEndpoints;
using FluentValidation;
using MinimalApi.Api.Endpoints.Produtos;

namespace MinimalApi.Api.Validators.Produtos;

public class AtualizarProdutoValidator : Validator<AtualizarProdutoEndpointRequest>
{
    public AtualizarProdutoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Product ID is required.");

        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name must have at most 200 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must have at most 1000 characters.")
            .When(x => x.Description is not null);
    }
}
