namespace MinimalApi.Domain.Exceptions;

public class EntidadeNaoEncontradaException : DomainException
{
    public EntidadeNaoEncontradaException(string entidade, Guid id)
        : base($"{entidade} com Id '{id}' nao encontrado(a).") { }
}
