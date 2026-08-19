import type { Job } from '@/domain/job/job-state';

const API_BASE_URL = process.env.JOBS_API_URL ?? 'http://localhost:5080';

export type PagedJobsResponse = {
  items: Job[];
  totalCount: number;
  page: number;
  pageSize: number;
};

export async function fetchJobs(page = 1, pageSize = 20): Promise<PagedJobsResponse> {
  const response = await fetch(`${API_BASE_URL}/api/jobs?page=${page}&pageSize=${pageSize}`, {
    headers: { 'X-Organization-Id': '11111111-1111-1111-1111-111111111111' },
    cache: 'no-store',
  });

  if (!response.ok) {
    throw new Error('Failed to fetch jobs');
  }

  const data = await response.json();
  return {
    items: data.items.map(mapJobResponse),
    totalCount: data.totalCount,
    page: data.page,
    pageSize: data.pageSize,
  };
}

function mapJobResponse(job: Record<string, unknown>): Job {
  const rawStatus = String(job.status).toLowerCase();
  const status = rawStatus === 'inprogress' ? 'inProgress' : (rawStatus as Job['status']);

  return {
    id: String(job.id),
    title: String(job.title),
    description: String(job.description ?? ''),
    status,
    scheduledDate: job.scheduledDate ? String(job.scheduledDate) : undefined,
    assigneeId: job.assigneeId ? String(job.assigneeId) : undefined,
    customerId: String(job.customerId),
    contactName: job.contactName == null || job.contactName === '' ? null : String(job.contactName),
    photoCount: Number(job.photoCount ?? 0),
  };
}
