'use server';

import { revalidatePath } from 'next/cache';

const API_BASE_URL = process.env.JOBS_API_URL ?? 'http://localhost:5080';

export async function createJobAction(input: {
  title: string;
  description: string;
  street: string;
  city: string;
  state: string;
  zipCode: string;
  customerId: string;
}) {
  const response = await fetch(`${API_BASE_URL}/api/jobs`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-Organization-Id': '11111111-1111-1111-1111-111111111111',
    },
    body: JSON.stringify({
      ...input,
      customerId: input.customerId,
    }),
  });

  if (!response.ok) {
    throw new Error('Failed to create job');
  }

  revalidatePath('/jobs');
  return response.json();
}

export async function completeJobAction(jobId: string, signatureUrl: string) {
  const response = await fetch(`${API_BASE_URL}/api/jobs/${jobId}/complete`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-Organization-Id': '11111111-1111-1111-1111-111111111111',
    },
    body: JSON.stringify({ signatureUrl, photoUrls: [] }),
  });

  if (!response.ok) {
    throw new Error('Failed to complete job');
  }

  revalidatePath('/jobs');
}
