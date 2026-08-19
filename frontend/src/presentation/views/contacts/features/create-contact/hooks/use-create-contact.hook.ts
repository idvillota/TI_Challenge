'use client';

import { useReducer } from 'react';
import { createContactAction } from '../actions/create-contact.action';
import {
  createContactReducer,
  initialCreateContactState,
  validateCreateContact,
} from './create-contact.reducer';

export function useCreateContact(onSuccess: () => void) {
  const [state, dispatch] = useReducer(createContactReducer, initialCreateContactState);

  const updateField = (
    field: 'fullName' | 'email' | 'phone',
    value: string,
  ) => dispatch({ type: 'update', field, value });

  const submit = async () => {
    const validationError = validateCreateContact(state);
    if (validationError) {
      dispatch({ type: 'submit_error', message: validationError });
      return;
    }

    dispatch({ type: 'submit_start' });

    try {
      await createContactAction({
        fullName: state.fullName,
        email: state.email,
        phone: state.phone,
      });
      dispatch({ type: 'submit_success' });
      onSuccess();
    } catch {
      dispatch({ type: 'submit_error', message: 'Unable to create contact' });
    }
  };

  return { state, updateField, submit };
}
