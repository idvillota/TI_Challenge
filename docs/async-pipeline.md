# Async Pipeline

## Domain events vs integration events

Domain events (`JobCreatedDomainEvent`, `JobCompletedDomainEvent`) stay inside the Jobs module. They are facts about the aggregate, raised by `Job` itself, and they never leak EF or HTTP types.

Integration events (`JobCompletedIntegrationEvent`) are the public language of other bounded contexts. Billing and Notifications may consume that contract without referencing `JobTracker.Modules.Jobs.Domain`.

## Outbox (at-least-once)

`InsertOutboxMessagesInterceptor` runs in `SavingChangesAsync`. The Completed integration event is inserted in the **same** `SaveChanges` as the job row. If the process dies after commit, the row is still in `outbox_messages` with `processed_on IS NULL`. Hangfire will pick it up again. That is at-least-once: you may process twice, you will not lose the message after a successful business commit.

## Idempotency

`JobCompletedIntegrationEvent.IdempotencyKey` is `JobId + CompletedAt`. The worker writes that key to `jobs.processed_messages` before considering the message done. A retry finds the key and skips invoice/email.

See also `docs/database.md` for when to denormalize vs sync with events.
