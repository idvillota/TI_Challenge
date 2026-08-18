# JobTracker Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│ Next.js 15 App Router                                           │
│  app/jobs/page.tsx (RSC + server-only)                          │
│       │ fetch via DI use case (no Server Action for reads)      │
│       ▼ props                                                   │
│  JobsClientShell ('use client', FSD organisms)                  │
│       ├─ Zustand: filters, selection, optimistic patches        │
│       └─ Server Actions: create-job, complete-job               │
│ Cross-cutting FE: error.tsx retry, loading.tsx, ErrorBoundary   │
└────────────────────────────┬────────────────────────────────────┘
                             │ HTTPS + X-Organization-Id
┌────────────────────────────▼────────────────────────────────────┐
│ JobTracker.Api  (auth stub, tenant header, Result → HTTP)       │
│  Controllers → MediatR + FluentValidation pipeline              │
└──────────────┬──────────────────────────────┬───────────────────┘
               ▼                              ▼
        Application                    Domain (Jobs)
        Create/Complete/Search         Job aggregate, Address VO
               │                       JobPhoto via aggregate only
               ▼
        Infrastructure                 PostgreSQL schema `jobs`
        EF + Outbox interceptor        jobs, job_photos, outbox,
        Hangfire poller                processed_messages
               │
               ├─ JobCompletedIntegrationEvent (OHS public contract)
               ▼
        Billing module                 Notifications (SendGrid stub)
        InvoiceGenerationService       ICustomerNotificationService
```

## SOLID (from this codebase)

- **S** — `CreateJobCommandHandler` only coordinates create + persist. Invariants live on `Job`.
- **O** — New completion side-effects are new outbox handlers (`IInvoiceGenerationService`), not edits to `Job.Complete`.
- **L** — Tests substitute `IJobRepository`; handlers do not depend on EF.
- **I** — `ICurrentOrganizationService` is a tenant lookup, not a god-service.
- **D** — Application depends on `IJobRepository` and `IUnitOfWork`, never on `JobsDbContext`.

## GRASP

- **Information Expert** — `Job` owns status and photos, so it validates transitions.
- **Creator** — `Job.Create` / `JobPhoto.Create` (internal) decide identity and defaults.
- **Controller** — `JobsController` translates HTTP to MediatR and returns `Result`.
- **Low Coupling** — Billing depends on `JobCompletedIntegrationEvent`, not `Job`.
- **High Cohesion** — Create/Complete/Search each have command + validator + handler.

## Idempotency

Invoice dispatch stores `processed_messages.idempotency_key = "{JobId}:{CompletedAt:O}"`. Hangfire at-least-once retries become no-ops after the first success.

## Eventual consistency

The HTTP request commits the Completed job and the outbox row together. Billing and email run later. Users see Completed immediately; the invoice appears when the worker runs.

## Bounded context + Open Host Service

Jobs does not reference Billing’s tables. It publishes a versioned integration event from `JobTracker.Modules.Jobs.IntegrationEvents`. That project is the OHS: other modules consume the contract, not the Jobs domain model.

## GoF patterns

| Pattern | Where | Problem solved |
|---------|-------|----------------|
| Repository | `IJobRepository` + partial `JobRepository` | Persistence behind a domain port |
| Unit of Work | `IUnitOfWork` + outbox interceptor | One transaction for aggregate + outbox |
| Mediator | MediatR | Controllers do not know handlers |
| Observer | Domain events → outbox | React to completion without coupling |
| State | `Job` status methods / TS `transitionJob` | Illegal transitions fail in domain/types |
| Command | `CreateJobCommand`, `CompleteJobCommand` | Use cases as values |
| Builder | `QueryBuilder<T>` | Typed, narrowing query construction |
| Strategy | FluentValidation validators | Per-command validation without if-chains |
