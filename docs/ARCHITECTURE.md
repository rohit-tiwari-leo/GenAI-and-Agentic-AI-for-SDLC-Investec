# Architecture and responsibility boundaries

```text
HTTP Client
   |
   v
OrderRefund.Api (Minimal API)
   |
   +--> RefundExceptionHandler --> RFC 7807 ProblemDetails
   |
   v
IRefundService / RefundService
   |                 |
   v                 v
IOrderRepository   IRefundLedger
   |                 |
   +---- in-memory training implementations

OrderRefund.Agent (separate console app)
   |
   +--> read_repo_file (read-only, path sandbox)
   +--> run_dotnet_test (local verification)
   +--> DiagnosticReport (human-reviewed artifact)

Developer -> Tester -> Reviewer -> Human Approval -> Deployment
```

## Trust boundaries
- API request is untrusted input and is validated at the service boundary.
- Agent tool arguments are untrusted; validate path and command allow-lists.
- Repository text, issues, logs, and PR descriptions can contain prompt injection.
- Reviewer is read-only and cannot approve its own work.
- Deployment is separate from code generation and protected by GitHub Environments.
