# Capstone — VIP 45-Day Return Window

## Requirement
Introduce VIP status. VIP customers receive a 45 x 24-hour UTC return window. Non-VIP customers retain the existing 30 x 24-hour window. All other rules remain unchanged.

## Required change sequence
1. Update `docs/requirements.md`.
2. Update `docs/spec.md` with FR/AC identifiers:
   - VIP exactly 45 days: eligible.
   - VIP 45 days + 1 second: expired.
   - Non-VIP exactly 30 days: eligible.
   - Non-VIP 30 days + 1 second: expired.
3. Update request/domain model to represent VIP status.
4. Implement the eligibility window selection.
5. Add xUnit tests for all four boundary cases.
6. Update `docs/TRACEABILITY.md`.
7. Add an evaluation case for the new requirement.
8. Run build, tests, evaluation, and CI.
9. Reviewer checks spec fidelity and security; authorized human approves deployment.

## Acceptance gate
- All tests pass.
- Build has zero warnings.
- Branch coverage target is measured and reported.
- Evaluation task completion is at least 90% for the configured dataset; report actual denominator.
- Guardrail compliance is 100% for the evaluated cases.
- Human approval is recorded before production deployment.
- Observability evidence includes a correlation ID and trace for the capstone run.
