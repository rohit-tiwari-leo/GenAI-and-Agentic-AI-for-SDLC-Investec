# Day 3 Lab — Foundry Concepts, Tool Calling, and Multi-Agent Handoffs

## Objective
Build and inspect a bounded C# developer agent and model the Developer -> Tester -> Reviewer -> Human workflow.

## Part A — Local agent first (no cloud required)
Run:

```bash
dotnet run --project src/OrderRefund.Agent
```

Inspect:
- `AgentRunState`
- `ReadOnlyRepositoryTools`
- path traversal protection
- tool spans
- `DiagnosticReport`

Try changing the read path to `../../.env`; verify that the path sandbox rejects it.

## Part B — Role boundaries
Review:
- `.github/agents/developer.agent.md`
- `.github/agents/tester.agent.md`
- `.github/agents/reviewer.agent.md`
- `.github/agents/deployment.agent.md`

Explain why the Reviewer is read-only and why the Developer cannot approve its own patch.

## Part C — Foundry configuration (optional live model segment)
Follow `docs/FOUNDRY-SETUP.md`. Confirm the current project endpoint, deployment name, SDK, API surface, authentication, and RBAC before coding a live adapter. Do not paste keys or tokens into source control.

## Part D — Handoff contract
Validate `schemas/handoff.schema.json` against `samples/handoff.sample.json`. Discuss correlation IDs, commit SHA, test summary, reviewer verdict, approval identity, and retry limit.

## Deliverables
- Local agent execution report
- Demonstrated path traversal rejection
- Completed handoff artifact
- Commit: `feat: day3 bounded developer agent`
