# Denormalization vs integration events

The Jobs module stores `customer_id`, not the customer name. That is the normalized default: Contacts (or CRM) owns the customer, Jobs only stores a reference. A join at read time is correct when the name must be accurate and job lists are small enough that a keyed lookup (or a Contacts API call) is cheap.

Denormalize `customer_name` onto `jobs.jobs` when the jobs table is read-heavy and the name is display-only. A dispatcher dashboard that searches 50k rows cannot afford a cross-module join on every keystroke. Copying the name at `JobCreated` time makes the list query tenant-local, index-friendly, and cacheable. The trade-off is stale data: if the customer marries and changes name, Jobs shows the old value until something refreshes it.

Use integration events when you need that refresh without coupling schemas. Contacts publishes `CustomerRenamedIntegrationEvent`; Jobs updates its copy asynchronously. The same pattern already exists for completion: Jobs publishes `JobCompletedIntegrationEvent`, Billing creates an invoice, Notifications sends mail. Neither Billing nor Notifications reads the Jobs tables. That is eventual consistency: the job is Completed immediately, the invoice appears seconds later, and retries are safe because the idempotency key is `JobId + CompletedAt`.

Do not denormalize when the copied field is used for billing, legal identity, or anything that must match the source of truth. Do not join across bounded contexts from a Jobs query just to avoid an event — that reintroduces a runtime dependency on another module’s schema and breaks independent deployability.

Consistency trade-off, in one line: denormalized columns optimize read latency and accept stale copies; integration events preserve module autonomy and accept a short window where Job, Invoice, and Email disagree.
