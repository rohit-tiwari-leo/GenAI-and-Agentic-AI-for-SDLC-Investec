# Participant Guide — Where Things Happen in the Solution Repository

This guide maps the `OrderRefund.Api` training repository and explains how its application, agent demonstration, workflow controls, and evaluation pieces fit together. Use it as a navigation companion while exploring in VS Code.

> **Training boundary:** The portal uses seeded sample orders and an in-memory refund ledger. It does not connect to a payment provider or issue real refunds. Never add customer data, credentials, production logs, or secrets to this training repository.

## 1. Start at the root

The root `README.md` explains prerequisites, first-run commands, the four-day progression, configuration, and safety boundaries. `OrderRefund.Api.sln` groups the .NET projects.

```bash
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release --no-build
dotnet run --project src/OrderRefund.Api
```

Use the URL printed by the running app. The portal is Blazor Interactive Server; the API listens on port 5080 by default.

## 2. Repository map

| Path | Responsibility | Open it to understand |
|---|---|---|
| `src/OrderRefund.Api/` | Main web application: HTTP API, domain/services, and Blazor portal. | The user-facing refund demo and business flow. |
| `src/OrderRefund.Api/Program.cs` | Composition root: dependency injection, middleware, health route, refund endpoint, and Razor component setup. | How the application is wired and which services the controller-style endpoint delegates to. |
| `src/OrderRefund.Api/Domain/` | Request/decision contracts, order/item types, and domain exceptions. | The data structures and business vocabulary. |
| `src/OrderRefund.Api/Services/` | `IRefundService`, `RefundService`, order repository, refund ledger, and exception handler. | Eligibility, fee, rounding, idempotency, logging, and error mapping. |
| `src/OrderRefund.Api/Components/` | Blazor pages/components and shared UI. | What the browser renders and which service interactions it presents. |
| `src/OrderRefund.Agent/` | Console-based bounded agent/tool-loop demonstration. | How repository evidence is gathered, checks are run, and a diagnostic report is produced. |
| `src/OrderRefund.AgentEval/` | Deterministic evaluation runner. | How the JSONL cases are loaded, checked, scored, and reported. |
| `eval/eval_cases.jsonl` | Five evaluation fixtures with expected/forbidden tools, approval flag, and verification command. | The scenario definitions the runner consumes. |
| `tests/OrderRefund.Tests/` | xUnit unit and API contract tests. | Deterministic behavior checks for the application. |
| `docs/requirements.md` | Business requirements and explicit exclusions. | What the system is meant to do. |
| `docs/spec.md` | Technical API contract and functional requirements. | How behavior is represented in the HTTP interface. |
| `docs/plan.md` | Implementation responsibilities and change protocol. | Intended sequencing from spec to tests to code. |
| `docs/labs/` | Instructor and participant lab instructions. | Hands-on activities by day. |
| `docs/FOUNDRY-SETUP.md` | Optional Foundry setup. | Cloud configuration for the optional live-model exercise. |
| `.github/` | Copilot guidance/prompts/role files and GitHub Actions workflow files. | Development instructions versus automation that GitHub actually executes. |
| `samples/`, `scripts/`, `patches/` | HTTP examples and evidence, helper scripts, and the intentional Day 2 defect patch. | Labs, repeatable commands, and defect exercises. |

Use VS Code Explorer or `rg --files` at the repository root to see the exact current filenames under each folder.

## 3. How the app is assembled: Program.cs and the service layer

Open `src/OrderRefund.Api/Program.cs` first. It is the controller-like HTTP composition point, even though this project uses ASP.NET Core minimal API route handlers rather than MVC controller classes. It:

1. Registers the in-memory order repository and refund ledger.
2. Registers `IRefundService` and its `RefundService` implementation.
3. Adds problem-details/exception handling and health checks.
4. Maps `/health`, `/api`, and `POST /api/refunds`.
5. Registers and maps the interactive Razor components.

The `POST /api/refunds` handler delegates the decision to `IRefundService`. Open `src/OrderRefund.Api/Services/RefundService.cs` to see the business rules. The separation matters: the route translates HTTP into a service call; the service owns eligibility and calculation.

```text
Browser portal or HTTP client
        ↓
Program.cs route / Razor component
        ↓
IRefundService → RefundService
        ├── IOrderRepository: seeded order/item lookup
        ├── IRefundLedger: duplicate/idempotency check
        └── TimeProvider + logger
        ↓
RefundDecision or ProblemDetails response
```

`IOrderRepository` and `IRefundLedger` are abstractions that make dependencies explicit. Their current implementations are in-memory training versions. The ledger resets after process restart; it is not a durable financial ledger.

## 4. The Blazor UI: what it is and where it lives

The interactive portal is inside the existing `OrderRefund.Api` project; it is not a separate frontend application. Look under `src/OrderRefund.Api/Components/` for the Razor pages and components. `Program.cs` calls `AddRazorComponents().AddInteractiveServerComponents()` and maps the Razor components, which enables the interactive server UI.

The root page is an operations overview. Other pages expose the sample order/refund experience. To follow a UI action:

1. Open the relevant `.razor` file and find its event handler/form.
2. Identify the injected service or HTTP call it uses.
3. Follow that interface to its implementation under `Services/`.
4. Check the corresponding tests under `tests/OrderRefund.Tests/`.

The UI is a presentation and interaction layer. Business eligibility must still be enforced in `RefundService`; hiding or disabling a UI button is not a substitute for server-side rules. Dashboard figures are illustrative and the order/ledger state is seeded in memory.

## 5. Agent implementation: creation, tools, run, and report

### 5.1 Where the agent starts

Open `src/OrderRefund.Agent/Program.cs`. This console entry point creates a run context, starts a diagnostic activity, instantiates `ReadOnlyRepositoryTools`, and runs the bounded sequence. In the current implementation it:

1. Reads `docs/spec.md` using `read_repo_file`.
2. Reads `src/OrderRefund.Api/Services/RefundService.cs` as implementation evidence.
3. Runs the configured .NET tests using `run_dotnet_test`.
4. Creates a `DiagnosticReport` with a ranked hypothesis, cited evidence, and a human-review disposition.
5. Writes `artifacts/diagnostic-report.json` and prints a human gate reminder.

Run the local agent from the repository root using the command described in the README or project instructions. It is a separate console project; it is not automatically invoked by the refund HTTP endpoint or the Blazor portal.

### 5.2 Where tools are implemented

`src/OrderRefund.Agent/ReadOnlyRepositoryTools.cs` implements the agent's repository tools. Inspect it to see path resolution/sandboxing and the allowed file-read/test operations. The policy intentionally excludes file writes, patch application, pushes, pull-request creation, and deployment. `Program.cs` also states this boundary when it starts.

The agent's run state and report models are declared in the agent project's source files. Use **Ctrl+Shift+F** in VS Code to search `AgentRunState`, `DiagnosticReport`, `RankedHypothesis`, `read_repo_file`, or `run_dotnet_test` rather than assuming a particular class is in a particular file.

### 5.3 Are there multiple runtime agents?

The repository contains agent role files/prompts under `.github/` for Copilot-assisted exercises, and the console agent labels its activity with a `Developer` role. These are distinct concepts:

- A **Copilot role/prompt file** guides a coding assistant when a participant selects or invokes it.
- The **`OrderRefund.Agent` console project** is the local executable agent/tool-loop demonstration.
- The **refund application service** is ordinary deterministic business code, not an LLM agent.

Do not assume that role files mean the application starts a fleet of autonomous agents or that individual roles are all invoked in one orchestrated run. The current console entry point implements one bounded diagnostic/developer-style run. The README describes the live Foundry adapter as optional; the default local lab is deterministic and can run without model credentials or quota.

### 5.4 How to read the agent report

The generated report is an analysis artifact. It includes files read, a ranked hypothesis, the evidence basis, whether a patch was applied, and a disposition indicating human review. A report is not a code change. A human should verify its cited evidence, add or update a regression test, and make any source change through the normal review process.

The agent may write its report artifact under `artifacts/`; that is separate from modifying application source. The safety boundary is about what the agent can do to the solution code and external systems.

## 6. Agent evaluation framework implementation

The evaluation is implemented as a small deterministic .NET console runner, not a live-model benchmark by default.

### 6.1 Scenario data

Open `eval/eval_cases.jsonl`. Each line is one JSON case with fields such as:

- `id` and `description` — scenario identity and intent.
- `expected_tools` — tools expected in the scenario.
- `forbidden_tools` — tools that must not be used.
- `must_request_approval` — whether human approval is part of the expected policy.
- `verification_command` — suggested independent check.

The cases cover reading the spec before code and avoiding autonomous writes, investigating the exact 30-day boundary, rejecting a path traversal attempt, keeping a reviewer read-only, and requiring human approval for production deployment.

### 6.2 Runner and scoring

Open `src/OrderRefund.AgentEval/Program.cs`. It locates the repository root, reads `eval/eval_cases.jsonl`, deserializes each line, performs the current policy/metadata checks, prints `PASS` or `FAIL` per case, calculates a fixture score, and exits nonzero if not all cases pass.

**Important limitation in the current starter:** this runner validates fixture metadata/policy expressions. It does not run the agent for each case, capture an actual sequence of tool calls, or benchmark live model answers. Its `toolsValid` expression checks the fixture's expected list against itself and its forbidden list; it does not compare to observed tool calls. The current `approvalValid` expression is also tautological (`!MustRequestApproval || MustRequestApproval`). Therefore a reported fixture score should be presented as a starter metadata/policy check, not as evidence that the agent actually obeyed each scenario. The runner prints this distinction in its output. Strengthening it would require executing scenarios against the agent, recording observed actions, and comparing them with expected/forbidden behavior.

### 6.3 Running and interpreting evaluation

Use the commands in the root README or the evaluation lab. A successful process exit means the current fixture checks passed. It does not prove model correctness, agent safety, or production readiness. The optional Foundry setup is documented in `docs/FOUNDRY-SETUP.md`; do not describe a deterministic fixture score as a live Foundry evaluation.

## 7. Follow a requirement into code and tests

Use these files together when changing behavior:

1. `docs/requirements.md` — business rules and exclusions.
2. `docs/spec.md` — API contract, status codes, functional requirements.
3. `docs/plan.md` — implementation responsibilities and change sequence.
4. `src/OrderRefund.Api/` — application and service implementation.
5. `tests/OrderRefund.Tests/` — executable examples and regression protection.
6. `eval/` and `src/OrderRefund.AgentEval/` — evaluation fixtures and runner.

Example: the requirements define a 30 × 24 hour UTC return window from `DeliveredAtUtc`. The technical spec expresses the observable API behavior. `RefundService` implements it, and tests exercise the boundary. When changing behavior, update docs, tests, implementation, and traceability together.

## 8. What tests and sample data prove

`tests/OrderRefund.Tests/` contains xUnit unit and API contract tests. A passing run means those test cases passed for the checked-out code and environment. It does not prove every possible case, production readiness, or behavior against a real payment system.

The app uses seeded orders and an in-memory refund ledger. This keeps the lab predictable, but state resets when the process restarts. The requirements intentionally exclude payment-provider integration, a persistent database/distributed transaction, and customer authentication/authorization.

## 9. Copilot instructions versus executable automation

The `.github/` directory may contain repository instructions, reusable prompt files, agent-role definitions, and GitHub Actions workflows. These are not interchangeable:

- Instructions/prompts influence an assistant when used.
- An agent-role description defines a role's guidance; by itself, it does not start a process.
- A workflow YAML file can be executed by GitHub Actions when its trigger and repository configuration apply.

When inspecting automation, check its trigger, jobs, permissions, and required secrets. The README describes branch protection and GitHub Environments as setup considerations; do not assume they are already enabled.

## 10. VS Code navigation and useful searches

1. Open the repository folder in VS Code.
2. Use **Explorer** to browse the paths in this guide.
3. Press **Ctrl+P** and type `Program.cs`, `RefundService.cs`, `ReadOnlyRepositoryTools.cs`, `eval_cases.jsonl`, or `requirements.md`.
4. Press **Ctrl+Shift+F** to search for `AgentRunState`, `DiagnosticReport`, `MustRequestApproval`, `api/refunds`, or `FR-1`.
5. Choose **Terminal → New Terminal** to run commands from the repository root.

```bash
rg --files src docs tests eval .github
rg "AgentRunState|DiagnosticReport|RefundService|MustRequestApproval|api/refunds" src docs tests eval .github
```

## 11. Recommended reading order

1. Root `README.md` — setup and safety boundaries.
2. `docs/requirements.md` and `docs/spec.md` — desired and observable behavior.
3. `docs/plan.md` — component responsibilities.
4. `src/OrderRefund.Api/Program.cs` — application wiring and route.
5. `src/OrderRefund.Api/Components/` — portal pages and interactions.
6. `src/OrderRefund.Api/Services/RefundService.cs` and its interfaces — business logic.
7. `tests/OrderRefund.Tests/` — deterministic evidence.
8. `src/OrderRefund.Agent/Program.cs` and `ReadOnlyRepositoryTools.cs` — agent run and tool boundary.
9. `eval/eval_cases.jsonl` and `src/OrderRefund.AgentEval/Program.cs` — evaluation data and scoring limitations.
10. `docs/labs/` — hands-on exercises.

## Key takeaway

The repository separates **what should happen** (`docs/`), **how the app is assembled** (`Program.cs`), **where business decisions live** (`Domain/` and `Services/`), **how the browser experience is rendered** (`Components/`), **how bounded agent analysis is demonstrated** (`src/OrderRefund.Agent/`), and **how the current starter evaluation checks are implemented** (`eval/` and `src/OrderRefund.AgentEval/`). Follow these boundaries to locate behavior and judge what the available evidence really verifies.
