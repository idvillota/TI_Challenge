import { describe, expect, it } from 'vitest';
import {
  createContactReducer,
  initialCreateContactState,
  validateCreateContact,
} from './create-contact.reducer';

describe('createContactReducer', () => {
  it('updates a field and clears errors', () => {
    const next = createContactReducer(
      { ...initialCreateContactState, error: 'old' },
      { type: 'update', field: 'fullName', value: 'Dana Reyes' },
    );

    expect(next.fullName).toBe('Dana Reyes');
    expect(next.error).toBeNull();
  });

  it('flags submitting and restores the form on success', () => {
    const submitting = createContactReducer(initialCreateContactState, { type: 'submit_start' });
    expect(submitting.isSubmitting).toBe(true);

    const reset = createContactReducer(
      { ...submitting, fullName: 'Keep me' },
      { type: 'submit_success' },
    );
    expect(reset).toEqual(initialCreateContactState);
  });

  it('validates required full name, email, and phone', () => {
    expect(validateCreateContact(initialCreateContactState)).toBe('Full name is required');
    expect(
      validateCreateContact({
        ...initialCreateContactState,
        fullName: 'Dana Reyes',
        email: 'not-an-email',
        phone: '555-0101',
      }),
    ).toBe('A valid email is required');
    expect(
      validateCreateContact({
        ...initialCreateContactState,
        fullName: 'Dana Reyes',
        email: 'dana@northl.com',
        phone: '555-0101',
      }),
    ).toBeNull();
  });
});
