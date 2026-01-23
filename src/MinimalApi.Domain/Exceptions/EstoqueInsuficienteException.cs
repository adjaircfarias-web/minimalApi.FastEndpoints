namespace MinimalApi.Domain.Exceptions;

public class EstoqueInsuficienteException : DomainException
{
    public string NomeProduto { get; }
    public int QuantidadeDisponivel { get; }
    public int QuantidadeSolicitada { get; }

    public EstoqueInsuficienteException(string nomeProduto, int disponivel, int solicitada)
        : base($"Estoque insuficiente para '{nomeProduto}'. Disponivel: {disponivel}, Solicitado: {solicitada}")
    {
        NomeProduto = nomeProduto;
        QuantidadeDisponivel = disponivel;
        QuantidadeSolicitada = solicitada;
    }
}
