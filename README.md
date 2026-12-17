# OrderRefund.Api — GenAI & Agentic AI for SDLC Bootcamp

A single progressive GitHub repository for the four-day bootcamp. The same solution is used for demos, participant labs, VS Code + GitHub Copilot, CI, agent workflow exercises, evaluation, and the capstone.

## Repository map

- `src/OrderRefund.Api/` — .NET 8 ASP.NET Core API, refund domain, and Blazor Interactive Server operations portal.
- `src/OrderRefund.Agent/` — local, bounded SDLC agent demonstration with a deterministic tool loop and optional Foundry adapter configuration.
- `src/OrderRefund.AgentEval/` — deterministic evaluation runner.
- `tests/OrderRefund.Tests/` — xUnit unit and API contract tests.
- `docs/` — requirements, specification, plan, architecture, traceability, and lab guides.
- `.github/` — Copilot instructions, reusable prompts, agent role files, and GitHub Actions.
- `eval/` — golden scenarios and scorecard contract.
- `samples/` — HTTP requests and incident evidence.
- `scripts/` — cross-platform helper scripts.
- `patches/` — intentional Day 2 defect patch for reproduce/fix exercises.

## Prerequisites

- .NET 8 SDK
- Git
- VS Code
- C# Dev Kit
- GitHub Copilot with Chat and Agent Mode
- Optional for Day 3 Foundry exercise: Azure subscription, Microsoft Foundry project, a deployed chat-capable model, Azure CLI, and RBAC to use the project.
- Optional for Day 4 Azure deployment: Azure App Service and GitHub OIDC federation configured.

Check tools:

```bash
dotnet --info
git --version
code --version
```

## First run

```bash
dotnet restore OrderRefund.Api.sln
dotnet build OrderRefund.Api.sln --configuration Release --no-restore -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release --no-build
dotnet run --project src/OrderRefund.Api
```

Open the interactive portal at `http://localhost:5000/` (or the URL printed by Kestrel). It includes an overview dashboard, order catalogue, and refund-processing workflow. The existing API remains available at `/api/refunds` and `/health`.

Open `samples/OrderRefund.http` in VS Code with the REST Client extension, or use curl:

```bash
curl -i http://localhost:5080/health
curl -i -X POST http://localhost:5080/api/refunds \
  -H "Content-Type: application/json" \
  -d '{"orderId":"ORD-1001","itemId":"ITEM-1","quantity":1,"isDefective":false,"idempotencyKey":"demo-001"}'
```

The API listens on `http://localhost:5080` by default.

## Four-day progression

1. **Day 1 — Specify and build:** start with `docs/requirements.md`; use `.github/prompts/grill-me.prompt.md`, produce `docs/spec.md` and `docs/plan.md`, then implement the API.
2. **Day 2 — Test and diagnose:** run xUnit, inspect the traceability matrix, apply the intentionally defective patch, prove the test fails, then fix and re-run.
3. **Day 3 — Agents and Foundry:** inspect `OrderRefund.Agent`; run its local deterministic tools and approval gate. Configure Foundry only for the optional live model call.
4. **Day 4 — CI/CD, evaluation, observability:** inspect the GitHub Actions workflow, run `OrderRefund.AgentEval`, review diagnostics skill policy, and complete the VIP 45-day capstone.

Detailed instructor/participant directions are in `docs/labs/`.

## GitHub setup

Create an empty GitHub repository, then:

```bash
git init
git add .
git commit -m "chore: initial OrderRefund agentic SDLC bootcamp"
git branch -M main
git remote add origin https://github.com/<OWNER>/<REPOSITORY>.git
git push -u origin main
```

Protect `main` with required status checks. Configure GitHub Environments named `staging` and `production` if using deployment. Production should require an authorized reviewer.

## Configuration

Copy `.env.example` to `.env` for local reference. Do not commit secrets. The API itself needs no cloud credentials.

For optional Foundry connectivity, set environment variables from the current Foundry project/model deployment configuration:

- `FOUNDRY_PROJECT_ENDPOINT` — project endpoint copied from the Foundry portal.
- `FOUNDRY_MODEL_DEPLOYMENT` — exact deployment name, not a generic model family name.
- `AZURE_TENANT_ID` — optional when your Azure CLI / developer identity already selects the tenant.

The agent's live model adapter is deliberately opt-in. The default lab path uses local deterministic tools so all participants can complete the exercises without cloud quota or model access. Follow `docs/FOUNDRY-SETUP.md` before enabling the live integration.

## Safety boundaries

- The local agent can read repository files and run tests only.
- It does not autonomously edit files, push branches, create PRs, or deploy.
- A proposed patch is an artifact; a human applies and reviews it.
- Production deployment is a separate GitHub Environment job and must be protected.
- Never put credentials, customer PII, or real production logs in this training repository.

## Notes on versions

The application targets .NET 8 and uses package versions declared in the project files. GitHub Actions use maintained major action tags. Check current Microsoft Foundry SDK/endpoint guidance and your region's model availability before the optional cloud exercise; deployments and model names are environment-specific.


## Interactive operations portal

The portal is implemented in Blazor Interactive Server within the existing `OrderRefund.Api` project. It uses C# components and the existing `IRefundService`; business eligibility and refund calculations remain in the domain service. Dashboard KPI figures are illustrative sample metrics. The five order records are seeded in-memory training data, and the refund ledger resets when the process restarts. No payment is issued.

## Participant guides

The participant-facing Day 1 study notes and hands-on labs are available in [docs/participant/day1/](docs/participant/day1/README.md). Start with the [Day 1 guide index](docs/participant/day1/README.md) and complete the guides in numerical order. Each lab includes prompts, commands, expected outcomes and review checkpoints.
