'use client';

import { useCreateJob } from '../../hooks/use-create-job.hook';

type CreateJobModalProps = {
  isOpen: boolean;
  onClose: () => void;
};

export function CreateJobModal({ isOpen, onClose }: CreateJobModalProps) {
  const { state, updateField, submit } = useCreateJob(onClose);

  if (!isOpen) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40" data-testid="create-job-modal">
      <div className="w-full max-w-lg rounded-lg bg-white p-6 shadow-lg">
        <h2 className="mb-4 text-xl font-semibold">Create Job</h2>
        <div className="space-y-3">
          <input
            data-testid="create-job-title"
            className="w-full rounded border px-3 py-2"
            placeholder="Title"
            value={state.title}
            onChange={(event) => updateField('title', event.target.value)}
          />
          <textarea
            data-testid="create-job-description"
            className="w-full rounded border px-3 py-2"
            placeholder="Description"
            value={state.description}
            onChange={(event) => updateField('description', event.target.value)}
          />
          {state.error ? <p className="text-sm text-red-600">{state.error}</p> : null}
        </div>
        <div className="mt-4 flex justify-end gap-2">
          <button className="rounded border px-4 py-2" onClick={onClose} type="button">
            Cancel
          </button>
          <button
            className="rounded bg-blue-600 px-4 py-2 text-white"
            data-testid="create-job-submit"
            disabled={state.isSubmitting}
            onClick={submit}
            type="button"
          >
            {state.isSubmitting ? 'Creating...' : 'Create'}
          </button>
        </div>
      </div>
    </div>
  );
}
