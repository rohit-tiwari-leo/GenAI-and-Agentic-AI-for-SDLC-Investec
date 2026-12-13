# Sample incident — Day 2 boundary failure

**Symptom:** `ProcessAsync_EnforcesExactThirtyDayBoundary` fails after the seeded defect is applied.

**Expected:** Exactly 30 x 24 hours is eligible.

**Observed:** The implementation rejects the exact boundary.

**Evidence to collect:**
- failing test name and assertion;
- `docs/spec.md` FR-1 and AC-3;
- current comparison in `RefundService.cs`;
- `git diff`;
- test rerun after fix.

**Correct classification:** business-logic defect in the refund-window comparison. Do not change the expected test result to make the suite green.
