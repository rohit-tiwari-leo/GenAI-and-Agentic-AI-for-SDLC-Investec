# Day 4 Lab — CI/CD, Diagnostics, Evals, Observability, and Capstone

## Objective
Run the CI workflow, inspect a failed pipeline, execute the evaluation fixtures, and complete the VIP extension.

## Part A — CI
Inspect `.github/workflows/orderrefund-ci.yml`. Push a branch and open a PR. Confirm restore, build, test, coverage artifact, and reviewer/human gates.

## Part B — Pipeline triage
Read `samples/incidents/oidc-failure.md`. Classify the failure as an OIDC subject/federated credential mismatch, not a C# defect. Use `.github/prompts/diagnose-ci.prompt.md`.

## Part C — Diagnostics skill
Read `skills/orderrefund-diagnostics/SKILL.md`. Verify allowed/denied tools, step cap, evidence citations, stop reasons, and human escalation.

## Part D — Evaluation
Run:

```bash
dotnet run --project src/OrderRefund.AgentEval
```

Review `eval/eval_cases.jsonl` and `eval/scorecard.schema.json`. This starter runner validates the static evaluation contract; it is not a live LLM quality benchmark. A real model evaluation must capture model/deployment version, dataset, prompt version, traces, deterministic checks, and judge rubric.

## Part E — Observability
Review `docs/OBSERVABILITY.md`. The local agent emits Activity spans; configure an exporter only when an Azure Monitor/Application Insights resource is available.

## Part F — VIP capstone
Follow `docs/CAPSTONE.md`. Update requirements/specification first, then implementation, tests, traceability, and evaluation cases. Verify standard customers still have a 30-day window and VIP customers have 45 days.

## Deliverables
- Successful CI run with artifacts
- RCA for the sample OIDC failure
- Agent evaluation output
- OTel trace or local Activity demonstration
- VIP feature with regression tests
- Commit: `feat: day4 vip capstone and production gates`
