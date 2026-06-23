'use client';

import { useCompleteJob } from '../../hooks/use-complete-job.hook';
import type { JobStatus } from '@/domain/job/job-state';

type CompleteJobModalProps = {
  previousStatus: JobStatus;
};

export function CompleteJobModal({ previousStatus }: CompleteJobModalProps) {
  const { isOpen, close, submit } = useCompleteJob(() => undefined);

  if (!isOpen) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40" data-testid="complete-job-modal">
      <div className="rounded-lg bg-white p-6 shadow-lg">
        <h2 className="mb-4 text-xl font-semibold">Complete Job</h2>
        <button
          className="rounded bg-green-600 px-4 py-2 text-white"
          data-testid="complete-job-submit"
          onClick={() => submit(previousStatus)}
          type="button"
        >
          Confirm Completion
        </button>
        <button className="ml-2 rounded border px-4 py-2" onClick={close} type="button">
          Cancel
        </button>
      </div>
    </div>
  );
}
