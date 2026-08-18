import 'server-only';
import { Suspense } from 'react';
import { getContainer } from '@/infrastructure/di/container';
import { JobsClientShell } from '@/presentation/views/jobs';

export const dynamic = 'force-dynamic';

function JobsListSkeleton() {
  return <div className="mx-auto max-w-6xl animate-pulse space-y-3 p-6" data-testid="jobs-skeleton" />;
}

async function JobsList() {
  const { searchJobsUseCase } = getContainer();
  const result = await searchJobsUseCase.execute();
  return <JobsClientShell initialJobs={result.items} />;
}

export default function JobsPage() {
  return (
    <Suspense fallback={<JobsListSkeleton />}>
      <JobsList />
    </Suspense>
  );
}
