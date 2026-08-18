'use client';

import { useMemo } from 'react';
import type { JobFilters } from '@/shared/stores/jobs.store';

export function useFilterJobs(
  filters: JobFilters,
  setFilters: (filters: Partial<JobFilters>) => void,
) {
  const value = useMemo(
    () => ({
      filters,
      onStatusChange: (status: JobFilters['status']) => setFilters({ status }),
      onSearchChange: (search: string) => setFilters({ search }),
      onDateRangeChange: (range: { fromDate: string; toDate: string }) => setFilters(range),
    }),
    [filters, setFilters],
  );

  return { value };
}
