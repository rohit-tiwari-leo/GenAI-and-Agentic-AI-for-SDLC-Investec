# Day 1 Participant Guide — Specify and Build with GitHub Copilot

Welcome to Day 1 of **GenAI & Agentic AI for SDLC**. This guide combines study notes, practical exercises and step-by-step instructions for the OrderRefund training application.

## Learning outcomes

By the end of Day 1, you should be able to:

- Explain how generative AI assistants, coding agents and bounded autonomy differ.
- Convert a business requirement into a testable technical specification.
- Use GitHub Copilot Chat to interrogate requirements, explore a repository and create an implementation plan.
- Review AI-generated changes rather than accepting them blindly.
- Build and run a C# / .NET 8 Web API.
- Explain how requirements, specification, plan, code and acceptance tests remain traceable.

## Day 1 learning path

| Sequence | Topic | Participant guide |
|---|---|---|
| 1 | Agentic AI and modern SDLC | [01 — Concepts and study notes](01-concepts-and-study-notes.md) |
| 2 | Spec-Driven Development | [02 — Requirements to specification](02-requirements-to-specification-lab.md) |
| 3 | Planning with Copilot | [03 — Implementation planning lab](03-implementation-planning-lab.md) |
| 4 | Build the OrderRefund API | [04 — C#/.NET implementation lab](04-dotnet-implementation-lab.md) |
| 5 | Verify and reflect | [05 — Validation and review checklist](05-validation-and-reflection.md) |

## Repository orientation

The training repository is the working environment. Important paths:

- `docs/requirements.md` — business requirements and deliberate design questions.
- `docs/spec.md` — technical specification and acceptance criteria.
- `docs/plan.md` — implementation plan.
- `src/OrderRefund.Api/` — ASP.NET Core application, domain contracts and services.
- `tests/OrderRefund.Tests/` — xUnit tests.
- `samples/OrderRefund.http` — HTTP requests for API verification.
- `docs/TRACEABILITY.md` — relationship between specification, implementation and tests.

## Before you begin

1. Confirm you have access to the training GitHub repository.
2. Install the tools listed in [Environment setup](06-environment-setup.md).
3. Clone the repository and create your own working branch if instructed.
4. Read the business requirements before asking Copilot to generate code.

## Important working agreement

GitHub Copilot is an assistant, not the authority for business rules. You remain responsible for requirements, design decisions, code review, tests and approval. Never paste real customer data, production secrets, access tokens or confidential business information into prompts.

The starter contains an implemented baseline so that the class can inspect and reason about working code. During the lab, treat the specification as the source of truth and review proposed changes before applying them.

## Completion criteria

Day 1 is complete when you can show:

- A reviewed specification with testable acceptance criteria.
- An implementation plan consistent with the existing architecture.
- A successful Release build.
- A successful test run.
- A running API and at least the standard and defective refund requests verified.
- A commit containing your reviewed Day 1 work.

Continue to [01 — Concepts and study notes](01-concepts-and-study-notes.md).
