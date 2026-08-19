'use client';

import { useCallback, useEffect, useMemo, useState } from 'react';
import { useRouter } from 'next/navigation';
import type { Contact } from '@/domain/contact/contact';
import {
  createFilteredContactsSelector,
  selectContactFilters,
  useContactsStore,
} from '@/shared/stores/contacts.store';
import { useCreateContact } from '../features/create-contact';
import { useFilterContacts } from '../features/filter-contacts';

type UseContactsPageParams = {
  initialContacts: Contact[];
};

export function useContactsPage({ initialContacts }: UseContactsPageParams) {
  const router = useRouter();
  const [contacts, setContacts] = useState(initialContacts);
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const filters = useContactsStore(selectContactFilters);
  const setFilters = useContactsStore((state) => state.setFilters);
  const { value: filterBarValue } = useFilterContacts(filters, setFilters);

  useEffect(() => {
    setContacts(initialContacts);
  }, [initialContacts]);

  const createContact = useCreateContact(() => {
    setIsCreateOpen(false);
    router.refresh();
  });

  const filteredContactsSelector = useMemo(
    () => createFilteredContactsSelector(contacts),
    [contacts],
  );
  const filteredContacts = useContactsStore(filteredContactsSelector);

  const closeCreate = useCallback(() => setIsCreateOpen(false), []);
  const openCreate = useCallback(() => setIsCreateOpen(true), []);

  return {
    filteredContacts,
    isCreateOpen,
    openCreate,
    closeCreate,
    filterBarValue,
    createContact,
  };
}
