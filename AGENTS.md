# BarberBooking — Engineering Guidelines

## Project Overview

BarberBooking is a full-stack appointment booking application
built with ASP.NET Core, React, EF Core, and PostgreSQL.

The backend follows Onion Architecture.

## Architecture

- Keep domain entities and business rules independent of
  infrastructure and presentation concerns.
- Application defines use cases, contracts, and interfaces.
- Infrastructure implements persistence and external services.
- WebApi handles HTTP, authentication, authorization, and DI.
- Preserve existing architectural boundaries.
- Do not introduce abstractions without a clear justification.

## Security

- Never commit or expose credentials, JWT signing keys,
  refresh tokens, connection strings, or API keys.
- Use example configuration files and placeholders.
- Do not weaken authentication, authorization, or validation.
- Preserve refresh token rotation and reuse detection.
- Verify ownership and permissions for owner-scoped resources.
- Review security-sensitive changes explicitly.

## Booking Invariants

- Confirmed appointments for the same barber must not overlap.
- Preserve the PostgreSQL exclusion constraint.
- Do not rely solely on application-level availability checks
  to prevent concurrent double bookings.
- Respect service duration, working hours, and time off.
- Preserve UTC storage and local-time presentation.
- Maintain existing cancellation and booking restrictions.

## Development Workflow

- Inspect the existing implementation before proposing changes.
- Explain the problem, proposed solution, and trade-offs.
- Prefer small, focused changes over unrelated refactoring.
- Do not introduce dependencies without justification.
- Add regression tests when fixing bugs.
- Clearly distinguish implemented and proposed functionality.
- Request approval before destructive operations or
  significant architectural changes.

## Verification

Run applicable checks before reporting completion:

- dotnet build BarberBooking.sln
- dotnet test BarberBooking.IntegrationTests
- dotnet format --verify-no-changes

For frontend changes:

- npm ci
- npm run build

Run integration tests with Docker available.

Never claim that a check passed unless it was executed
successfully. Report failed or skipped checks explicitly.

## Human Oversight

AI-generated changes require developer review.
Explain important decisions and remaining risks.
Do not commit or push changes without developer approval.