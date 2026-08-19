import type { Contact } from '@/domain/contact/contact';

const API_BASE_URL = process.env.JOBS_API_URL ?? 'http://localhost:5080';

export type PagedContactsResponse = {
  items: Contact[];
  totalCount: number;
  page: number;
  pageSize: number;
};

export async function fetchContacts(page = 1, pageSize = 50): Promise<PagedContactsResponse> {
  const response = await fetch(`${API_BASE_URL}/api/contacts?page=${page}&pageSize=${pageSize}`, {
    headers: { 'X-Organization-Id': '11111111-1111-1111-1111-111111111111' },
    cache: 'no-store',
  });

  if (!response.ok) {
    throw new Error('Failed to fetch contacts');
  }

  const data = await response.json();
  return {
    items: data.items.map(mapContactResponse),
    totalCount: data.totalCount,
    page: data.page,
    pageSize: data.pageSize,
  };
}

function mapContactResponse(contact: Record<string, unknown>): Contact {
  return {
    id: String(contact.id),
    fullName: String(contact.fullName),
    email: String(contact.email),
    phone: String(contact.phone),
    isArchived: Boolean(contact.isArchived),
  };
}
