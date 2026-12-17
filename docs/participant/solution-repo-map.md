# Participant Guide — Where Things Happen in the Solution Repository

This guide is a map of the `OrderRefund.Api` training repository. It explains where to look when you want to understand a requirement, follow it into the code, run the app, inspect the agent, or review automated evidence.

> **Training boundary:** The repository uses seeded sample orders and an in-memory refund ledger. It does not connect to a payment provider or issue real refunds. Never add customer data, credentials, production logs, or secrets to this training repository.

## 1. Start with the repository root

The root `README.md` is the entry point. It explains prerequisites, first run commands, the four-day learning progression, configuration, and safety boundaries. Start there if you are new to the project.

The root solution file is `OrderRefund.Api.sln`. It groups the .NET projects so restore, build, and test can be run consistently from the repository root.

```text
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release --no-build
dotnet run --project src/OrderRefund.Api
```

The web portal prints its local URL when it starts. The README describes the default portal and API ports; use the actual URL printed by the running application if it differs.

## 2. Repository map

| Path | What it contains | Why a participant opens it |
|---|---|---|
| `src/OrderRefund.Api/` | ASP.NET Core API, refund domain logic, and Blazor Interactive Server operations portal. | Follow the request from the HTTP endpoint or UI into the service. |
| `src/OrderRefund.Api/Program.cs` | Dependency injection, middleware, health check, API route, and Razor component registration. | See how the application is assembled and which endpoints are exposed. |
| `src/OrderRefund.Api/Domain/` | Request/decision contracts, order/item data structures, and domain exceptions. | Understand the vocabulary and rules the service operates on. |
| `src/OrderRefund.Api/Services/` | Repository and ledger abstractions/implementations, refund service, and exception handling. | Find eligibility, fee calculation, idempotency, logging, and error mapping. |
| `src/OrderRefund.Api/Components/` | Blazor components for the interactive operations portal. | See the browser UI and how it presents sample operations. |
| `src/OrderRefund.Agent/` | Local, bounded SDLC agent demonstration with deterministic tools and optional Foundry adapter configuration. | Learn how an agent can inspect repository evidence and produce a diagnostic report. |
| `src/OrderRefund.AgentEval/` | Evaluation runner for the agent. | See how repeatable evaluation input and scoring are executed. |
| `tests/OrderRefund.Tests/` | xUnit unit and API contract tests. | Confirm business rules and HTTP behavior with deterministic tests. |
| `docs/requirements.md` | Business requirements and explicit in-scope/out-of-scope behavior. | Begin a change by understanding what the product should do. |
| `docs/spec.md` | Technical specification, endpoint contract, and functional requirements. | Trace requirements into a concrete API behavior. |
| `docs/plan.md` | Implementation plan, project responsibilities, and planned change protocol. | Understand intended code boundaries and the sequence for changing behavior. |
| `docs/labs/` | Detailed instructor and participant lab guides. | Follow the hands-on learning activities. |
| `docs/FOUNDRY-SETUP.md` | Optional Foundry exercise setup and identity/configuration notes. | Configure the cloud-backed Day 3 extension; the core local lab does not require it. |
| `eval/` | Golden evaluation scenarios and scorecard contract. | Inspect the expected inputs and scoring rules used by evaluation exercises. |
| `samples/` | HTTP requests and incident evidence. | Try API requests and investigate prepared examples. |
| `scripts/` | Cross-platform helper scripts. | Reuse repeatable setup or verification commands. |
| `.github/` | Copilot instructions, reusable prompts, agent role files, and GitHub Actions workflows. | Understand repository-specific Copilot guidance and automation. |
| `patches/` | Intentional Day 2 defect patch. | Reproduce and repair a controlled defect as part of the lab. |

Some directories have more detailed files inside them; use VS Code Explorer or `rg --files` from the repository root to discover the current contents.

## 3. Follow one request through the application

The sample refund endpoint is `POST /api/refunds`. The general path is:

```text
HTTP request or Blazor interaction
        ↓
Program.cs registers endpoint and dependencies
        ↓
RefundService validates eligibility and calculates decision
        ↓
Order repository supplies seeded order/item data
        ↓
Refund ledger checks duplicate/idempotency key
        ↓
RefundDecision or machine-readable ProblemDetails response
```

Open `src/OrderRefund.Api/Program.cs` first. Find the `/api/refunds` route and note that it delegates the decision to `IRefundService`. Then open the refund service implementation under `src/OrderRefund.Api/Services/`. The service contains the business decisions; the endpoint should remain a thin HTTP adapter.

For the browser experience, run the API and visit `/`. The Blazor portal is an interactive view over the same sample service. UI presentation does not replace server-side validation: requests must still pass the domain/service rules.

## 4. Follow a requirement into code and tests

Use these files together when changing behavior:

1. **`docs/requirements.md`** — business statement, rules, and exclusions.
2. **`docs/spec.md`** — API contract, status codes, and functional requirements.
3. **`docs/plan.md`** — proposed implementation boundaries and planned change sequence.
4. **`src/OrderRefund.Api/`** — implementation.
5. **`tests/OrderRefund.Tests/`** — executable examples and regression protection.
6. **`eval/` and `src/OrderRefund.AgentEval/`** — agent/evaluation behavior, where relevant.

For example, the business requirements say the return window is exactly 30 × 24 hours from `DeliveredAtUtc`, using UTC. The technical specification maps that behavior to an API contract. The service implements the rule and tests exercise the boundary. When changing the rule, update the requirement/specification, tests, implementation, and traceability together instead of editing code alone.

## 5. Where the agent fits

`src/OrderRefund.Agent/` is a separate learning component. It demonstrates a bounded, read-only tool loop: the agent can inspect approved repository evidence and produce a diagnostic report. Its local path is deterministic so the lab can run without Foundry credentials or model quota. Foundry connectivity is an optional extension documented in `docs/FOUNDRY-SETUP.md`.

The agent is not the refund service and does not make a real refund decision. It does not autonomously edit files, push branches, create pull requests, or deploy. Treat its report as analysis to review, not as an instruction to apply changes.

`src/OrderRefund.AgentEval/` and `eval/` support evaluation. The evaluation runner supplies known cases and checks the result against a scorecard. Evaluation helps detect regressions in selected scenarios; it does not prove that every possible input is safe or correct.

## 6. What the tests and local data prove

`tests/OrderRefund.Tests/` contains automated checks for domain behavior and API contracts. A passing test suite means those tests passed for the code and environment used in that run. It does not prove correctness for every case, production readiness, or behavior against a real payment system.

The API uses seeded in-memory orders and an in-memory refund ledger. This makes the lab predictable, but data resets when the process restarts. The implementation intentionally excludes payment-provider integration, persistent database/distributed transactions, and customer authentication/authorization. Those exclusions are listed in the requirements and README.

## 7. GitHub automation and Copilot files

The `.github/` directory contains repository guidance and automation. Read instructions in context: Copilot prompts and agent-role files guide development exercises, while workflow files define automation that GitHub Actions can actually execute. A prompt file is not itself an executed pipeline.

If you inspect a workflow, check its trigger, jobs, permissions, and referenced secrets before concluding what it does. The README describes branch protection and GitHub Environments as setup considerations; do not assume they are already configured for every participant.

## 8. Useful VS Code navigation

1. Open the repository folder in VS Code.
2. Select **Explorer** in the Activity Bar to browse the paths in the repository map.
3. Use **Ctrl+P** and type a filename such as `RefundService.cs`, `Program.cs`, `requirements.md`, or `eval.yaml` to open it quickly.
4. Use **Ctrl+Shift+F** to search for a route, requirement ID, domain rule, or class name across the repository.
5. Open **Terminal → New Terminal** to run commands from the repository root.
6. Use **Run and Debug** or the terminal output to inspect the local application; use the browser’s network view only when you need to inspect an HTTP exchange.

A useful search from a terminal is:

```bash
rg --files
rg "FR-1|api/refunds|RefundService|idempotency" src tests docs eval
```

## 9. Recommended participant reading order

1. Root `README.md` — project setup and safety boundaries.
2. `docs/requirements.md` — what behavior is expected.
3. `docs/spec.md` — how behavior is exposed over HTTP.
4. `docs/plan.md` — where responsibilities live.
5. `src/OrderRefund.Api/Program.cs` — application composition and endpoint.
6. Refund domain and service files under `src/OrderRefund.Api/` — actual rules.
7. Matching files under `tests/OrderRefund.Tests/` — executable evidence.
8. `src/OrderRefund.Agent/` and `src/OrderRefund.AgentEval/` — agent workflow and evaluation.
9. `docs/labs/` — the hands-on activities for the relevant day.

## 10. Key takeaway

The repository separates **what the system should do** (`docs/`), **how the API is assembled** (`Program.cs`), **where business rules are implemented** (domain/services), **how behavior is checked** (`tests/` and `eval/`), and **how agent-assisted analysis is demonstrated** (`src/OrderRefund.Agent/`). Following these boundaries makes it easier to review a change, find its evidence, and explain what has—and has not—been verified.
