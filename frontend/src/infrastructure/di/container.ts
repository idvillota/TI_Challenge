import { fetchJobs } from '@/infrastructure/api/jobs-api';

export function getContainer() {
  return {
    searchJobsUseCase: {
      execute: fetchJobs,
    },
  };
}
