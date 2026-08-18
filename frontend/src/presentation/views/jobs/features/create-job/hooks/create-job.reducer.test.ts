import { describe, expect, it } from 'vitest';
import {
  createJobReducer,
  initialCreateJobState,
  validateCreateJob,
} from './create-job.reducer';

describe('createJobReducer', () => {
  it('updates a field and clears errors', () => {
    const next = createJobReducer(
      { ...initialCreateJobState, error: 'old' },
      { type: 'update', field: 'title', value: 'Roof leak' },
    );

    expect(next.title).toBe('Roof leak');
    expect(next.error).toBeNull();
  });

  it('flags submitting and restores the form on success', () => {
    const submitting = createJobReducer(initialCreateJobState, { type: 'submit_start' });
    expect(submitting.isSubmitting).toBe(true);

    const reset = createJobReducer(
      { ...submitting, title: 'Keep me' },
      { type: 'submit_success' },
    );
    expect(reset).toEqual(initialCreateJobState);
  });

  it('validates required title and address', () => {
    expect(validateCreateJob(initialCreateJobState)).toBe('Title is required');
    expect(
      validateCreateJob({
        ...initialCreateJobState,
        title: 'Roof',
        street: '1 Main',
        city: 'Austin',
        state: 'TX',
        zipCode: '78701',
      }),
    ).toBeNull();
  });
});
