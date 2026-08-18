# JobTracker

Multi-tenant roofing job system: office staff create, schedule, and complete jobs. Completing a job writes an outbox message in the same transaction; Hangfire later generates an invoice (Billing) and notifies the customer.

## Quick start

```bash
docker compose up --build
```

- App: http://localhost:3000/jobs
- API: http://localhost:5080/api/jobs
- Hangfire: http://localhost:5080/hangfire

Tenant header used in local/dev: `X-Organization-Id: 11111111-1111-1111-1111-111111111111`

### Without Docker

```bash
# PostgreSQL + schema
psql -U postgres -d jobtracker -f database/schema.sql

cd backend && dotnet run --project src/JobTracker.Api
cd frontend && npm install && JOBS_API_URL=http://localhost:5080 npm run dev
```

## Tests

```bash
cd backend && dotnet test
cd frontend && npm test
cd frontend && npx playwright install && npm run test:e2e
```

E2E expects the API at `http://localhost:5080` and the Next app at `http://localhost:3000`.

## Architecture decisions

- **Reads on the server, writes on Server Actions.** `/jobs` is a Server Component (`server-only`) that loads jobs through a DI use case. Create/complete are mutations only.
- **UI state stays in Zustand.** The job list is server data passed as props. The store holds filters, selection, pagination, sort, and optimistic patches.
- **Job is a real aggregate.** Scheduling in the past, terminal states, and InProgress-only completion are enforced in domain methods, not in controllers.
- **Outbox + Hangfire for at-least-once delivery.** `JobCompletedDomainEvent` is mapped to `JobCompletedIntegrationEvent` in the same EF transaction. Hangfire retries; Billing uses `JobId:CompletedAt` as an idempotency key.
- **Search is a projection.** `SearchAsync` is `AsNoTracking` + `Select` into `JobSearchItem`, with keyset pagination when a cursor is provided.

## Assumptions

- Auth is stubbed via `X-Organization-Id` (multi-tenant column is real).
- SendGrid and invoice PDF generation are interfaces with in-process stubs.
- Local bootstrap uses `EnsureCreated`; production should use EF migrations.

## What I would improve with more time

- Real JWT auth and tenant claim instead of a header
- Durable invoice table in Billing with a unique idempotency constraint
- OpenTelemetry across Next.js, API, and Hangfire
- GitHub Actions running Playwright against docker-compose
