namespace MinimalApi.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public string ProductName { get; }
    public int AvailableQuantity { get; }
    public int RequestedQuantity { get; }

    public InsufficientStockException(string productName, int available, int requested)
        : base($"Insufficient stock for '{productName}'. Available: {available}, Requested: {requested}")
    {
        ProductName = productName;
        AvailableQuantity = available;
        RequestedQuantity = requested;
    }
}
