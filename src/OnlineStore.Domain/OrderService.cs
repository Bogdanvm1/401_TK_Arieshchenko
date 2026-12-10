namespace OnlineStore.Domain;

public sealed class OrderService
{
    private readonly List<Order> _orders = new();
    private readonly object _sync = new();

    public event Action<Order>? OrderPaid;

    public IReadOnlyList<Order> GetAll()
    {
        lock (_sync)
            return _orders.ToArray();
    }

    public Order? GetById(Guid id)
    {
        lock (_sync)
            return _orders.Find(o => o.Id == id);
    }

    public Order Create(Guid customerId, string productName, decimal amount)
    {
        if (customerId == Guid.Empty ||
            string.IsNullOrWhiteSpace(productName) ||
            amount <= 0)
            throw new ArgumentException("Invalid order data.");

        var order = new Order(
            Guid.NewGuid(),
            customerId,
            productName,
            amount,
            OrderStatus.Pending
        );

        lock (_sync)
            _orders.Add(order);

        return order;
    }

    public Order Pay(Guid id)
    {
        Order paid;

        lock (_sync)
        {
            int index = _orders.FindIndex(o => o.Id == id);

            if (index < 0)
                throw new KeyNotFoundException("Order not found.");

            var order = _orders[index];

            if (order.Status == OrderStatus.Paid)
                throw new InvalidOperationException("Order already paid.");

            paid = order with { Status = OrderStatus.Paid };
            _orders[index] = paid;
        }

        OrderPaid?.Invoke(paid);
        return paid;
    }
}
