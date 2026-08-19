import { fetchJobs } from '@/infrastructure/api/jobs-api';
import { fetchContacts } from '@/infrastructure/api/contacts-api';

export function getContainer() {
  return {
    searchJobsUseCase: {
      execute: fetchJobs,
    },
    searchContactsUseCase: {
      execute: fetchContacts,
    },
  };
}
