export type JobStatus =
  | 'draft'
  | 'scheduled'
  | 'inProgress'
  | 'completed'
  | 'cancelled';

export type Job = {
  id: string;
  title: string;
  description: string;
  status: JobStatus;
  scheduledDate?: string;
  assigneeId?: string;
  customerId: string;
  photoCount: number;
};

type DraftState = { status: 'draft'; notes?: string };
type ScheduledState = { status: 'scheduled'; scheduledDate: Date; assigneeId: string };
type InProgressState = {
  status: 'inProgress';
  startedAt: Date;
  assigneeId: string;
  photos: string[];
};
type CompletedState = {
  status: 'completed';
  startedAt: Date;
  completedAt: Date;
  assigneeId: string;
  photos: string[];
  signatureUrl: string;
};
type CancelledState = { status: 'cancelled'; cancelledAt: Date; reason: string };

export type JobState =
  | DraftState
  | ScheduledState
  | InProgressState
  | CompletedState
  | CancelledState;

export type ScheduleAction = { type: 'schedule'; scheduledDate: Date; assigneeId: string };
export type StartAction = { type: 'start'; startedAt: Date };
export type CompleteAction = {
  type: 'complete';
  completedAt: Date;
  photos: string[];
  signatureUrl: string;
};
export type CancelAction = { type: 'cancel'; cancelledAt: Date; reason: string };

export type JobAction =
  | ScheduleAction
  | StartAction
  | CompleteAction
  | CancelAction;

type TransitionMap = {
  draft: ScheduleAction;
  scheduled: StartAction | CancelAction;
  inProgress: CompleteAction | CancelAction;
  completed: never;
  cancelled: never;
};

export function transitionJob<S extends JobState['status']>(
  current: Extract<JobState, { status: S }>,
  action: TransitionMap[S],
): JobState {
  switch (current.status) {
    case 'draft':
      if (action.type === 'schedule') {
        return {
          status: 'scheduled',
          scheduledDate: action.scheduledDate,
          assigneeId: action.assigneeId,
        };
      }
      break;
    case 'scheduled':
      if (action.type === 'start') {
        const scheduled = current as Extract<JobState, { status: 'scheduled' }>;
        return {
          status: 'inProgress',
          startedAt: action.startedAt,
          assigneeId: scheduled.assigneeId,
          photos: [],
        };
      }
      if (action.type === 'cancel') {
        return {
          status: 'cancelled',
          cancelledAt: action.cancelledAt,
          reason: action.reason,
        };
      }
      break;
    case 'inProgress':
      if (action.type === 'complete') {
        const inProgress = current as Extract<JobState, { status: 'inProgress' }>;
        return {
          status: 'completed',
          startedAt: inProgress.startedAt,
          completedAt: action.completedAt,
          assigneeId: inProgress.assigneeId,
          photos: action.photos,
          signatureUrl: action.signatureUrl,
        };
      }
      if (action.type === 'cancel') {
        return {
          status: 'cancelled',
          cancelledAt: action.cancelledAt,
          reason: action.reason,
        };
      }
      break;
    default:
      break;
  }

  return current;
}

export function getJobSummary(state: JobState): string {
  switch (state.status) {
    case 'draft':
      return state.notes ? `Draft job with notes: ${state.notes}` : 'Draft job';
    case 'scheduled':
      return `Scheduled for ${state.scheduledDate.toISOString()} with assignee ${state.assigneeId}`;
    case 'inProgress':
      return `In progress since ${state.startedAt.toISOString()} (${state.photos.length} photos)`;
    case 'completed':
      return `Completed at ${state.completedAt.toISOString()} with signature`;
    case 'cancelled':
      return `Cancelled: ${state.reason}`;
    default: {
      const exhaustiveCheck: never = state;
      return exhaustiveCheck;
    }
  }
}
