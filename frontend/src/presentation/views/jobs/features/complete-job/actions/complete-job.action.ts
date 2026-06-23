'use server';

import { revalidatePath } from 'next/cache';

const API_BASE_URL = process.env.JOBS_API_URL ?? 'http://localhost:5080';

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
