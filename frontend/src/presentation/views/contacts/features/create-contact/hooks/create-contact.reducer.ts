export type CreateContactFormState = {
  fullName: string;
  email: string;
  phone: string;
  error: string | null;
  isSubmitting: boolean;
};

export type CreateContactFormAction =
  | { type: 'update'; field: keyof Omit<CreateContactFormState, 'error' | 'isSubmitting'>; value: string }
  | { type: 'submit_start' }
  | { type: 'submit_success' }
  | { type: 'submit_error'; message: string };

export const initialCreateContactState: CreateContactFormState = {
  fullName: '',
  email: '',
  phone: '',
  error: null,
  isSubmitting: false,
};

export function validateCreateContact(state: CreateContactFormState): string | null {
  if (!state.fullName.trim()) {
    return 'Full name is required';
  }
  if (!state.email.trim() || !state.email.includes('@')) {
    return 'A valid email is required';
  }
  if (!state.phone.trim()) {
    return 'Phone is required';
  }
  return null;
}

export function createContactReducer(
  state: CreateContactFormState,
  action: CreateContactFormAction,
): CreateContactFormState {
  switch (action.type) {
    case 'update':
      return { ...state, [action.field]: action.value, error: null };
    case 'submit_start':
      return { ...state, isSubmitting: true, error: null };
    case 'submit_success':
      return { ...initialCreateContactState };
    case 'submit_error':
      return { ...state, isSubmitting: false, error: action.message };
    default: {
      const exhaustive: never = action;
      return exhaustive;
    }
  }
}
