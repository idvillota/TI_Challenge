'use client';

import type { JobStatus } from '@/domain/job/job-state';

type CompleteJobModalProps = {
  isOpen: boolean;
  previousStatus: JobStatus;
  onClose: () => void;
  onSubmit: (previousStatus: JobStatus) => void;
};

export function CompleteJobModal({ isOpen, previousStatus, onClose, onSubmit }: CompleteJobModalProps) {
  if (!isOpen) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40" data-testid="complete-job-modal">
      <div className="rounded-lg bg-white p-6 shadow-lg" role="dialog" aria-labelledby="complete-job-title">
        <h2 id="complete-job-title" className="mb-4 text-xl font-semibold">
          Complete Job
        </h2>
        <button
          className="rounded bg-green-600 px-4 py-2 text-white"
          data-testid="complete-job-submit"
          onClick={() => onSubmit(previousStatus)}
          type="button"
        >
          Confirm Completion
        </button>
        <button className="ml-2 rounded border px-4 py-2" onClick={onClose} type="button">
          Cancel
        </button>
      </div>
    </div>
  );
}
