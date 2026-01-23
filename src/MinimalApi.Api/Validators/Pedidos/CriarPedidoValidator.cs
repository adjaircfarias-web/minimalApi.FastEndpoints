using FastEndpoints;
using FluentValidation;
using MinimalApi.Application.DTOs.Pedidos;

namespace MinimalApi.Api.Validators.Pedidos;

public class CriarPedidoValidator : Validator<PedidoRequest>
{
    public CriarPedidoValidator()
    {
        RuleFor(x => x.DataPedido)
            .NotEmpty().WithMessage("Data do pedido e obrigatoria.");

        RuleFor(x => x.NomeCliente)
            .NotEmpty().WithMessage("Nome do cliente e obrigatorio.")
            .MaximumLength(200).WithMessage("Nome do cliente deve ter no maximo 200 caracteres.");

        RuleFor(x => x.ProdutoId)
            .NotEmpty().WithMessage("Produto e obrigatorio.");

        RuleFor(x => x.QuantidadeProduto)
            .GreaterThan(0).WithMessage("Quantidade do produto deve ser maior que zero.");
    }
}
