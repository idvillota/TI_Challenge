'use server';

import { revalidatePath } from 'next/cache';

const API_BASE_URL = process.env.JOBS_API_URL ?? 'http://localhost:5080';

export async function createContactAction(input: {
  fullName: string;
  email: string;
  phone: string;
}) {
  const response = await fetch(`${API_BASE_URL}/api/contacts`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-Organization-Id': '11111111-1111-1111-1111-111111111111',
    },
    body: JSON.stringify(input),
  });

  if (!response.ok) {
    throw new Error('Failed to create contact');
  }

  revalidatePath('/contacts');
  return response.json();
}
