using FastEndpoints;
using FluentValidation;
using MinimalApi.Api.Endpoints.Produtos;

namespace MinimalApi.Api.Validators.Produtos;

public class AtualizarProdutoValidator : Validator<AtualizarProdutoEndpointRequest>
{
    public AtualizarProdutoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id do produto e obrigatorio.");

        RuleFor(x => x.NomeProduto)
            .NotEmpty().WithMessage("Nome do produto e obrigatorio.")
            .MaximumLength(200).WithMessage("Nome do produto deve ter no maximo 200 caracteres.");

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("Preco deve ser maior que zero.");

        RuleFor(x => x.Quantidade)
            .GreaterThanOrEqualTo(0).WithMessage("Quantidade nao pode ser negativa.");

        RuleFor(x => x.Valor)
            .GreaterThan(0).WithMessage("Valor deve ser maior que zero.");

        RuleFor(x => x.Descricao)
            .MaximumLength(1000).WithMessage("Descricao deve ter no maximo 1000 caracteres.")
            .When(x => x.Descricao is not null);
    }
}
