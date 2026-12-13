# Agent observability

## Required dimensions
- `correlation.id`
- `agent.role`
- `agent.run_id`
- `tool.name`
- `tool.status`
- `tool.duration_ms`
- `model.deployment` (when a live model is used)
- `finish.reason`
- `step.count`
- `approval.status`

## Span model
- `agent.run` — root span for one agent invocation.
- `llm.call` — model request, when enabled.
- `tool.execute` — one tool invocation.
- `agent.handoff` — role-to-role transition.
- `human.approval` — approval decision.

## Data hygiene
Do not record access tokens, API keys, payment details, customer emails, raw prompts containing PII, or unredacted production logs. Prefer hashes, IDs, counts, and redacted summaries.

## Export
The local starter uses `System.Diagnostics.ActivitySource`. To export to Azure Monitor/Application Insights, configure an OpenTelemetry provider and Azure Monitor exporter in the host application using the current package versions and connection settings approved by your organization. Keep the local console path available when cloud telemetry is not provisioned.
