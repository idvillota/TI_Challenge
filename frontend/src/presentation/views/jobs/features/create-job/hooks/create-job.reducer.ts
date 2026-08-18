export type CreateJobFormState = {
  title: string;
  description: string;
  street: string;
  city: string;
  state: string;
  zipCode: string;
  customerId: string;
  error: string | null;
  isSubmitting: boolean;
};

export type CreateJobFormAction =
  | { type: 'update'; field: keyof Omit<CreateJobFormState, 'error' | 'isSubmitting'>; value: string }
  | { type: 'submit_start' }
  | { type: 'submit_success' }
  | { type: 'submit_error'; message: string };

export const initialCreateJobState: CreateJobFormState = {
  title: '',
  description: '',
  street: '',
  city: '',
  state: '',
  zipCode: '',
  customerId: '22222222-2222-2222-2222-222222222222',
  error: null,
  isSubmitting: false,
};

export function validateCreateJob(state: CreateJobFormState): string | null {
  if (!state.title.trim()) {
    return 'Title is required';
  }
  if (!state.street.trim() || !state.city.trim() || !state.state.trim() || !state.zipCode.trim()) {
    return 'Address is required';
  }
  if (state.state.trim().length !== 2) {
    return 'State must be a 2-letter code';
  }
  return null;
}

export function createJobReducer(
  state: CreateJobFormState,
  action: CreateJobFormAction,
): CreateJobFormState {
  switch (action.type) {
    case 'update':
      return { ...state, [action.field]: action.value, error: null };
    case 'submit_start':
      return { ...state, isSubmitting: true, error: null };
    case 'submit_success':
      return { ...initialCreateJobState };
    case 'submit_error':
      return { ...state, isSubmitting: false, error: action.message };
    default: {
      const exhaustive: never = action;
      return exhaustive;
    }
  }
}
