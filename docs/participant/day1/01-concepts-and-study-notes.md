# 01 — Agentic AI and Modern SDLC: Study Notes

## 1. Generative AI in software engineering

Generative AI (GenAI) systems produce new content from learned patterns and supplied context. In software engineering, common uses include:

- Explaining unfamiliar code.
- Drafting requirements and technical documentation.
- Generating code or tests.
- Suggesting refactorings.
- Summarising logs and diagnosing failures.

A model response is a proposal, not proof of correctness. Generated content can be incomplete, inconsistent with the repository, or confidently wrong.

## 2. Assistant, agent and workflow

These terms are related but not interchangeable.

| Concept | Typical behaviour | Example in this course |
|---|---|---|
| AI assistant | Responds to user requests and supplied context | Ask Copilot to explain `RefundService` |
| Coding agent | Can plan and perform multi-step work using tools within configured permissions | Ask Copilot Agent Mode to inspect files, propose edits and run tests |
| Deterministic workflow | Executes explicitly programmed steps and rules | Build, test, schema validation and approval checks |
| Agentic workflow | Combines model-driven decisions with tools, state and control policies | Requirements analysis followed by implementation and review agents |

An application does not become safe merely because it uses multiple agents. Tool permissions, validation, bounded execution, traceability and human oversight must be designed.

## 3. The SDLC with AI assistance

A useful lifecycle is:

`Discover → Specify → Plan → Build → Test → Review → Release → Observe`

AI can assist at multiple stages, but each stage needs an appropriate verification mechanism.

| SDLC stage | Useful AI assistance | Verification |
|---|---|---|
| Discover | Clarify stakeholders' needs | Product-owner confirmation |
| Specify | Draft functional and non-functional requirements | Review and acceptance criteria |
| Plan | Identify components, dependencies and sequence | Architecture review |
| Build | Generate code and documentation | Build, static checks and code review |
| Test | Suggest test cases and fixtures | Execute tests and inspect assertions |
| Review | Identify defects and risks | Human review and policy gates |
| Release | Prepare release notes and deployment configuration | Protected pipeline and approval |
| Observe | Summarise telemetry and incidents | Operational evidence and incident process |

## 4. Bounded autonomy

Autonomy describes how much freedom an agent has to act without human intervention. A practical progression:

1. **Assistive:** proposes content or changes; a person applies them.
2. **Supervised execution:** performs permitted tasks, but pauses at defined review and approval gates.
3. **Controlled autonomy:** performs a bounded set of actions under explicit policy, monitoring, rollback and escalation controls.

For this course, do not equate a generated patch with an approved change. Code modification, pull-request merge and deployment are separate permissions.

## 5. Prompt anatomy

A strong engineering prompt usually makes these elements explicit:

- **Role:** perspective the model should adopt.
- **Objective:** the task to complete.
- **Context:** repository files, requirement IDs and constraints.
- **Instructions:** the ordered work to perform.
- **Constraints:** prohibited actions and technical boundaries.
- **Output contract:** expected format and files.
- **Verification:** how to demonstrate correctness.

Example:

```text
Role: Act as a senior .NET engineer reviewing a proposed refund feature.

Objective: Identify missing acceptance criteria in the supplied business requirement.

Context: Read docs/requirements.md and docs/spec.md.

Instructions:
1. Compare every business rule with the technical specification.
2. Identify ambiguity, contradictions and missing decisions.
3. Ask focused questions; do not invent business rules.
4. Map each confirmed rule to a testable acceptance criterion.

Constraints:
- Do not modify source code.
- Do not change business policy.
- Do not claim a requirement is confirmed when it is ambiguous.

Output:
A table containing requirement, current interpretation, ambiguity,
question for the product owner and proposed acceptance criterion.
```

## 6. Context and grounding

A model's answer depends on the context supplied to it. Relevant context can include repository files, selected code, explicit instructions, test output and architecture notes.

Good practice:
- Attach or reference the precise files needed.
- Ask the agent to inspect the repository before proposing changes.
- Distinguish facts from assumptions.
- Ask for file paths and evidence supporting findings.
- Avoid providing unrelated large context that obscures the task.

## 7. Human-in-the-loop controls

A human review gate is meaningful only when it occurs before the consequential action. Examples:

- Product owner approves ambiguous business rules.
- Technical lead approves architecture changes.
- Reviewer checks the diff and test evidence.
- Release owner authorises production deployment.

A model-generated statement that approval has occurred is not approval. Approval must come from the actual authorised person or control system.

## 8. Key terms

| Term | Meaning |
|---|---|
| Agent | Model-driven component that pursues a task using context and possibly tools |
| Tool | Capability an agent can invoke, such as reading a file or running tests |
| Bounded autonomy | Autonomy restricted by explicit permissions, limits and policies |
| Prompt | Instructions and context supplied to a model |
| Context window | Amount of information a model can consider in one interaction |
| Hallucination | Unsupported or fabricated model output |
| Grounding | Connecting an answer to supplied or retrieved evidence |
| Spec-Driven Development | Development guided by an explicit, reviewed specification |
| Acceptance criterion | Observable condition used to determine whether a requirement is satisfied |
| Human-in-the-loop | Human review or decision embedded in a workflow |
| Traceability | Ability to link requirements to design, code and tests |

## Knowledge check

1. Why is a model response not evidence that a requirement has been satisfied?
2. What distinguishes an assistant from a tool-using coding agent?
3. Why should implementation wait until important business ambiguities are resolved?
4. Which controls should remain deterministic even when agents are used?
5. What makes an approval gate enforceable rather than merely advisory?

Suggested answers: correctness needs independent verification; agents can use tools and work through multiple steps; ambiguous policy must be confirmed by an accountable stakeholder; build/test/schema/policy/state gates should be deterministic where possible; and approval must be recorded by an authorised identity before the protected action.
