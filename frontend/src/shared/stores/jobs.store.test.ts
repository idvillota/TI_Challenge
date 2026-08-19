import { describe, expect, it } from 'vitest';
import { createFilteredJobsSelector, useJobsStore } from '@/shared/stores/jobs.store';
import type { Job } from '@/domain/job/job-state';

const jobs: Job[] = [
  {
    id: 'job-1',
    title: 'Roof leak',
    description: '',
    status: 'scheduled',
    customerId: 'c1',
    contactName: 'Dana Reyes',
    photoCount: 0,
  },
  {
    id: 'job-2',
    title: 'Gutter',
    description: '',
    status: 'completed',
    customerId: 'c1',
    contactName: null,
    photoCount: 1,
  },
];

describe('useJobsStore', () => {
  it('applies and rolls back optimistic updates', () => {
    useJobsStore.setState({ optimisticPatches: [] });

    useJobsStore.getState().applyOptimisticStatus('job-1', 'scheduled', 'completed');
    expect(useJobsStore.getState().optimisticPatches).toHaveLength(1);

    useJobsStore.getState().rollbackOptimisticStatus('job-1');
    expect(useJobsStore.getState().optimisticPatches).toHaveLength(0);
  });

  it('derives filtered jobs from a selector, not useEffect', () => {
    useJobsStore.setState({
      filters: { status: 'scheduled', search: '', fromDate: '', toDate: '' },
      optimisticPatches: [],
    });

    const filtered = createFilteredJobsSelector(jobs)(useJobsStore.getState());
    expect(filtered).toHaveLength(1);
    expect(filtered[0]?.id).toBe('job-1');
  });

  it('applies optimistic status inside the filtered selector', () => {
    useJobsStore.setState({
      filters: { status: 'completed', search: '', fromDate: '', toDate: '' },
      optimisticPatches: [{ jobId: 'job-1', previousStatus: 'scheduled', nextStatus: 'completed' }],
    });

    const filtered = createFilteredJobsSelector(jobs)(useJobsStore.getState());
    expect(filtered.map((job) => job.id).sort()).toEqual(['job-1', 'job-2']);
  });
});
