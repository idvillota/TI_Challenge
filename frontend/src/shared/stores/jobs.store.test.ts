import { describe, expect, it } from 'vitest';
import { useJobsStore } from '@/shared/stores/jobs.store';

describe('useJobsStore', () => {
  it('applies and rolls back optimistic updates', () => {
    useJobsStore.setState({ optimisticPatches: [] });

    useJobsStore.getState().applyOptimisticStatus('job-1', 'scheduled', 'completed');
    expect(useJobsStore.getState().optimisticPatches).toHaveLength(1);

    useJobsStore.getState().rollbackOptimisticStatus('job-1');
    expect(useJobsStore.getState().optimisticPatches).toHaveLength(0);
  });
});
