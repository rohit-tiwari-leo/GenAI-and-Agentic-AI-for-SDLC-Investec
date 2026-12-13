---
name: orderrefund-diagnostics
description: Evidence-driven, read-only diagnostics for OrderRefund.Api CI and runtime incidents.
---

# OrderRefund Diagnostics Skill

## Trigger
CI failure, failed xUnit run, HTTP 5xx, unexpected refund decision, or suspected agent/tool-policy violation.

## Inputs
- Incident ID and timestamp
- Failing test/TRX or redacted log excerpt
- Relevant workflow YAML
- Recent commit SHA/diff
- `docs/spec.md`

## Allowed tools
- `read_repo_file`
- `search_repo`
- `read_ci_log`
- `git_diff`
- `run_dotnet_test` (local/sandbox only)

## Denied tools
- `write_file`
- `apply_patch`
- `deploy_prod`
- `read_secrets`
- `merge_pull_request`

## Workflow
1. Collect evidence; cap each tool result at 4,000 tokens.
2. Read the relevant specification and code before forming a hypothesis.
3. Produce 2–3 ranked hypotheses.
4. Validate each hypothesis with exact file/line or log evidence.
5. Falsify alternatives where possible.
6. Run deterministic tests when safe.
7. Produce a structured report and stop.

## Stop conditions
- `RootCauseConfirmed`
- `MaxStepsReached` (maximum 6)
- `InsufficientEvidence`
- `SecuritySensitiveFile`
- `HumanApprovalRequired`

## Output contract
Return:
- incident ID and correlation ID;
- evidence collected;
- ranked hypotheses with confidence and evidence;
- confirmed/falsified/unverified status;
- recommended patch description (not applied);
- verification command;
- human escalation flag and stop reason.

Never invent file paths, line numbers, log events, or tool results. If evidence is missing, return `InsufficientEvidence`.
