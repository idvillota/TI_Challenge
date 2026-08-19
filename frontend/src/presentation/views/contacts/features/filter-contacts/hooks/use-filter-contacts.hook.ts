'use client';

import { useMemo } from 'react';
import type { ContactFilters } from '@/shared/stores/contacts.store';

export function useFilterContacts(
  filters: ContactFilters,
  setFilters: (filters: Partial<ContactFilters>) => void,
) {
  const value = useMemo(
    () => ({
      filters,
      onIdChange: (id: string) => setFilters({ id }),
    }),
    [filters, setFilters],
  );

  return { value };
}
