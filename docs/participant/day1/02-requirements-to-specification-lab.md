# 02 — Lab: Interrogate Requirements and Produce a Specification

## Objective

Convert the OrderRefund business requirement into a technical specification that is precise enough to implement and test. Use GitHub Copilot as a requirements-analysis partner, while keeping business decisions with the participant/product owner.

## Files used

- Input: `docs/requirements.md`
- Output: `docs/spec.md`
- Reference: `docs/TRACEABILITY.md`

## Step 1 — Understand the business requirement first

Open `docs/requirements.md` in VS Code.

Read the business goal and each in-scope behaviour. Before opening Copilot, write down the rules you believe the system must enforce.

Pay particular attention to:

- Refund window: exactly 30 x 24 hours from `DeliveredAtUtc`, measured in UTC.
- Digital and final-sale exclusions.
- 15% restocking fee for non-defective items; no fee for defective items.
- Quantity must be positive and not exceed purchased quantity.
- Decimal arithmetic and two-decimal rounding away from zero.
- Idempotency key prevents duplicate processing.
- Unknown order/item references are rejected.
- Failures use machine-readable ProblemDetails.
- Audit logs contain structured operational fields and no PII.

## Step 2 — Ask Copilot to interrogate the requirement

Open Copilot Chat in VS Code. Attach `docs/requirements.md` using the file attachment control or reference it as context.

Paste:

```text
Act as a senior business analyst and .NET solution architect.

Read docs/requirements.md carefully. Do not generate code and do not edit files.

Interrogate the requirement for implementation-critical ambiguity. Ask questions about:
1. The exact 30-day boundary and UTC handling.
2. Whether the time window uses elapsed duration or calendar dates.
3. Digital and final-sale exclusions.
4. Defective versus non-defective fee treatment.
5. Partial quantity and purchased quantity validation.
6. Decimal precision and midpoint rounding.
7. Idempotency-key scope and duplicate behaviour.
8. Unknown order/item behaviour and HTTP error contract.
9. Audit logging and prohibited data.

For each question:
- Explain why the decision matters.
- State the options without choosing a business rule on my behalf.
- Identify the downstream specification and test affected.

Ask questions in a manageable sequence. Do not assume an answer.
At the end, summarise confirmed decisions, unresolved questions and assumptions.
```

Answer using the agreed training scenario. When a question represents a business decision not specified in the source, label the answer as a training assumption and get facilitator confirmation.

## Step 3 — Compare the business requirement with the existing specification

Open `docs/spec.md`. Ask Copilot:

```text
Compare docs/requirements.md with docs/spec.md.

Create a traceability table with:
- requirement statement;
- matching specification section or FR identifier;
- matching acceptance criterion;
- ambiguity or omission;
- recommended clarification question.

Do not edit either file yet. Do not silently resolve contradictions.
Identify any requirement that has no testable acceptance criterion.
```

Review the comparison yourself. Check that the 30-day boundary, exclusions, fee, quantity, rounding, idempotency, lookup and error behaviours are represented.

## Step 4 — Refine the technical specification

After confirming the decisions with the facilitator, ask Copilot:

```text
Update docs/spec.md using docs/requirements.md as the business source
and the confirmed decisions from this conversation.

Requirements:
1. Preserve the existing API contract unless a confirmed requirement requires change.
2. Give every functional requirement a stable ID (FR-1, FR-2...).
3. Give each acceptance criterion a stable ID (AC-1, AC-2...).
4. State exact boundary behaviour and rounding mode.
5. Define success and error outcomes, including HTTP status and
   ProblemDetails expectations.
6. Include relevant non-functional requirements.
7. Add a requirement-to-acceptance-criterion mapping.
8. Record unresolved questions instead of inventing answers.

Do not modify C# files, tests, project files or configuration.
Show me the proposed diff and explain each material change before I accept it.
```

Inspect the diff. Confirm that every material business rule remains represented and that no unsupported policy was introduced.

## Step 5 — Review the acceptance criteria

Use this checklist:

- Is each criterion observable?
- Can it be tested without relying on subjective judgement?
- Does it state the input/condition and expected outcome?
- Are boundary cases explicit?
- Are negative cases included?
- Are amounts exact to two decimal places?
- Are HTTP status codes and error bodies defined?
- Does it avoid exposing stack traces or sensitive data?

Examples already defined by the training specification:

| ID | Condition | Expected result |
|---|---|---|
| AC-1 | Standard $100 item, eligible | Gross $100, fee $15, refund $85 |
| AC-2 | Defective $100 item, eligible | Fee $0, refund $100 |
| AC-3 | Exactly 30 days since delivery | Eligible |
| AC-3 | 30 days plus one second | Rejected |
| AC-4 | Digital or final-sale item | HTTP 422 |
| AC-5 | Quantity is zero or exceeds purchased quantity | Rejected |
| AC-7 | Idempotency key reused | HTTP 409 |
| AC-8 | $10.10 gross at 15% fee | Fee $1.52 |

## Step 6 — Save and validate the specification

1. Save `docs/spec.md`.
2. Review the complete file, not only the changed section.
3. Check IDs for duplicates or missing numbers.
4. Ensure the open design decisions are visible.
5. Ask Copilot to review the specification for contradictions, but treat its review as a suggestion.

Final review prompt:

```text
Review docs/spec.md as an independent specification reviewer.
Find contradictory rules, ambiguous language, untestable acceptance
criteria, missing failure cases and unsupported assumptions.
Return findings with section references and severity.
Do not edit the file.
```

## Expected deliverables

- Reviewed `docs/spec.md`.
- Requirement-to-acceptance-criterion mapping.
- Explicit list of unresolved questions or training assumptions.
- Evidence that no source code was changed during requirements analysis.

## Completion checkpoint

Explain to your partner why it is risky to ask Copilot to implement a requirement before clarifying the exact 30-day boundary and idempotency behaviour.
