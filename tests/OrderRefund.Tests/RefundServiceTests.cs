using Microsoft.Extensions.Logging.Abstractions;
using OrderRefund.Api.Domain;
using OrderRefund.Api.Services;

namespace OrderRefund.Tests;

public sealed class RefundServiceTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-03-31T12:00:00Z");

    [Fact]
    public async Task ProcessAsync_StandardItemWithinWindow_Applies15PercentFee()
    {
        var (sut, _) = Create(Now.AddDays(-10), 100m, 5);
        var result = await sut.ProcessAsync(Request(), default);
        Assert.Equal(100m, result.GrossAmount);
        Assert.Equal(0.15m, result.FeeRate);
        Assert.Equal(15m, result.FeeAmount);
        Assert.Equal(85m, result.RefundAmount);
    }

    [Fact]
    public async Task ProcessAsync_DefectiveItem_ChargesNoFee()
    {
        var (sut, _) = Create(Now.AddDays(-10), 100m, 5);
        var result = await sut.ProcessAsync(Request(isDefective: true), default);
        Assert.Equal(0m, result.FeeRate);
        Assert.Equal(100m, result.RefundAmount);
    }

    [Theory]
    [InlineData(29, 23, 59, 59, true)]
    [InlineData(30, 0, 0, 0, true)]
    [InlineData(30, 0, 0, 1, false)]
    public async Task ProcessAsync_EnforcesExactThirtyDayBoundary(
        int days, int hours, int minutes, int seconds, bool expectedEligible)
    {
        var delivered = Now.AddDays(-days).AddHours(-hours).AddMinutes(-minutes).AddSeconds(-seconds);
        var (sut, _) = Create(delivered, 100m, 5);
        if (expectedEligible)
        {
            var result = await sut.ProcessAsync(Request(), default);
            Assert.Equal(85m, result.RefundAmount);
        }
        else
        {
            await Assert.ThrowsAsync<RefundWindowExpiredException>(() =>
                sut.ProcessAsync(Request(), default));
        }
    }

    [Fact]
    public async Task ProcessAsync_DigitalItem_IsRejected()
    {
        var (sut, _) = Create(Now.AddDays(-1), 100m, 1, isDigital: true);
        await Assert.ThrowsAsync<ItemNotRefundableException>(() => sut.ProcessAsync(Request(), default));
    }

    [Fact]
    public async Task ProcessAsync_FinalSaleItem_IsRejected()
    {
        var (sut, _) = Create(Now.AddDays(-1), 100m, 1, isFinalSale: true);
        await Assert.ThrowsAsync<ItemNotRefundableException>(() => sut.ProcessAsync(Request(), default));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ProcessAsync_NonPositiveQuantity_Throws(int quantity)
    {
        var (sut, _) = Create(Now.AddDays(-1), 100m, 5);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            sut.ProcessAsync(Request(quantity: quantity), default));
    }

    [Fact]
    public async Task ProcessAsync_UnknownOrder_ThrowsNotFound()
    {
        var (sut, _) = Create(Now.AddDays(-1), 100m, 5);
        await Assert.ThrowsAsync<OrderNotFoundException>(() =>
            sut.ProcessAsync(Request(orderId: "UNKNOWN"), default));
    }

    [Fact]
    public async Task ProcessAsync_QuantityAbovePurchased_Throws()
    {
        var (sut, _) = Create(Now.AddDays(-1), 100m, 2);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            sut.ProcessAsync(Request(quantity: 3), default));
    }

    [Fact]
    public async Task ProcessAsync_ReusedIdempotencyKey_ThrowsDuplicate()
    {
        var (sut, _) = Create(Now.AddDays(-1), 100m, 5);
        await sut.ProcessAsync(Request(), default);
        await Assert.ThrowsAsync<DuplicateRefundException>(() => sut.ProcessAsync(Request(), default));
    }

    [Theory]
    [InlineData(10.10, 0.15, 1.52)]
    [InlineData(100.00, 0.15, 15.00)]
    [InlineData(49.99, 0.00, 0.00)]
    public void CalculateFee_UsesAwayFromZero(decimal gross, decimal rate, decimal expected)
    {
        Assert.Equal(expected, RefundService.CalculateFee(gross, rate));
    }

    private static (RefundService Service, InMemoryRefundLedger Ledger) Create(
        DateTimeOffset deliveredAt,
        decimal unitPrice,
        int quantity,
        bool isDigital = false,
        bool isFinalSale = false)
    {
        var item = new OrderItem("ORD-1", "ITEM-1", unitPrice, quantity, deliveredAt,
            isDigital, isFinalSale);
        var repo = new StubOrderRepository(item);
        var ledger = new InMemoryRefundLedger();
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(Now);
        return (new RefundService(repo, ledger, clock, NullLogger<RefundService>.Instance), ledger);
    }

    private static RefundRequest Request(
        string orderId = "ORD-1",
        int quantity = 1,
        bool isDefective = false) =>
        new(orderId, "ITEM-1", quantity, isDefective, "idem-001");

    private sealed class StubOrderRepository(OrderItem item) : IOrderRepository
    {
        public Task<OrderItem?> GetItemAsync(string orderId, string itemId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<OrderItem?>(
                item.OrderId == orderId && item.ItemId == itemId ? item : null);
        }
    }
}
