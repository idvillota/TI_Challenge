# Async Pipeline

## Domain Events vs Integration Events

- **Domain events** (`JobCompletedDomainEvent`) stay inside the Jobs module and represent business facts for in-process reactions.
- **Integration events** (`JobCompletedIntegrationEvent`) are public contracts for other bounded contexts (Billing, Notifications).

## Outbox Pattern (At-Least-Once)

The `InsertOutboxMessagesInterceptor` writes outbox rows in the **same transaction** as aggregate persistence. If the app crashes after commit, Hangfire can still process the message later.

## Idempotency

Invoice and notification handlers use an idempotency key of `JobId + CompletedAt`. Duplicate deliveries are ignored safely.

## Denormalization vs Integration Events

Denormalize customer name into `jobs` when read latency dominates and slightly stale names are acceptable (dashboards, search cards). Prefer integration events when multiple bounded contexts must stay loosely coupled and can tolerate eventual consistency. Denormalization optimizes reads but increases sync complexity; events optimize autonomy at the cost of temporary inconsistency across modules.
