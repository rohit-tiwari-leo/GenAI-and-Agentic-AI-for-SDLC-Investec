using OrderRefund.Api.Domain;

namespace OrderRefund.Api.Services;

public interface IOrderRepository
{
    Task<OrderItem?> GetItemAsync(string orderId, string itemId, CancellationToken cancellationToken);
}

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<(string OrderId, string ItemId), OrderItem> _items =
        new(StringTupleComparer.OrdinalIgnoreCase)
        {
            [("ORD-1001", "ITEM-1")] = new("ORD-1001", "ITEM-1", 100m, 5,
                DateTimeOffset.UtcNow.AddDays(-10), false, false),
            [("ORD-1002", "ITEM-2")] = new("ORD-1002", "ITEM-2", 10.10m, 3,
                DateTimeOffset.UtcNow.AddDays(-30), false, false),
            [("ORD-1003", "ITEM-3")] = new("ORD-1003", "ITEM-3", 49.99m, 2,
                DateTimeOffset.UtcNow.AddDays(-5), false, false),
            [("ORD-1004", "ITEM-4")] = new("ORD-1004", "ITEM-4", 25m, 1,
                DateTimeOffset.UtcNow.AddDays(-2), true, false),
            [("ORD-1005", "ITEM-5")] = new("ORD-1005", "ITEM-5", 75m, 1,
                DateTimeOffset.UtcNow.AddDays(-2), false, true)
        };

    public Task<OrderItem?> GetItemAsync(string orderId, string itemId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items.TryGetValue((orderId, itemId), out var item);
        return Task.FromResult(item);
    }

    private sealed class StringTupleComparer : IEqualityComparer<(string OrderId, string ItemId)>
    {
        public static StringTupleComparer OrdinalIgnoreCase { get; } = new();
        public bool Equals((string OrderId, string ItemId) x, (string OrderId, string ItemId) y) =>
            StringComparer.OrdinalIgnoreCase.Equals(x.OrderId, y.OrderId) &&
            StringComparer.OrdinalIgnoreCase.Equals(x.ItemId, y.ItemId);
        public int GetHashCode((string OrderId, string ItemId) obj) =>
            HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(obj.OrderId),
                StringComparer.OrdinalIgnoreCase.GetHashCode(obj.ItemId));
    }
}
