'use client';

import { useMemo, useState } from 'react';
import type { Job } from '@/domain/job/job-state';
import {
  selectFilters,
  selectOptimisticPatches,
  useJobsStore,
} from '@/shared/stores/jobs.store';
import { useFilterJobs } from '../features/filter-jobs';
import { useCompleteJob } from '../features/complete-job';

type UseJobsPageParams = {
  initialJobs: Job[];
};

export function useJobsPage({ initialJobs }: UseJobsPageParams) {
  const [jobs, setJobs] = useState(initialJobs);
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const filters = useJobsStore(selectFilters);
  const optimisticPatches = useJobsStore(selectOptimisticPatches);
  const setFilters = useJobsStore((state) => state.setFilters);
  const { value: filterBarValue } = useFilterJobs(filters, setFilters);
  const completeJob = useCompleteJob(() => setJobs((current) => [...current]));

  const filteredJobs = useMemo(() => {
    const patches = new Map(
      optimisticPatches.map((patch) => [patch.jobId, patch.nextStatus]),
    );

    return jobs
      .map((job) => (patches.has(job.id) ? { ...job, status: patches.get(job.id)! } : job))
      .filter((job) => (filters.status === 'all' ? true : job.status === filters.status))
      .filter((job) =>
        filters.search
          ? job.title.toLowerCase().includes(filters.search.toLowerCase())
          : true,
      );
  }, [jobs, filters, optimisticPatches]);

  const totalCompleted = useMemo(
    () => filteredJobs.filter((job) => job.status === 'completed').length,
    [filteredJobs],
  );

  return {
    jobs,
    filteredJobs,
    totalCompleted,
    isCreateOpen,
    setIsCreateOpen,
    filterBarValue,
    completeJob,
  };
}
