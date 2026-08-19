'use client';

import { CreateContactModal } from '../../features/create-contact';
import { FilterBar } from '../../features/filter-contacts';
import { useContactsPage } from '../../hooks/use-contacts-page.hook';
import type { Contact } from '@/domain/contact/contact';

type ContactsClientShellProps = {
  initialContacts: Contact[];
};

export function ContactsClientShell({ initialContacts }: ContactsClientShellProps) {
  const {
    filteredContacts,
    isCreateOpen,
    openCreate,
    closeCreate,
    filterBarValue,
    createContact,
  } = useContactsPage({ initialContacts });

  return (
    <section className="mx-auto max-w-6xl p-6">
      <header className="mb-6 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Contacts</h1>
          <p className="text-sm text-gray-600">{filteredContacts.length} contacts</p>
        </div>
        <button
          className="rounded bg-blue-600 px-4 py-2 text-white"
          data-testid="open-create-contact"
          onClick={openCreate}
          type="button"
        >
          New Contact
        </button>
      </header>

      <FilterBar value={filterBarValue}>
        <div className="mb-4 flex flex-wrap gap-3">
          <FilterBar.Id />
        </div>
      </FilterBar>

      {filteredContacts.length === 0 ? (
        <p data-testid="contacts-empty">No contacts found.</p>
      ) : (
        <table className="w-full border-collapse" data-testid="contacts-table">
          <thead>
            <tr className="border-b text-left">
              <th className="p-3">Name</th>
              <th className="p-3">Email</th>
              <th className="p-3">Phone</th>
              <th className="p-3">Id</th>
            </tr>
          </thead>
          <tbody>
            {filteredContacts.map((contact) => (
              <tr className="border-b" data-testid="contact-row" key={contact.id}>
                <td className="p-3">{contact.fullName}</td>
                <td className="p-3">{contact.email}</td>
                <td className="p-3">{contact.phone}</td>
                <td className="p-3 font-mono text-xs">{contact.id}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <CreateContactModal form={createContact} isOpen={isCreateOpen} onClose={closeCreate} />
    </section>
  );
}
