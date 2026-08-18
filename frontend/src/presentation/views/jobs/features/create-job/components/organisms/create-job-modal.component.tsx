'use client';

import type { useCreateJob } from '../../hooks/use-create-job.hook';

type CreateJobModalProps = {
  isOpen: boolean;
  onClose: () => void;
  form: ReturnType<typeof useCreateJob>;
};

export function CreateJobModal({ isOpen, onClose, form }: CreateJobModalProps) {
  if (!isOpen) {
    return null;
  }

  const { state, updateField, submit } = form;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40" data-testid="create-job-modal">
      <div className="w-full max-w-lg rounded-lg bg-white p-6 shadow-lg" role="dialog" aria-labelledby="create-job-title">
        <h2 id="create-job-title" className="mb-4 text-xl font-semibold">
          Create Job
        </h2>
        <div className="space-y-3">
          <input
            aria-label="Job title"
            data-testid="create-job-title"
            className="w-full rounded border px-3 py-2"
            placeholder="Title"
            value={state.title}
            onChange={(event) => updateField('title', event.target.value)}
          />
          <textarea
            aria-label="Job description"
            data-testid="create-job-description"
            className="w-full rounded border px-3 py-2"
            placeholder="Description"
            value={state.description}
            onChange={(event) => updateField('description', event.target.value)}
          />
          <input
            aria-label="Street"
            data-testid="create-job-street"
            className="w-full rounded border px-3 py-2"
            placeholder="Street"
            value={state.street}
            onChange={(event) => updateField('street', event.target.value)}
          />
          <input
            aria-label="City"
            data-testid="create-job-city"
            className="w-full rounded border px-3 py-2"
            placeholder="City"
            value={state.city}
            onChange={(event) => updateField('city', event.target.value)}
          />
          <div className="flex gap-2">
            <input
              aria-label="State"
              data-testid="create-job-state"
              className="w-24 rounded border px-3 py-2"
              placeholder="TX"
              value={state.state}
              onChange={(event) => updateField('state', event.target.value)}
            />
            <input
              aria-label="ZIP code"
              data-testid="create-job-zip"
              className="flex-1 rounded border px-3 py-2"
              placeholder="Zip"
              value={state.zipCode}
              onChange={(event) => updateField('zipCode', event.target.value)}
            />
          </div>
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
