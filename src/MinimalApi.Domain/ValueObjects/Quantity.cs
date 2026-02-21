namespace MinimalApi.Domain.ValueObjects;

public record Quantity
{
    public int Value { get; }

    private Quantity(int value)
    {
        if (value < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(value));

        Value = value;
    }

    public static Quantity Create(int value) => new(value);

    public static Quantity Zero => new(0);

    public bool HasEnoughStock(int requestedQuantity)
        => Value >= requestedQuantity;

    public Quantity Subtract(int quantity)
    {
        if (quantity > Value)
            throw new InvalidOperationException("Insufficient quantity for subtraction.");

        return new Quantity(Value - quantity);
    }

    public Quantity Add(int quantity) => new(Value + quantity);

    public static implicit operator int(Quantity quantity) => quantity.Value;
}
