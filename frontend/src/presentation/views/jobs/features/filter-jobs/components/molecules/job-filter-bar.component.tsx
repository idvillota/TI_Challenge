'use client';

import { createContext, useContext, type ReactNode } from 'react';
import type { JobFilters } from '@/shared/stores/jobs.store';

type FilterBarContextValue = {
  filters: JobFilters;
  onStatusChange: (status: JobFilters['status']) => void;
  onSearchChange: (search: string) => void;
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

function Status() {
  const { filters, onStatusChange } = useFilterBarContext();
  return (
    <select
      aria-label="Filter by status"
      className="rounded border px-3 py-2"
      data-testid="filter-status"
      value={filters.status}
      onChange={(event) => onStatusChange(event.target.value as JobFilters['status'])}
    >
      <option value="all">All</option>
      <option value="draft">Draft</option>
      <option value="scheduled">Scheduled</option>
      <option value="inProgress">In Progress</option>
      <option value="completed">Completed</option>
      <option value="cancelled">Cancelled</option>
    </select>
  );
}

function Search() {
  const { filters, onSearchChange } = useFilterBarContext();
  return (
    <input
      aria-label="Search jobs"
      className="rounded border px-3 py-2"
      data-testid="filter-search"
      placeholder="Search jobs"
      value={filters.search}
      onChange={(event) => onSearchChange(event.target.value)}
    />
  );
}

export const FilterBar = Object.assign(Root, { Status, Search });
