namespace OrderRefund.Api.Domain;

public abstract class RefundDomainException(string message) : Exception(message);

public sealed class OrderNotFoundException(string orderId)
    : RefundDomainException($"Order '{orderId}' was not found.")
{
    public string OrderId { get; } = orderId;
}

public sealed class ItemNotRefundableException(string itemId)
    : RefundDomainException($"Item '{itemId}' is not eligible for a refund.")
{
    public string ItemId { get; } = itemId;
}

public sealed class RefundWindowExpiredException(string orderId)
    : RefundDomainException($"The 30-day refund window has expired for order '{orderId}'.")
{
    public string OrderId { get; } = orderId;
}

public sealed class DuplicateRefundException(string idempotencyKey)
    : RefundDomainException($"A refund has already been processed for idempotency key '{idempotencyKey}'.")
{
    public string IdempotencyKey { get; } = idempotencyKey;
}
