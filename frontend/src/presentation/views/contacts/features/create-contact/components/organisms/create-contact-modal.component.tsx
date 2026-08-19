'use client';

import type { useCreateContact } from '../../hooks/use-create-contact.hook';

type CreateContactModalProps = {
  isOpen: boolean;
  onClose: () => void;
  form: ReturnType<typeof useCreateContact>;
};

export function CreateContactModal({ isOpen, onClose, form }: CreateContactModalProps) {
  if (!isOpen) {
    return null;
  }

  const { state, updateField, submit } = form;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40" data-testid="create-contact-modal">
      <div className="w-full max-w-lg rounded-lg bg-white p-6 shadow-lg" role="dialog" aria-labelledby="create-contact-title">
        <h2 id="create-contact-title" className="mb-4 text-xl font-semibold">
          Create Contact
        </h2>
        <div className="space-y-3">
          <input
            aria-label="Full name"
            data-testid="create-contact-full-name"
            className="w-full rounded border px-3 py-2"
            placeholder="Full name"
            value={state.fullName}
            onChange={(event) => updateField('fullName', event.target.value)}
          />
          <input
            aria-label="Email"
            data-testid="create-contact-email"
            className="w-full rounded border px-3 py-2"
            placeholder="Email"
            value={state.email}
            onChange={(event) => updateField('email', event.target.value)}
          />
          <input
            aria-label="Phone"
            data-testid="create-contact-phone"
            className="w-full rounded border px-3 py-2"
            placeholder="Phone"
            value={state.phone}
            onChange={(event) => updateField('phone', event.target.value)}
          />
          {state.error ? <p className="text-sm text-red-600">{state.error}</p> : null}
        </div>
        <div className="mt-4 flex justify-end gap-2">
          <button className="rounded border px-4 py-2" onClick={onClose} type="button">
            Cancel
          </button>
          <button
            className="rounded bg-blue-600 px-4 py-2 text-white"
            data-testid="create-contact-submit"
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
