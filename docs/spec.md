# Technical Specification — OrderRefund.Api

## API
`POST /api/refunds`

Request:
```json
{
  "orderId": "ORD-1001",
  "itemId": "ITEM-1",
  "quantity": 1,
  "isDefective": false,
  "idempotencyKey": "unique-request-key"
}
```

Success: HTTP 200 with `RefundDecision`.

Errors: RFC 7807 ProblemDetails.

| Condition | Status | Title |
|---|---:|---|
| Missing/invalid fields or invalid quantity | 400 | Invalid refund request |
| Order/item not found | 404 | Order not found |
| Reused idempotency key | 409 | Duplicate refund |
| Digital/final-sale item | 422 | Item is not refundable |
| More than 30 x 24 hours since delivery | 422 | Refund window expired |
| Unexpected server error | 500 | An unexpected error occurred |

## Functional requirements
- **FR-1 Eligibility:** Use elapsed UTC time from `DeliveredAtUtc`. Exactly 30 days is eligible; any duration greater than 30 days is expired.
- **FR-2 Exclusions:** Digital and final-sale items are not refundable.
- **FR-3 Fee:** Apply 15% to non-defective items; apply 0% to defective items.
- **FR-4 Quantity:** Quantity must be positive and no greater than purchased quantity.
- **FR-5 Rounding:** Use `decimal`; round currency to two places using `MidpointRounding.AwayFromZero`.
- **FR-6 Idempotency:** Reject a previously processed idempotency key.
- **FR-7 Lookup:** Reject unknown order/item references.
- **FR-8 Audit:** Log OrderId, ItemId, FeeRate, and RefundAmount as structured fields. Do not log PII or credentials.

## Non-functional requirements
- **NFR-1:** Propagate `CancellationToken` through asynchronous operations.
- **NFR-2:** Use injected `TimeProvider` for deterministic time behavior.
- **NFR-3:** Return ProblemDetails without stack traces or internal secrets.
- **NFR-4:** Build with nullable enabled and zero warnings (`-warnaserror`).
- **NFR-5:** Keep tool permissions bounded; production mutation requires human approval.

## Acceptance criteria
- **AC-1 Happy path:** A standard $100 item within the window returns gross $100, fee rate 0.15, fee $15, refund $85.
- **AC-2 Defective:** A defective $100 item within the window returns fee rate 0 and refund $100.
- **AC-3 Exact boundary:** Exactly 30 days is eligible; 30 days plus one second is rejected.
- **AC-4 Exclusions:** Digital and final-sale items return 422.
- **AC-5 Invalid quantity:** Quantity 0, negative, or greater than purchased quantity is rejected.
- **AC-6 Not found:** Unknown order/item returns 404.
- **AC-7 Idempotency:** Reusing the same key returns 409.
- **AC-8 Rounding:** $10.10 × 15% fee = $1.52 using midpoint-away-from-zero rounding.
- **AC-9 Error contract:** Rejections use ProblemDetails and do not expose stack traces.
- **AC-10 Audit:** Successful processing emits structured fields without PII.

## VIP capstone extension
Add a VIP customer flag to the request/order model and extend the eligibility window to 45 days for VIP customers only. Preserve the standard 30-day window for all other customers. Add FR/ACs, implementation, tests for both sides of the boundary, and traceability before considering the change complete.
