namespace OrderRefund.Api.Domain;

public sealed record RefundRequest(
    string OrderId,
    string ItemId,
    int Quantity,
    bool IsDefective,
    string IdempotencyKey);

public sealed record RefundDecision(
    string OrderId,
    string ItemId,
    int Quantity,
    decimal GrossAmount,
    decimal FeeRate,
    decimal FeeAmount,
    decimal RefundAmount,
    string IdempotencyKey,
    DateTimeOffset ProcessedAtUtc);

public sealed record OrderItem(
    string OrderId,
    string ItemId,
    decimal UnitPrice,
    int Quantity,
    DateTimeOffset DeliveredAtUtc,
    bool IsDigital,
    bool IsFinalSale);
