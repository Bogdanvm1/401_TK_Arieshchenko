namespace OnlineStore.Domain;

public enum OrderStatus
{
    Pending,
    Paid
}

public sealed record Order(
    Guid Id,
    Guid CustomerId,
    string ProductName,
    decimal Amount,
    OrderStatus Status
);
