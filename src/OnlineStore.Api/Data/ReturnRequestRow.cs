using OnlineStore.Domain;

namespace OnlineStore.Api.Data;

public sealed class ReturnRequestRow
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public DateTime CreatedAt { get; set; }
    public ReturnStatus Status { get; set; }
    public List<ReturnItemRow> Items { get; set; } = new();
}

public sealed class ReturnItemRow
{
    public Guid Id { get; set; }
    public Guid ReturnRequestId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public string Reason { get; set; } = "";
}
