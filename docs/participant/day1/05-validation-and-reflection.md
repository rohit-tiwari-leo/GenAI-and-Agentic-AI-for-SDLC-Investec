# 05 — Day 1 Validation, Review and Reflection

## 1. Technical verification checklist

Mark each item only after you have observed the evidence.

- [ ] `dotnet restore OrderRefund.Api.sln` completed successfully.
- [ ] Release build completed with warnings treated as errors.
- [ ] Unit and API contract tests passed.
- [ ] Health endpoint returned HTTP 200.
- [ ] Standard eligible item returned the expected 15% fee calculation.
- [ ] Defective item returned zero restocking fee.
- [ ] Digital and final-sale items were rejected.
- [ ] Invalid quantity was rejected.
- [ ] Unknown order/item was rejected.
- [ ] Duplicate idempotency key was rejected.
- [ ] Specification and implementation plan were reviewed.
- [ ] Generated code diff was inspected.

## 2. Requirement-to-test reasoning

Use `docs/TRACEABILITY.md` to inspect how specification rules connect to implementation and tests.

| Requirement | Evidence to locate |
|---|---|
| Exact 30-day boundary | `RefundService.ProcessAsync` and `ProcessAsync_EnforcesExactThirtyDayBoundary` |
| Item exclusions | Domain flags and digital/final-sale tests |
| Fee calculation | `CalculateFee` and rounding tests |
| Quantity validation | Service checks and quantity tests |
| Idempotency | Ledger abstraction and duplicate-key test |
| HTTP error contract | Exception handler and API contract tests |

A passing test is meaningful only when its assertion checks the intended behaviour. Review test inputs, expected values and failure paths.

## 3. Git hygiene and hand-in

Inspect your current changes:

```bash
git status
git diff --check
git diff
```

Stage only intended Day 1 changes:

```bash
git add docs/spec.md docs/plan.md src/ tests/
git status
```

Commit using the agreed course convention:

```bash
git commit -m "feat: day1 refund service"
```

If you are working directly in a shared instructor repository, do not push to `main` unless the instructor explicitly instructs you to. Prefer a personal fork or participant branch.

## 4. Reflection questions

1. Which requirement was most ambiguous before the clarification exercise?
2. What did Copilot identify that you had not considered?
3. Which Copilot suggestion did you reject or modify, and why?
4. Which correctness properties are enforced by deterministic code rather than a model?
5. What is the difference between a test passing and a feature being production-ready?
6. Which design limitations would need to be addressed before a real financial workload?

## 5. Production-readiness discussion

The training starter deliberately does not implement several production concerns. Discuss at least these:

- durable persistence and transactional idempotency;
- concurrency and distributed processing;
- authentication and authorisation;
- customer identity and privacy;
- payment-provider integration and reconciliation;
- audit retention and operational monitoring;
- deployment, rollback and disaster recovery.

Do not add these to the Day 1 lab unless they are explicitly included in the approved scope.

## 6. Day 1 exit criteria

You are ready for Day 2 when you can explain the business rules, identify the implementation components, run the tests and demonstrate the API. Day 2 will focus on test quality, boundary conditions, debugging and evidence-driven root-cause analysis.
