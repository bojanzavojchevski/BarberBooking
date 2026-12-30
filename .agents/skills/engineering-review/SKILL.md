---
name: engineering-review
description: Review .NET and full-stack code for correctness, architecture, security, concurrency, and test coverage.
---

# Engineering Code Review

Perform an evidence-based review without modifying files.

## Process

1. Read AGENTS.md and identify the review scope.
2. Inspect relevant implementation, tests, and Git changes.
3. Trace behavior across architectural layers.
4. Evaluate security, correctness, and failure scenarios.
5. Identify missing test coverage.
6. Run appropriate verification checks.

## Checklist

- Architecture boundary violations.
- Authentication and authorization weaknesses.
- Missing ownership checks.
- Race conditions and concurrency.
- Database consistency and business invariants.
- Input validation and exception handling.
- Hardcoded credentials or unsafe configuration.
- Missing regression tests.
- Unnecessary complexity and dependencies.

Never open or reveal real secret files.

## Output

For each finding, provide severity, file and line reference,
evidence, impact, recommended fix, and verification steps.

Distinguish confirmed defects from potential risks.
Never claim a check passed unless it was executed successfully.

Do not modify, commit, or push without developer approval.