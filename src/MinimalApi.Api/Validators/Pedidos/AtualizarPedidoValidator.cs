using FastEndpoints;
using FluentValidation;
using MinimalApi.Api.Endpoints.Pedidos;

namespace MinimalApi.Api.Validators.Pedidos;

public class AtualizarPedidoValidator : Validator<AtualizarPedidoEndpointRequest>
{
    public AtualizarPedidoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id do pedido e obrigatorio.");

        RuleFor(x => x.DataPedido)
            .NotEmpty().WithMessage("Data do pedido e obrigatoria.");

        RuleFor(x => x.NomeCliente)
            .NotEmpty().WithMessage("Nome do cliente e obrigatorio.")
            .MaximumLength(200).WithMessage("Nome do cliente deve ter no maximo 200 caracteres.");
    }
}
