### Spec ADR-001-contacts-jobs.md

As a backend developer review the current project solution, review the create and search functionality for job entity, then create a new crud functionality for the new entity Contact, using the same architecture and same principles.
Then  contact organization have this properties:
`Id`, `OrganizationId`, `FullName`, `Email`, `Phone`, `IsArchived`

### Aceptance Criteria
- Post endpoint to be able create Contacts.
- GetAll endpoint to get a list of contacts.
- GetById endpoint to be able filter a contact by Id.
- Implement unit tests to grant validate the correct functionality and the business rules defined in the Domain project.
