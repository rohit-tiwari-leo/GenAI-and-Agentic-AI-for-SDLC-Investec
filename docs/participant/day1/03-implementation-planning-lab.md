# 03 — Lab: Create an Implementation Plan with Copilot

## Objective

Produce an implementation plan grounded in the existing .NET repository and approved specification. The plan should identify responsibilities, file changes, dependencies, tests and verification steps before implementation begins.

## Inputs and output

- Approved input: `docs/spec.md`
- Repository context: `OrderRefund.Api.sln`, `src/OrderRefund.Api/`, `tests/OrderRefund.Tests/`
- Output: `docs/plan.md`

## Step 1 — Explore the existing solution

In VS Code, use Explorer to inspect:

- `src/OrderRefund.Api/Domain/`
- `src/OrderRefund.Api/Services/`
- `src/OrderRefund.Api/Program.cs`
- `tests/OrderRefund.Tests/`

Ask Copilot Chat:

```text
Inspect the existing OrderRefund.Api.sln and the files under
src/OrderRefund.Api and tests/OrderRefund.Tests.

Do not modify files.

Explain:
1. The current application architecture and dependency flow.
2. The domain contracts and service interfaces.
3. How dependency injection is configured.
4. How exceptions are translated into HTTP responses.
5. Where order data and idempotency state are stored.
6. How tests are organised and which behaviours they cover.
7. Any limitations that are deliberate training simplifications.

Cite exact repository paths and distinguish observed facts from assumptions.
```

Compare the response with the actual files. Do not accept a class, database or dependency as existing unless you can locate it.

## Step 2 — Ask Copilot to map the specification to the codebase

```text
Using docs/spec.md and the repository structure, create a
specification-to-implementation plan.

For every FR and AC, identify:
- likely implementation component/file;
- existing capability to reuse;
- proposed change, if any;
- required unit or API contract test;
- verification command.

Do not write code. Do not invent files or packages.
If the repository already satisfies a requirement, identify the
existing implementation and the test evidence needed to confirm it.
```

## Step 3 — Generate the plan

```text
Update docs/plan.md with an implementation plan for the approved
docs/spec.md.

Include:
1. Scope and assumptions.
2. Existing components to reuse.
3. Proposed changes grouped by file.
4. Domain/service/API responsibilities.
5. Dependency-injection changes, if required.
6. Exception and ProblemDetails mapping.
7. Unit tests and API contract tests mapped to FR/AC IDs.
8. Build, test and manual API verification commands.
9. Security and privacy considerations.
10. Explicitly out-of-scope production concerns.

Constraints:
- Follow the existing project structure and coding conventions.
- Use C# and .NET 8.
- Preserve decimal currency calculations.
- Use injected TimeProvider for time-dependent rules.
- Propagate CancellationToken through asynchronous operations.
- Do not add infrastructure or packages without explaining why.
- Do not implement anything yet.

Show the proposed diff for docs/plan.md.
```

## Step 4 — Review the plan as a technical lead

Check the following:

| Review area | Questions |
|---|---|
| Architecture | Does it reuse existing interfaces and service boundaries? |
| Domain | Are business rules implemented in the domain/service layer rather than duplicated in the API? |
| Time | Is the time source injectable for deterministic boundary tests? |
| Money | Does it use `decimal` and the specified midpoint rounding? |
| Errors | Are domain failures translated into stable HTTP ProblemDetails? |
| Idempotency | Is the idempotency check and insert handled safely for the training implementation? |
| Tests | Is there a test for each important FR/AC, including boundaries? |
| Scope | Are database, real payment processing and production authentication still out of scope? |

The starter uses in-memory training implementations. This is not equivalent to durable or distributed financial transaction processing. The plan must not claim otherwise.

## Step 5 — Challenge the plan

Ask Copilot to act as an independent reviewer:

```text
Review docs/plan.md against docs/spec.md and the current source tree.

Find:
- missing requirements or tests;
- unnecessary new abstractions;
- duplicated business logic;
- incorrect assumptions about existing files;
- missing failure paths;
- security or privacy concerns;
- tasks that are too broad to review.

For each finding, provide severity, evidence and a specific correction.
Do not modify files.
```

Address material findings before implementation.

## Expected deliverables

- Reviewed `docs/plan.md`.
- FR/AC-to-file-and-test mapping.
- A list of approved changes and explicit non-goals.

## Completion checkpoint

Before proceeding, you should be able to explain which component owns refund eligibility, which component owns HTTP translation, and which tests prove the exact time boundary.
