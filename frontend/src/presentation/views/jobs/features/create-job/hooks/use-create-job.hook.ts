'use client';

import { useReducer } from 'react';
import { createJobAction } from '../actions/create-job.action';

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

type CreateJobAction =
  | { type: 'update'; field: keyof Omit<CreateJobFormState, 'error' | 'isSubmitting'>; value: string }
  | { type: 'submit_start' }
  | { type: 'submit_success' }
  | { type: 'submit_error'; message: string };

const initialState: CreateJobFormState = {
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

function reducer(state: CreateJobFormState, action: CreateJobAction): CreateJobFormState {
  switch (action.type) {
    case 'update':
      return { ...state, [action.field]: action.value, error: null };
    case 'submit_start':
      return { ...state, isSubmitting: true, error: null };
    case 'submit_success':
      return { ...initialState };
    case 'submit_error':
      return { ...state, isSubmitting: false, error: action.message };
    default:
      return state;
  }
}

export function useCreateJob(onSuccess: () => void) {
  const [state, dispatch] = useReducer(reducer, initialState);

  const updateField = (field: keyof Omit<CreateJobFormState, 'error' | 'isSubmitting'>, value: string) =>
    dispatch({ type: 'update', field, value });

  const submit = async () => {
    if (!state.title.trim()) {
      dispatch({ type: 'submit_error', message: 'Title is required' });
      return;
    }

    dispatch({ type: 'submit_start' });

    try {
      await createJobAction({
        title: state.title,
        description: state.description,
        street: state.street,
        city: state.city,
        state: state.state,
        zipCode: state.zipCode,
        customerId: state.customerId,
      });
      dispatch({ type: 'submit_success' });
      onSuccess();
    } catch {
      dispatch({ type: 'submit_error', message: 'Unable to create job' });
    }
  };

  return { state, updateField, submit };
}
