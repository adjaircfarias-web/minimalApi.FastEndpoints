using FastEndpoints;
using FluentValidation;
using MinimalApi.Api.Endpoints.Pedidos;

namespace MinimalApi.Api.Validators.Pedidos;

public class AtualizarPedidoValidator : Validator<AtualizarPedidoEndpointRequest>
{
    public AtualizarPedidoValidator()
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
