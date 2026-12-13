# Day 1 Lab — Requirements, Specification, Plan, and API

## Objective
Turn a business requirement into a testable specification and implement the initial .NET API using Copilot.

## Starting point
Clone the repository and run:

```bash
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release -warnaserror
```

## Part A — Interrogate the requirement
1. Open `docs/requirements.md`.
2. In Copilot Chat, invoke `/grill-me` and attach `docs/requirements.md`.
3. Answer questions about the exact UTC boundary, exclusions, defective-item fee, partial quantity, rounding, idempotency, and error contract.
4. Ask Copilot to propose changes to `docs/spec.md`; inspect and approve them.
5. Do not edit C# yet.

Expected artifacts: reviewed `docs/spec.md` and acceptance criteria.

## Part B — Plan
1. Invoke `/plan-implementation`.
2. Ask Copilot to inspect the repository and update `docs/plan.md`.
3. Review interfaces, file ownership, DI, exceptions, and tests.
4. Confirm that the plan follows the existing architecture.

## Part C — Implement
1. Invoke `/implement-from-plan`.
2. Inspect every changed file.
3. Verify that the implementation uses `decimal`, `TimeProvider`, `CancellationToken`, and ProblemDetails.
4. Run:

```bash
dotnet build OrderRefund.Api.sln --configuration Release -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release
dotnet run --project src/OrderRefund.Api
```

## API verification
Use `samples/OrderRefund.http`. Verify:
- standard item -> 200, 15% fee;
- defective item -> 200, zero fee;
- digital/final-sale -> 422;
- invalid quantity -> 400;
- unknown order/item -> 404;
- duplicate idempotency key -> 409.

## Deliverables
- Approved `docs/spec.md`
- `docs/plan.md`
- Working API
- Build/test output
- Commit: `feat: day1 refund service`

## Instructor checkpoint
Ask a participant to explain why exactly 30 days passes but 30 days plus one second fails.
