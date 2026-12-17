# 04 — Lab: Build and Run the OrderRefund API

## Objective

Use GitHub Copilot to implement or refine the approved plan, then independently build, test and exercise the C# / .NET 8 application.

> The repository may already contain much of the starter implementation. First inspect the current code and test results. Do not regenerate working code merely to demonstrate code generation.

## Step 1 — Establish a clean baseline

Open a terminal at the repository root:

```bash
dotnet --info
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release
```

Record the SDK version, build result, test count and any warnings or failures. If the baseline fails, diagnose that before asking Copilot to add features.

## Step 2 — Ask Copilot to implement from the reviewed plan

Open Copilot Chat in Agent Mode. Provide context:

- `docs/spec.md`
- `docs/plan.md`
- relevant source files under `src/OrderRefund.Api/`
- relevant tests under `tests/OrderRefund.Tests/`

Paste:

```text
Implement the approved work in docs/plan.md against docs/spec.md.

Before editing:
1. Inspect the current working tree and relevant source files.
2. Identify which requirements are already implemented.
3. List the files you propose to change and why.

Implementation constraints:
- Target the existing .NET 8 solution and C# conventions.
- Keep business rules in the appropriate service/domain layer.
- Use decimal for currency calculations.
- Use MidpointRounding.AwayFromZero where specified.
- Use the injected TimeProvider for time-dependent behaviour.
- Propagate CancellationToken through asynchronous APIs.
- Return ProblemDetails for HTTP errors without stack traces or secrets.
- Preserve structured logs and do not log PII or credentials.
- Do not introduce a real payment provider, database or production deployment.
- Do not weaken or remove an acceptance criterion to make tests pass.

Work in small, reviewable changes. Add or update tests mapped to FR/AC.
After each logical change, explain the code and tests changed.
Do not commit or push.
```

## Step 3 — Review the generated diff

Use Source Control in VS Code to inspect every modified file. For each change, ask:

- Does it implement a confirmed requirement?
- Does it preserve the existing architecture?
- Are error cases handled?
- Is cancellation propagated?
- Is sensitive data excluded from logs?
- Are tests checking exact behaviour rather than merely checking for non-null values?

Reject unrelated changes and any change that alters business policy without approval.

## Step 4 — Build and test

Run from the repository root:

```bash
dotnet format OrderRefund.Api.sln --verify-no-changes
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release --no-build
```

If formatting reports differences, inspect them before applying formatting. Do not treat a formatting failure as a business-logic failure.

## Step 5 — Run the API

```bash
dotnet run --project src/OrderRefund.Api
```

Use the URL printed by ASP.NET Core. The starter normally uses port 5000 for the interactive portal/API in this repository; if the terminal prints a different URL, use the printed URL.

Open another terminal or use the VS Code REST Client extension. Open `samples/OrderRefund.http` and send the requests.

## Step 6 — Verify the health endpoint

```bash
curl -i http://localhost:5000/health
```

Expected: HTTP 200 with a healthy response. Adjust the port if the application printed a different one.

## Step 7 — Verify the refund endpoint

Standard non-defective refund:

```bash
curl -i -X POST http://localhost:5000/api/refunds \
  -H "Content-Type: application/json" \
  -d '{"orderId":"ORD-1001","itemId":"ITEM-1","quantity":1,"isDefective":false,"idempotencyKey":"day1-standard-001"}'
```

Expected: HTTP 200. For a $100 eligible item, gross amount is $100, restocking fee is $15 and refund amount is $85.

Defective refund:

```bash
curl -i -X POST http://localhost:5000/api/refunds \
  -H "Content-Type: application/json" \
  -d '{"orderId":"ORD-1001","itemId":"ITEM-1","quantity":1,"isDefective":true,"idempotencyKey":"day1-defective-001"}'
```

Expected: HTTP 200 and zero restocking fee.

Negative cases are listed in `samples/OrderRefund.http`. Confirm the actual HTTP status and ProblemDetails response. Use a new idempotency key for each independent successful request.

## Step 8 — Inspect the implementation

Open `src/OrderRefund.Api/Services/RefundService.cs` and explain:

- where input validation occurs;
- how order/item lookup works;
- how the refund window is calculated;
- how exclusions are applied;
- how fee and refund amounts are calculated;
- how duplicate idempotency keys are detected;
- how the decision is logged.

Open `src/OrderRefund.Api/Services/RefundExceptionHandler.cs` and explain how exceptions become HTTP error responses.

## Important training limitations

The starter uses in-memory order data and an in-memory refund ledger. Data resets when the process restarts. There is no payment-provider call. It is a teaching application for engineering design and testing, not a production payment system.

## Expected deliverables

- Reviewed code changes.
- Successful warning-free Release build.
- Passing test suite.
- Health endpoint response.
- Standard and defective refund responses.
- Review notes for any limitations or unresolved issues.
