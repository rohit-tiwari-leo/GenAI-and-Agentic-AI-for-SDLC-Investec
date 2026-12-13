# Day 2 Lab — xUnit, Boundary Tests, Debugging, and RCA

## Objective
Generate and audit tests from the specification, reproduce a seeded defect, and fix it with a regression test.

## Part A — Test generation and audit
1. Open `docs/spec.md` and `docs/TRACEABILITY.md`.
2. Ask Copilot to add positive, negative, and boundary tests for every FR/AC.
3. Use `Arrange -> Act -> Assert`.
4. Reject weak assertions such as `Assert.NotNull` when exact values/statuses are required.
5. Run:

```bash
dotnet test OrderRefund.Api.sln --configuration Release
dotnet test tests/OrderRefund.Tests/OrderRefund.Tests.csproj --collect:"XPlat Code Coverage"
```

Inspect the generated Cobertura report. Report line and branch coverage separately.

## Part B — Reproduce the seeded defect
Apply the intentional boundary bug:

```bash
git apply patches/day2-boundary-bug.patch
dotnet test --filter FullyQualifiedName~EnforcesExactThirtyDayBoundary
```

Expected: the exact-30-day test fails because the seeded patch uses an incorrect inclusive/exclusive comparison.

Capture:
- failing test name and expected/actual;
- `git diff`;
- relevant lines in `RefundService.cs`;
- relevant FR/AC in `docs/spec.md`.

## Part C — Evidence-driven RCA
Use Copilot Chat with:
- `docs/spec.md`
- `src/OrderRefund.Api/Services/RefundService.cs`
- failing test output
- `git diff`

Ask for three ranked hypotheses and evidence that would falsify each. Do not accept a proposed change until the failing test is understood.

## Part D — Fix and verify
Reverse the patch or correct the comparison manually:

```bash
git apply -R patches/day2-boundary-bug.patch
dotnet build OrderRefund.Api.sln --configuration Release -warnaserror
dotnet test OrderRefund.Api.sln --configuration Release
```

Add a regression test if the existing boundary test does not fully capture the defect.

## Deliverables
- Passing xUnit suite
- Updated traceability
- Coverage report
- RCA notes
- Commit: `test: day2 xunit suite and rca fixes`
