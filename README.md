# BarberBooking

BarberBooking is a full-stack web application that simplifies appointment booking for barbershops and their customers.

Customers can discover barbershops, browse services, select a barber and book an available appointment. Shop owners can manage their services, barbers, working hours and appointments through a dedicated dashboard.

## Features

### Customers

- Account registration and authentication
- Barbershop discovery and search
- Service and barber selection
- Dynamic appointment availability
- Appointment booking and cancellation
- Personal booking history

### Shop Owners

- Shop management
- Service management, including pricing and duration
- Barber management
- Weekly working schedules
- Time-off management
- Appointment overview and cancellation

### Backend Engineering

- Onion Architecture
- RESTful API
- JWT authentication and refresh token rotation
- Role-based authorization
- Owner-scoped resource access
- Database-level prevention of overlapping appointments
- Time zone-aware appointment scheduling
- Rate limiting
- Structured logging and exception handling
- Automated integration testing

## Technology Stack

| Area | Technologies |
|---|---|
| Backend | C#, .NET 9, ASP.NET Core Web API |
| Frontend | React, JavaScript, Vite, CSS |
| Database | PostgreSQL, Entity Framework Core |
| Authentication | ASP.NET Core Identity, JWT, Refresh Tokens |
| Testing | xUnit, Testcontainers |
| DevOps | Docker, Docker Compose, GitHub Actions, Kubernetes |
| API Documentation | Swagger / OpenAPI |
| Logging | Serilog |

## Architecture

The application consists of three main services:

```text
Browser
   |
   v
React / Nginx
   |
   | REST API
   v
ASP.NET Core Web API
   |
   | Entity Framework Core
   v
PostgreSQL
```

The backend follows Onion Architecture, separating domain logic, application use cases, infrastructure implementations and API endpoints.

## Project Structure

```text
BarberBooking/
├── BarberBooking.Domain/
├── BarberBooking.Application/
├── BarberBooking.Infrastructure/
├── BarberBooking.WebApi/
├── BarberBooking.IntegrationTests/
├── barberbooking-frontend/
├── docs/
├── k8s/
├── .github/workflows/
├── docker-compose.yml
└── BarberBooking.sln
```

- **Domain:** Core entities and business rules.
- **Application:** Use cases, DTOs, interfaces and application abstractions.
- **Infrastructure:** Database access, authentication and service implementations.
- **WebApi:** HTTP controllers, middleware and dependency configuration.
- **IntegrationTests:** Automated tests using a real PostgreSQL instance.
- **Frontend:** React-based customer and owner interfaces.

## Appointment Scheduling

Appointment availability is calculated dynamically based on:

- The barber's weekly working hours
- The selected service duration
- Existing confirmed appointments
- Scheduled time off
- Booking time restrictions

Available start times are generated in 15-minute intervals.

Appointments are stored in UTC, while customers select and view appointment times in the configured local time zone (`Europe/Skopje`).

### Preventing Double Bookings

Checking availability before saving an appointment is not sufficient when multiple customers attempt to book simultaneously.

BarberBooking uses a PostgreSQL exclusion constraint to prevent overlapping confirmed appointments for the same barber at the database level.

If conflicting requests occur, one booking can succeed while the conflicting request receives an HTTP `409 Conflict` response.

An integration test verifies this concurrent booking scenario.

## Running Locally

### Prerequisites

- Git
- Docker Desktop with Docker Compose

The .NET 9 SDK is required when building or running tests outside Docker.

### 1. Clone the repository

```bash
git clone https://github.com/bojanzavojchevski/BarberBooking.git
cd BarberBooking
```

### 2. Configure environment variables

Create a `.env.compose` file in the repository root:

```env
POSTGRES_PASSWORD=REPLACE_WITH_DATABASE_PASSWORD
JWT_SIGNING_KEY=REPLACE_WITH_LONG_RANDOM_SIGNING_KEY
REFRESH_TOKEN_PEPPER=REPLACE_WITH_RANDOM_PEPPER
DEV_SEED_KEY=REPLACE_WITH_RANDOM_DEV_SEED_KEY
```

Replace all placeholders with your own development secrets. Use a sufficiently long, randomly generated JWT signing key.

The `.env.compose` file is ignored by Git and must not be committed.

### 3. Start the application

```bash
docker compose --env-file .env.compose up -d --build
```

Docker Compose builds and starts the frontend, backend and PostgreSQL services. Database migrations and application role initialization are performed during backend startup.

### 4. Access the application

| Service | Address |
|---|---|
| Frontend | http://localhost:3000 |
| Backend API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| Readiness check | http://localhost:8080/health/ready |
| PostgreSQL | localhost:5433 |

### 5. Configure a demo shop

On a fresh database, provision an owner account using the development-only endpoint:

```text
POST /api/dev/seed/owner
```

Provide the configured development seed key through the `X-Dev-Seed-Key` request header, together with an email and a password that satisfies the application's password requirements.

This can be done through Swagger.

After creating the owner account:

1. Sign in through the frontend.
2. Create a shop from the owner dashboard.
3. Add services and barbers.
4. Configure barber working hours.
5. Register a separate customer account.
6. Discover the shop and book an appointment.

The owner provisioning endpoint is restricted to the Development environment and requires the configured seed key.

### Stop the application

```bash
docker compose --env-file .env.compose down
```

PostgreSQL data persists in a named Docker volume.

## Testing

With Docker running, execute:

```bash
dotnet test
```

The integration tests use Testcontainers to create isolated PostgreSQL databases.

Test coverage includes:

- Customer registration and validation
- Duplicate account registration
- Customer role assignment
- Refresh token rotation and reuse detection
- Public catalog behavior
- Concurrent appointment booking

## Continuous Integration and Deployment

GitHub Actions is configured to:

- Restore dependencies
- Build the backend
- Run integration tests
- Install frontend dependencies
- Build the frontend
- Verify .NET code formatting
- Build and publish Docker images

Kubernetes deployment manifests are available in the `k8s/` directory, including application deployments, services, PostgreSQL persistent storage and Ingress configuration.

Docker Compose is the recommended way to run the application locally.

## Security

The application implements authentication, authorization, password validation, refresh token rotation, rate limiting and owner-scoped resource access.

Sensitive configuration is supplied through environment variables, .NET User Secrets or deployment-specific secret management.

The provided Docker Compose configuration is intended for local development, rather than a production deployment.

## Future Improvements

- Appointment reminders and notifications
- Appointment rescheduling
- Improved owner dashboard and calendar views
- Booking analytics
- Expanded automated test coverage
- Production deployment

## Documentation

Additional development notes and booking design documentation are available in the [docs](docs/) directory.

## Author

**Bojan Zavojchevski**

Computer Science and Engineering student at FINKI, Skopje.

[GitHub](https://github.com/bojanzavojchevski) · [LinkedIn](https://www.linkedin.com/in/bojan-zavojchevski/)