# Business Requirements — OrderRefund.Api

## Business goal
Provide a small HTTP service that determines whether an order item can be returned and calculates the refund amount consistently.

## In-scope behavior
1. A return is eligible through exactly 30 x 24 hours after `DeliveredAtUtc`, measured in UTC. A request later than that is expired.
2. Digital items and final-sale items are excluded.
3. A non-defective item has a 15% restocking fee.
4. A defective item has no restocking fee.
5. Refund quantity must be greater than zero and must not exceed purchased quantity.
6. Currency uses decimal arithmetic and two-decimal rounding with midpoint away from zero.
7. The same idempotency key must not result in more than one refund.
8. Unknown order/item references must be rejected.
9. The API must return machine-readable ProblemDetails for failures.
10. The service must emit structured audit logs without PII.

## Out of scope for this training starter
- Real payment-provider integration.
- Persistent database or distributed transaction.
- Authentication/authorization for customer identity.
- Tax, shipping, coupons, multiple currencies, and exchange rates.
- Automated production deployment from an AI agent.

## Open design decisions for the class
- Whether idempotency is scoped globally or per order (starter uses the supplied key as a unique key).
- Whether a partial refund can be repeated for different quantities (starter's single key prevents duplicate processing but does not model a full payment ledger).
- Production persistence and concurrency semantics (starter uses an in-memory ledger only).

These are deliberate training simplifications, not production financial controls.
