using OnlineStore.Domain;

namespace OnlineStore.Api.Data;

public sealed class OrderRow
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; }
    public List<OrderLineRow> Lines { get; set; } = new();
}

public sealed class OrderLineRow
{
    public Guid Id { get; set; }
    public Guid OrderRowId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
