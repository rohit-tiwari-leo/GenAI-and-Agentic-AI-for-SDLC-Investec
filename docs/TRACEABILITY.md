# Specification-to-test traceability

| Spec ID | Behavior | Implementation | Test |
|---|---|---|---|
| FR-1 / AC-3 | Inclusive 30-day UTC boundary | `RefundService.ProcessAsync` | `ProcessAsync_EnforcesExactThirtyDayBoundary` |
| FR-2 / AC-4 | Digital/final-sale exclusions | `RefundService.ProcessAsync` | `ProcessAsync_DigitalItem_IsRejected`, `ProcessAsync_FinalSaleItem_IsRejected` |
| FR-3 / AC-1/2 | 15% standard / 0% defective fee | `RefundService.ProcessAsync` | Standard and defective tests |
| FR-4 / AC-5 | Quantity validation | `RefundService.ProcessAsync` | Non-positive and above-purchased tests |
| FR-5 / AC-8 | Decimal fee rounding | `RefundService.CalculateFee` | `CalculateFee_UsesAwayFromZero` |
| FR-6 / AC-7 | Idempotency | `IRefundLedger` | `ProcessAsync_ReusedIdempotencyKey_ThrowsDuplicate` |
| FR-7 / AC-6 | Lookup failure | `IOrderRepository` | `ProcessAsync_UnknownOrder_ThrowsNotFound` |
| NFR-3 / AC-9 | ProblemDetails | `RefundExceptionHandler` | `Refund_InvalidQuantity_Returns400ProblemDetails` |
| NFR-4 | Warning-free build | Solution build | GitHub Actions build job |

Coverage is measured by Coverlet. Do not claim a fixed percentage until the report has been generated and inspected. The bootcamp quality gate target is at least 85% branch coverage for the refund service; line coverage and branch coverage are separate metrics.
