using OrderRefund.Api.Domain;

namespace OrderRefund.Api.Services;

public interface IRefundLedger
{
    bool TryAdd(string idempotencyKey, RefundDecision decision);
    bool Contains(string idempotencyKey);
}

public sealed class InMemoryRefundLedger : IRefundLedger
{
    private readonly Dictionary<string, RefundDecision> _entries = new(StringComparer.Ordinal);
    private readonly object _gate = new();

    public bool TryAdd(string idempotencyKey, RefundDecision decision)
    {
        lock (_gate)
        {
            if (_entries.ContainsKey(idempotencyKey)) return false;
            _entries.Add(idempotencyKey, decision);
            return true;
        }
    }

    public bool Contains(string idempotencyKey)
    {
        lock (_gate) return _entries.ContainsKey(idempotencyKey);
    }
}
