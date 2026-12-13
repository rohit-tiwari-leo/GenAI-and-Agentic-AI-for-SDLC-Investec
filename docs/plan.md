# Implementation Plan

## Current starter implementation
- `Domain/RefundContracts.cs`: request, decision, and order item contracts.
- `Domain/RefundExceptions.cs`: domain failures mapped to HTTP.
- `Services/IOrderRepository.cs`: order/item lookup abstraction and in-memory seed data.
- `Services/IRefundLedger.cs`: idempotency abstraction and in-memory implementation.
- `Services/RefundService.cs`: eligibility, exclusions, fee, rounding, idempotency, and structured logging.
- `Services/RefundExceptionHandler.cs`: RFC 7807 mapping.
- `Program.cs`: DI, exception handling, health endpoint, and POST endpoint.
- `tests/OrderRefund.Tests`: domain and HTTP contract tests.

## Agent/evaluation projects
- `OrderRefund.Agent`: bounded local read-only repository tools and diagnostic report.
- `OrderRefund.AgentEval`: deterministic fixture/policy validation. Live-model evaluation is an optional extension.

## Planned change protocol
1. Update `docs/spec.md` first.
2. Add acceptance criteria and traceability rows.
3. Add tests and confirm the new test fails if testing an existing defect.
4. Implement the smallest change.
5. Run Release build with warnings as errors and the full test suite.
6. Update labs/evaluation fixtures if behavior or tool contracts changed.
7. Require independent review and human approval before merge/deploy.
