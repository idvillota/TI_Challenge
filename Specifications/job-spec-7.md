## Context


JobTracker ships. Two weeks later, office staff complain: every job stores a raw `customer_id` that points at nothing, so crews call the wrong number and invoices go to stale emails.



Product decides to introduce **Contacts**: the roofing company's book of people (homeowners, property managers, adjusters, suppliers). A Contact has `Id`, `OrganizationId`, `FullName`, `Email`, `Phone`, `IsArchived`. Contacts are owned by a different squad; they will expose whatever public contract you ask for.



Every job must be linked to exactly one Contact (the customer). The jobs table view must show the contact name and phone without a network waterfall, and it must stay correct when contacts change.



## What you produce in 30 minutes



Three artifacts, in this order. Do not start coding before artifact 1 exists.



1. **`ADR-001-contacts-jobs.md`** (max 15 lines): the relationship decision, the option you rejected, and the one consequence you are accepting. Timestamp it when you write it.

2. **The narrowest vertical slice that makes the decision real.** You choose what that is. Candidate examples: the `Job.LinkContact(...)` domain method plus its invariants, the `ContactSnapshot` value object plus its EF configuration, the integration event contract, the migration. Compiling matters more than completeness.

3. **Five test stubs**, named after the five scenarios below, wired into the existing test projects. At least two must actually run (red is acceptable, not compiling is not).



Announce out loud what you are cutting and why. Silent cuts score as omissions; declared cuts score as triage.



## The decision you must make



You are choosing how the Jobs aggregate relates to the Contacts context. Three defensible paths, none free:



| Option                                               | Shape                                                                                                                                                                       | What it buys                                                               | What it costs                                                                                                                  |

| ---------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------ |

| **A. Contact as an entity inside the Job aggregate** | Job owns Contact rows                                                                                                                                                       | Single transaction, trivial reads                                          | Two aggregates in one consistency boundary; a contact edited from the Contacts screen locks jobs; duplicate people across jobs |

| **B. Reference by id only**                          | Job holds `ContactId`; every read joins or calls Contacts                                                                                                                   | Clean boundary, one source of truth                                        | Cross-schema join or an N+1 at the list endpoint; contact rename silently rewrites the history of closed jobs                  |

| **C. Reference by id plus an immutable snapshot**    | Job holds `ContactId` and a `ContactSnapshot` value object; Contacts publishes `ContactUpdatedIntegrationEvent`; a handler refreshes the snapshot on non-terminal jobs only | Fast list reads, historical accuracy on closed jobs, no shared transaction | Eventual consistency window; an idempotent handler you now have to own; a second write path into Jobs                          |



State which you picked. Then answer these two, in the ADR or out loud:



- Which **context mapping** pattern governs the Jobs to Contacts relationship in your choice (ACL, OHS, Published Language, Customer-Supplier, Conformist), and who is upstream.

- Whether contact linkage is a **domain event** or an **integration event** concern, and why the distinction is not cosmetic here.



## Constraints (non-negotiable, they shape the decision)



- Multi-tenant: a Job may never link a Contact from another `OrganizationId`. This is a domain invariant, not a controller check.

- The jobs list endpoint stays a single read-optimized query. No per-row lookup.

- Terminal jobs (Completed, Cancelled) must show the contact data **as it was when the job closed**.

- Failures return `Result<T>`. No exceptions for control flow.

- Reuse what you already built: outbox, `Result`, `ValueObject`, your repository split.



## Gherkin scenarios



The candidate receives these verbatim. They are the acceptance surface for artifact 3.



```gherkin

Feature: Contact linkage on Jobs

  As office staff at a roofing company

  I want every job to carry the right customer contact

  So that crews call the right person and invoices reach the right inbox



  Background:

   Given an organization "Northline Roofing" with id "org-1"

   And an organization "Summit Exteriors" with id "org-2"

   And a contact "Dana Reyes" with id "contact-1" in organization "org-1"

     | email           | phone        |

     | dana@northl.com | 555-0101     |



  Scenario: Linking an existing contact when the job is created

   Given I am authenticated in organization "org-1"

   When I create a job "Ridge vent replacement" linked to contact "contact-1"

   Then the command returns a successful Result with the new job id

   And the job exposes contact id "contact-1"

   And the jobs list row for that job shows "Dana Reyes" and "555-0101"

     without issuing an additional query per row



  Scenario: Rejecting a contact that belongs to another tenant

   Given a contact "Marcus Hale" with id "contact-2" in organization "org-2"

   And I am authenticated in organization "org-1"

   When I create a job "Gutter repair" linked to contact "contact-2"

   Then the command returns a failed Result with error code "job.contact.cross_tenant"

   And no job row is persisted

   And no domain event is raised



  Scenario: Rejecting a contact that does not exist

   Given I am authenticated in organization "org-1"

   When I create a job "Skylight install" linked to contact "contact-404"

   Then the command returns a failed Result with error code "job.contact.not_found"

   And the failure is returned as a Result, not thrown as an exception

   And the transaction leaves no partial write behind



  Scenario: A contact rename reaches active jobs and stops at closed ones

   Given a job "Ridge vent replacement" in status "InProgress" linked to contact "contact-1"

   And a job "Chimney flashing" in status "Completed" linked to contact "contact-1"

   When contact "contact-1" is renamed to "Dana Reyes-Cole" in the Contacts module

   Then within the eventual consistency window the "InProgress" job shows "Dana Reyes-Cole"

   And the "Completed" job still shows "Dana Reyes"

   And redelivering the same integration event twice leaves both jobs unchanged



  Scenario: Archiving a contact that still has active jobs

   Given a job "Ridge vent replacement" in status "Scheduled" linked to contact "contact-1"

   When I archive contact "contact-1"

   Then the archive operation returns a failed Result with error code "contact.archive.has_active_jobs"

   And the response names the blocking jobs

   And archiving succeeds once every linked job is Completed or Cancelled

   And the completed jobs keep showing "Dana Reyes"

```



Note for the candidate: scenario 5 crosses a module boundary in the opposite direction. How Contacts learns that active jobs exist is itself part of the decision you made in the ADR.



---



# Interviewer section (not shared with the candidate)



## Checkpoints



Do not interrupt. Screenshot the editor at each mark.



| Minute | Expected on screen                                       | Missing means                                                              |

| ------ | -------------------------------------------------------- | -------------------------------------------------------------------------- |

| 5      | ADR written, option chosen                               | Decision paralysis; they are exploring instead of committing               |

| 15     | Domain slice compiles; invariant for cross-tenant exists | They started with plumbing (controllers, DTOs, DI) instead of the boundary |

| 25     | Integration event contract or explicit written cut       | They are gold-plating one layer                                            |

| 30     | Five named test stubs, two running                       | They cannot decompose acceptance criteria into test surface                |



## Velocity scoring (15 points, scored separately from the take-home total)



| Dimension            | Points | Excellent                                                                                              | Insufficient                                                                     |

| -------------------- | ------ | ------------------------------------------------------------------------------------------------------ | -------------------------------------------------------------------------------- |

| **Decision latency** | 4      | Commits to an option in under 5 minutes and names the rejected one                                     | Still weighing options at minute 12, or picks instantly with no trade-off stated |

| **Throughput**       | 4      | Three artifacts present and compiling at minute 30                                                     | One artifact, or code that does not build                                        |

| **Rework rate**      | 3      | At most one reversal, and it was triggered by new information                                          | Repeated rewrites of the same file; churn without new information                |

| **Scope triage**     | 3      | Declares cuts out loud, cuts the right things (UI, mappers, validation breadth) and keeps the boundary | Cuts the invariant or the event contract to finish the mapper                    |

| **Reuse**            | 1      | Extends existing outbox, `Result`, `ValueObject`                                                       | Reimplements primitives they already wrote                                       |



Velocity is not typing speed. A candidate who writes 40 lines that settle the boundary outscores one who writes 400 lines of CRUD.



## What separates the top decile



- Picks **C** and can say why **B** is still right for a system where contact history does not matter. Option choice alone is not the signal; the conditional is.

- Names the snapshot for what it is: a value object holding a **fact at a point in time**, not a cache. That reframing is the whole DDD insight in this exercise.

- Notices that scenario 5 inverts the dependency and refuses to let Contacts query the jobs schema. Reaches for a published contract, a policy check via the Jobs OHS, or a soft-archive with compensation.

- Puts the idempotency key on the `ContactUpdated` handler without being asked (contact id plus event version or occurred-on), because they already did it for the invoice handler in Part 3.

- Asks one clarifying question about terminal-state semantics before writing the ADR, then stops asking.



## Red flags



- Adds a `Contact` navigation property to the `Job` entity and calls it done. This is Option A wearing Option B's clothes: the aggregate boundary is gone and the transaction now spans two contexts.

- Reaches for a cross-schema `JOIN` at the list endpoint and defends it with "PostgreSQL is fast". Schema-per-context isolation was their own design choice in Part 3; they just broke it for convenience.

- Solves the eventual consistency window by making the contact update synchronous.

- Writes five test stubs with no assertions and calls the scenarios covered.

- Cannot articulate a difference between domain event and integration event under time pressure, despite having explained it in the take-home. That gap between the written answer and the reflex is exactly what a timeboxed session surfaces.

 