### ADR-003-Update jobs list view

As a front end developer review the current front end implemenation, analyze the list of jobs component and update it, adding a new column to show the contactname in each job.  take into account update the entity framework configuration to add the relationship between job and contact, if is required add a new migration to be able udpate the database structure.

### Acceptance criteria
- Show the contact name column in the list of jobs.
- In case the contact is not finded for an specific job, show a message as contact not found.
