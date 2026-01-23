namespace MinimalApi.Domain.ValueObjects;

public record Quantidade
{
    public int Valor { get; }

    private Quantidade(int valor)
    {
        if (valor < 0)
            throw new ArgumentException("Quantidade nao pode ser negativa.", nameof(valor));

        Valor = valor;
    }

    public static Quantidade Criar(int valor) => new(valor);

    public static Quantidade Zero => new(0);

    public bool TemEstoqueSuficiente(int quantidadeSolicitada)
        => Valor >= quantidadeSolicitada;

    public Quantidade Subtrair(int quantidade)
    {
        if (quantidade > Valor)
            throw new InvalidOperationException("Quantidade insuficiente para subtracao.");

        return new Quantidade(Valor - quantidade);
    }

    public Quantidade Adicionar(int quantidade) => new(Valor + quantidade);

    public static implicit operator int(Quantidade quantidade) => quantidade.Valor;
}
