import 'server-only';
import { Suspense } from 'react';
import { getContainer } from '@/infrastructure/di/container';
import { ContactsClientShell } from '@/presentation/views/contacts';

export const dynamic = 'force-dynamic';

function ContactsListSkeleton() {
  return <div className="mx-auto max-w-6xl animate-pulse space-y-3 p-6" data-testid="contacts-skeleton" />;
}

async function ContactsList() {
  const { searchContactsUseCase } = getContainer();
  const result = await searchContactsUseCase.execute();
  return <ContactsClientShell initialContacts={result.items} />;
}

export default function ContactsPage() {
  return (
    <Suspense fallback={<ContactsListSkeleton />}>
      <ContactsList />
    </Suspense>
  );
}
