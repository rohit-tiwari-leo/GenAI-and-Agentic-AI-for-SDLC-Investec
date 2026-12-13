using OrderRefund.Api.Domain;

namespace OrderRefund.Api.Services;

/// <summary>Evaluates refund eligibility and calculates the refund amount.</summary>
public sealed class RefundService(
    IOrderRepository orders,
    IRefundLedger ledger,
    TimeProvider timeProvider,
    ILogger<RefundService> logger) : IRefundService
{
    private static readonly TimeSpan RefundWindow = TimeSpan.FromDays(30);
    private const decimal RestockingFeeRate = 0.15m;

    public async Task<RefundDecision> ProcessAsync(
        RefundRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.OrderId))
            throw new ArgumentException("OrderId is required.", nameof(request));
        if (string.IsNullOrWhiteSpace(request.ItemId))
            throw new ArgumentException("ItemId is required.", nameof(request));
        if (request.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(request), "Quantity must be greater than zero.");
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            throw new ArgumentException("IdempotencyKey is required.", nameof(request));

        var item = await orders.GetItemAsync(request.OrderId, request.ItemId, cancellationToken)
            ?? throw new OrderNotFoundException(request.OrderId);

        if (request.Quantity > item.Quantity)
            throw new ArgumentOutOfRangeException(nameof(request), "Refund quantity exceeds purchased quantity.");
        if (item.IsDigital || item.IsFinalSale)
            throw new ItemNotRefundableException(item.ItemId);

        var elapsed = timeProvider.GetUtcNow() - item.DeliveredAtUtc.ToUniversalTime();
        if (elapsed > RefundWindow)
            throw new RefundWindowExpiredException(item.OrderId);

        if (ledger.Contains(request.IdempotencyKey))
            throw new DuplicateRefundException(request.IdempotencyKey);

        var feeRate = request.IsDefective ? 0m : RestockingFeeRate;
        var gross = item.UnitPrice * request.Quantity;
        var fee = CalculateFee(gross, feeRate);
        var refund = decimal.Round(gross - fee, 2, MidpointRounding.AwayFromZero);

        var decision = new RefundDecision(
            item.OrderId, item.ItemId, request.Quantity, gross, feeRate, fee, refund,
            request.IdempotencyKey, timeProvider.GetUtcNow());

        if (!ledger.TryAdd(request.IdempotencyKey, decision))
            throw new DuplicateRefundException(request.IdempotencyKey);

        logger.LogInformation(
            "Refund approved for Order {OrderId}, Item {ItemId}, FeeRate {FeeRate}, Amount {RefundAmount}",
            item.OrderId, item.ItemId, feeRate, refund);

        return decision;
    }

    public static decimal CalculateFee(decimal grossAmount, decimal feeRate) =>
        decimal.Round(grossAmount * feeRate, 2, MidpointRounding.AwayFromZero);
}
