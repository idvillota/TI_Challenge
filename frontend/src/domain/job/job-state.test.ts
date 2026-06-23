import { describe, expect, it } from 'vitest';
import { getJobSummary, transitionJob, type JobState } from '@/domain/job/job-state';

describe('JobState transitions', () => {
  it('transitions draft to scheduled', () => {
    const draft: JobState = { status: 'draft' };
    const next = transitionJob(draft, {
      type: 'schedule',
      scheduledDate: new Date('2026-07-01'),
      assigneeId: 'crew-1',
    });

    expect(next.status).toBe('scheduled');
  });

  it('returns summary for completed jobs', () => {
    const completed: JobState = {
      status: 'completed',
      startedAt: new Date('2026-06-01'),
      completedAt: new Date('2026-06-02'),
      assigneeId: 'crew-1',
      photos: [],
      signatureUrl: 'sig',
    };

    expect(getJobSummary(completed)).toContain('Completed');
  });
});
