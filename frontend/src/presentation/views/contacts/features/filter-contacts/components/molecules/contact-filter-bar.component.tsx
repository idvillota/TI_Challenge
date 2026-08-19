'use client';

import { createContext, useContext, type ReactNode } from 'react';
import type { ContactFilters } from '@/shared/stores/contacts.store';

type FilterBarContextValue = {
  filters: ContactFilters;
  onIdChange: (id: string) => void;
};

const FilterBarContext = createContext<FilterBarContextValue | null>(null);

function useFilterBarContext() {
  const context = useContext(FilterBarContext);
  if (!context) {
    throw new Error('FilterBar compound components must be used within FilterBar');
  }
  return context;
}

function Root({ children, value }: { children: ReactNode; value: FilterBarContextValue }) {
  return <FilterBarContext.Provider value={value}>{children}</FilterBarContext.Provider>;
}

function Id() {
  const { filters, onIdChange } = useFilterBarContext();
  return (
    <input
      aria-label="Filter contacts by id"
      className="rounded border px-3 py-2"
      data-testid="filter-contact-id"
      placeholder="Filter by id"
      value={filters.id}
      onChange={(event) => onIdChange(event.target.value)}
    />
  );
}

export const FilterBar = Object.assign(Root, { Id });
