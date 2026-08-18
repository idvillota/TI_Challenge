import type { Job, JobStatus } from '@/domain/job/job-state';

export type JobFilters = {
  status: JobStatus | 'all';
  search: string;
  fromDate: string;
  toDate: string;
};

export type SortConfig = {
  field: keyof Job;
  direction: 'asc' | 'desc';
};

export type Pagination = {
  page: number;
  pageSize: number;
};

type OptimisticPatch = {
  jobId: string;
  previousStatus: JobStatus;
  nextStatus: JobStatus;
};

type JobsUiState = {
  selectedJobIds: string[];
  filters: JobFilters;
  pagination: Pagination;
  sortConfig: SortConfig;
  optimisticPatches: OptimisticPatch[];
};

type JobsUiActions = {
  setFilters: (filters: Partial<JobFilters>) => void;
  setPagination: (pagination: Partial<Pagination>) => void;
  toggleSelectedJob: (jobId: string) => void;
  applyOptimisticStatus: (jobId: string, previousStatus: JobStatus, nextStatus: JobStatus) => void;
  rollbackOptimisticStatus: (jobId: string) => void;
  clearOptimisticPatches: () => void;
};

import { create } from 'zustand';

export const useJobsStore = create<JobsUiState & JobsUiActions>((set) => ({
  selectedJobIds: [],
  filters: { status: 'all', search: '', fromDate: '', toDate: '' },
  pagination: { page: 1, pageSize: 20 },
  sortConfig: { field: 'title', direction: 'asc' },
  optimisticPatches: [],
  setFilters: (filters) => set((state) => ({ filters: { ...state.filters, ...filters } })),
  setPagination: (pagination) =>
    set((state) => ({ pagination: { ...state.pagination, ...pagination } })),
  toggleSelectedJob: (jobId) =>
    set((state) => ({
      selectedJobIds: state.selectedJobIds.includes(jobId)
        ? state.selectedJobIds.filter((id) => id !== jobId)
        : [...state.selectedJobIds, jobId],
    })),
  applyOptimisticStatus: (jobId, previousStatus, nextStatus) =>
    set((state) => ({
      optimisticPatches: [...state.optimisticPatches, { jobId, previousStatus, nextStatus }],
    })),
  rollbackOptimisticStatus: (jobId) =>
    set((state) => ({
      optimisticPatches: state.optimisticPatches.filter((patch) => patch.jobId !== jobId),
    })),
  clearOptimisticPatches: () => set({ optimisticPatches: [] }),
}));

export const selectFilters = (state: JobsUiState) => state.filters;
export const selectPagination = (state: JobsUiState) => state.pagination;
export const selectSortConfig = (state: JobsUiState) => state.sortConfig;
export const selectOptimisticPatches = (state: JobsUiState) => state.optimisticPatches;

export const createFilteredJobsSelector =
  (jobs: Job[]) =>
  (state: JobsUiState): Job[] => {
    const patches = new Map(
      state.optimisticPatches.map((patch) => [patch.jobId, patch.nextStatus]),
    );

    const withOptimistic = jobs.map((job) =>
      patches.has(job.id) ? { ...job, status: patches.get(job.id)! } : job,
    );

    return withOptimistic
      .filter((job) => (state.filters.status === 'all' ? true : job.status === state.filters.status))
      .filter((job) =>
        state.filters.search
          ? job.title.toLowerCase().includes(state.filters.search.toLowerCase())
          : true,
      )
      .filter((job) => {
        if (!state.filters.fromDate && !state.filters.toDate) {
          return true;
        }
        if (!job.scheduledDate) {
          return false;
        }
        const scheduled = job.scheduledDate.slice(0, 10);
        const afterFrom = state.filters.fromDate ? scheduled >= state.filters.fromDate : true;
        const beforeTo = state.filters.toDate ? scheduled <= state.filters.toDate : true;
        return afterFrom && beforeTo;
      })
      .sort((left, right) => {
        const field = state.sortConfig.field;
        const direction = state.sortConfig.direction === 'asc' ? 1 : -1;
        return String(left[field]).localeCompare(String(right[field])) * direction;
      });
  };
