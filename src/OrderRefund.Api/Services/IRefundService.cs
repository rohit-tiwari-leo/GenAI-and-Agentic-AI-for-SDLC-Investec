using OrderRefund.Api.Domain;

namespace OrderRefund.Api.Services;

public interface IRefundService
{
    Task<RefundDecision> ProcessAsync(RefundRequest request, CancellationToken cancellationToken);
}
