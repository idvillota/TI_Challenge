import { create } from 'zustand';
import type { Contact } from '@/domain/contact/contact';

export type ContactFilters = {
  id: string;
};

type ContactsUiState = {
  filters: ContactFilters;
};

type ContactsUiActions = {
  setFilters: (filters: Partial<ContactFilters>) => void;
};

export const useContactsStore = create<ContactsUiState & ContactsUiActions>((set) => ({
  filters: { id: '' },
  setFilters: (filters) => set((state) => ({ filters: { ...state.filters, ...filters } })),
}));

export const selectContactFilters = (state: ContactsUiState) => state.filters;

export const createFilteredContactsSelector =
  (contacts: Contact[]) =>
  (state: ContactsUiState): Contact[] => {
    const idFilter = state.filters.id.trim().toLowerCase();
    if (!idFilter) {
      return contacts;
    }

    return contacts.filter((contact) => contact.id.toLowerCase().includes(idFilter));
  };
