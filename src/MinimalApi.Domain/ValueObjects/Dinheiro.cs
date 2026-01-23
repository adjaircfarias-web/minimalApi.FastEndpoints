namespace MinimalApi.Domain.ValueObjects;

public record Dinheiro
{
    public decimal Valor { get; }

    private Dinheiro(decimal valor)
    {
        if (valor < 0)
            throw new ArgumentException("Valor nao pode ser negativo.", nameof(valor));

        Valor = Math.Round(valor, 2);
    }

    public static Dinheiro Criar(decimal valor) => new(valor);

    public static Dinheiro Zero => new(0);

    public static Dinheiro operator +(Dinheiro a, Dinheiro b)
        => new(a.Valor + b.Valor);

    public static Dinheiro operator *(Dinheiro valor, int quantidade)
        => new(valor.Valor * quantidade);

    public static implicit operator decimal(Dinheiro dinheiro) => dinheiro.Valor;
}
