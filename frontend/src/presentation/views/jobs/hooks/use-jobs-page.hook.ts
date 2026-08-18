'use client';

import { useCallback, useEffect, useMemo, useState } from 'react';
import { useRouter } from 'next/navigation';
import type { Job } from '@/domain/job/job-state';
import {
  createFilteredJobsSelector,
  selectFilters,
  useJobsStore,
} from '@/shared/stores/jobs.store';
import { useCreateJob } from '../features/create-job';
import { useFilterJobs } from '../features/filter-jobs';
import { useCompleteJob } from '../features/complete-job';

type UseJobsPageParams = {
  initialJobs: Job[];
};

export function useJobsPage({ initialJobs }: UseJobsPageParams) {
  const router = useRouter();
  const [jobs, setJobs] = useState(initialJobs);
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const filters = useJobsStore(selectFilters);
  const setFilters = useJobsStore((state) => state.setFilters);
  const { value: filterBarValue } = useFilterJobs(filters, setFilters);

  useEffect(() => {
    setJobs(initialJobs);
  }, [initialJobs]);

  const createJob = useCreateJob(() => {
    setIsCreateOpen(false);
    router.refresh();
  });

  const completeJob = useCompleteJob((jobId) => {
    setJobs((current) =>
      current.map((job) => (job.id === jobId ? { ...job, status: 'completed' } : job)),
    );
    router.refresh();
  });

  const filteredJobsSelector = useMemo(() => createFilteredJobsSelector(jobs), [jobs]);
  const filteredJobs = useJobsStore(filteredJobsSelector);

  const selectedJob = jobs.find((job) => job.id === completeJob.selectedJobId);
  const closeCreate = useCallback(() => setIsCreateOpen(false), []);
  const openCreate = useCallback(() => setIsCreateOpen(true), []);

  const totalCompleted = useMemo(
    () => filteredJobs.filter((job) => job.status === 'completed').length,
    [filteredJobs],
  );

  return {
    filteredJobs,
    totalCompleted,
    isCreateOpen,
    openCreate,
    closeCreate,
    filterBarValue,
    createJob,
    completeJob,
    selectedJob,
  };
}
