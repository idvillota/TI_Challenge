import { describe, expect, it } from 'vitest';
import {
  getJobSummary,
  transitionJob,
  type CompletedState,
  type DraftState,
  type InProgressState,
  type ScheduledState,
} from '@/domain/job/job-state';

const draft: DraftState = { status: 'draft' };
const scheduled: ScheduledState = {
  status: 'scheduled',
  scheduledDate: new Date('2026-07-01'),
  assigneeId: 'crew-1',
};
const inProgress: InProgressState = {
  status: 'inProgress',
  startedAt: new Date('2026-07-01'),
  assigneeId: 'crew-1',
  photos: [],
};

describe('JobState transitions', () => {
  it('allows draft -> scheduled', () => {
    expect(
      transitionJob(draft, {
        type: 'schedule',
        scheduledDate: scheduled.scheduledDate,
        assigneeId: 'crew-1',
      }).status,
    ).toBe('scheduled');
  });

  it('allows scheduled -> inProgress or cancelled', () => {
    expect(transitionJob(scheduled, { type: 'start', startedAt: new Date() }).status).toBe('inProgress');
    expect(
      transitionJob(scheduled, { type: 'cancel', cancelledAt: new Date(), reason: 'weather' }).status,
    ).toBe('cancelled');
  });

  it('allows inProgress -> completed or cancelled', () => {
    expect(
      transitionJob(inProgress, {
        type: 'complete',
        completedAt: new Date(),
        photos: ['p1'],
        signatureUrl: 'sig',
      }).status,
    ).toBe('completed');
    expect(
      transitionJob(inProgress, { type: 'cancel', cancelledAt: new Date(), reason: 'unsafe' }).status,
    ).toBe('cancelled');
  });

  it('rejects invalid transitions at runtime', () => {
    const completed: CompletedState = {
      status: 'completed',
      startedAt: new Date(),
      completedAt: new Date(),
      assigneeId: 'crew-1',
      photos: [],
      signatureUrl: 'sig',
    };

    expect(() => {
      // @ts-expect-error completed is terminal — invalid transitions must not type-check
      transitionJob(completed, { type: 'cancel', cancelledAt: new Date(), reason: 'nope' });
    }).toThrow(/Invalid transition/);
  });

  it('summarizes every state exhaustively', () => {
    expect(getJobSummary(draft)).toContain('Draft');
    expect(getJobSummary(scheduled)).toContain('Scheduled');
    expect(getJobSummary(inProgress)).toContain('In progress');
  });
});
