'use client';

import { useReducer } from 'react';
import { createJobAction } from '../actions/create-job.action';
import {
  createJobReducer,
  initialCreateJobState,
  validateCreateJob,
} from './create-job.reducer';

export function useCreateJob(onSuccess: () => void) {
  const [state, dispatch] = useReducer(createJobReducer, initialCreateJobState);

  const updateField = (
    field: 'title' | 'description' | 'street' | 'city' | 'state' | 'zipCode' | 'customerId',
    value: string,
  ) => dispatch({ type: 'update', field, value });

  const submit = async () => {
    const validationError = validateCreateJob(state);
    if (validationError) {
      dispatch({ type: 'submit_error', message: validationError });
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
