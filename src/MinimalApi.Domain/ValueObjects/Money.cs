namespace MinimalApi.Domain.ValueObjects;

public record Money
{
    public decimal Value { get; }

    private Money(decimal valor)
    {
        if (valor < 0)
            throw new ArgumentException("Value cannot be negative.", nameof(valor));

        Value = Math.Round(valor, 2);
    }

    public static Money Create(decimal valor) => new(valor);

    public static Money Zero => new(0);

    public static Money operator +(Money a, Money b)
        => new(a.Value + b.Value);

    public static Money operator *(Money valor, int quantidade)
        => new(valor.Value * quantidade);

    public static implicit operator decimal(Money money) => money.Value;
}
