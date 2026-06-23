# JobTracker Architecture

```
Browser
  └─ Next.js App Router (/jobs)
       ├─ Server Component (fetch jobs via DI use case)
       ├─ Client FSD slices (create/filter/complete)
       └─ Zustand (UI state only)

API (JobTracker.Api)
  └─ MediatR
       ├─ Commands (CreateJob, CompleteJob)
       └─ Queries (SearchJobs)

Jobs Module
  ├─ Domain (Job aggregate, Address VO, domain events)
  ├─ Application (CQRS handlers, FluentValidation)
  ├─ Infrastructure (EF Core, Outbox, Hangfire)
  └─ IntegrationEvents (public cross-module contracts)

PostgreSQL (jobs schema)
  └─ outbox_messages

Hangfire Worker
  ├─ Invoice generation (Billing bounded context)
  └─ Customer notification (SendGrid)
```

## SOLID Examples

- **S**: `CreateJobCommandHandler` only orchestrates job creation.
- **O**: New job transitions extend aggregate methods without changing handlers.
- **L**: `IJobRepository` implementations are substitutable in handlers/tests.
- **I**: `ICurrentOrganizationService` isolates tenant resolution from handlers.
- **D**: Application depends on `IJobRepository`, not EF Core.

## GRASP

- **Information Expert**: `Job` aggregate enforces scheduling/completion rules.
- **Controller**: `JobsController` routes HTTP to MediatR, no domain logic.
- **Low Coupling**: Billing consumes `JobCompletedIntegrationEvent`, not `Job` entity.

## GoF Patterns

| Pattern | Location | Problem |
|---------|----------|---------|
| Repository | `IJobRepository` | Persistence abstraction |
| Mediator | MediatR | Decouple API from handlers |
| Observer | Domain events | React to state changes |
| State | `Job` status machine | Valid transitions |
| Command | CQRS commands | Encapsulate use cases |
