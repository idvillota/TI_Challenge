'use client';

import { CreateJobModal } from '../../features/create-job';
import { CompleteJobModal } from '../../features/complete-job';
import { FilterBar } from '../../features/filter-jobs';
import { ErrorBoundary } from './error-boundary.component';
import { useJobsPage } from '../../hooks/use-jobs-page.hook';
import type { Job } from '@/domain/job/job-state';

type JobsClientShellProps = {
  initialJobs: Job[];
};

export function JobsClientShell({ initialJobs }: JobsClientShellProps) {
  const {
    filteredJobs,
    totalCompleted,
    isCreateOpen,
    openCreate,
    closeCreate,
    filterBarValue,
    createJob,
    completeJob,
    selectedJob,
  } = useJobsPage({ initialJobs });

  return (
    <section className="mx-auto max-w-6xl p-6">
      <header className="mb-6 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Jobs</h1>
          <p className="text-sm text-gray-600">Completed: {totalCompleted}</p>
        </div>
        <button
          className="rounded bg-blue-600 px-4 py-2 text-white"
          data-testid="open-create-job"
          onClick={openCreate}
          type="button"
        >
          New Job
        </button>
      </header>

      <FilterBar value={filterBarValue}>
        <div className="mb-4 flex flex-wrap gap-3">
          <FilterBar.Search />
          <FilterBar.Status />
          <FilterBar.DateRange />
        </div>
      </FilterBar>

      <ErrorBoundary>
        {filteredJobs.length === 0 ? (
          <p data-testid="jobs-empty">No jobs found.</p>
        ) : (
          <table className="w-full border-collapse" data-testid="jobs-table">
            <thead>
              <tr className="border-b text-left">
                <th className="p-3">Title</th>
                <th className="p-3">Contact</th>
                <th className="p-3">Status</th>
                <th className="p-3">Actions</th>
              </tr>
            </thead>
            <tbody>
              {filteredJobs.map((job) => (
                <tr className="border-b" data-testid="job-row" key={job.id}>
                  <td className="p-3">{job.title}</td>
                  <td className="p-3" data-testid="job-contact-name">
                    {job.contactName ?? 'Contact not found'}
                  </td>
                  <td className="p-3" data-testid="job-status">
                    {job.status}
                  </td>
                  <td className="p-3">
                    {job.status !== 'completed' ? (
                      <button
                        className="rounded border px-3 py-1"
                        data-testid="complete-job-button"
                        onClick={() => completeJob.open(job.id)}
                        type="button"
                      >
                        Complete
                      </button>
                    ) : (
                      <span>Done</span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </ErrorBoundary>

      <CreateJobModal form={createJob} isOpen={isCreateOpen} onClose={closeCreate} />
      <CompleteJobModal
        isOpen={completeJob.isOpen}
        previousStatus={selectedJob?.status ?? 'draft'}
        onClose={completeJob.close}
        onSubmit={completeJob.submit}
      />
    </section>
  );
}
