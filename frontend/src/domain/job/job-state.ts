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
  contactName: string | null;
  photoCount: number;
};

export type DraftState = { status: 'draft'; notes?: string };
export type ScheduledState = { status: 'scheduled'; scheduledDate: Date; assigneeId: string };
export type InProgressState = {
  status: 'inProgress';
  startedAt: Date;
  assigneeId: string;
  photos: string[];
};
export type CompletedState = {
  status: 'completed';
  startedAt: Date;
  completedAt: Date;
  assigneeId: string;
  photos: string[];
  signatureUrl: string;
};
export type CancelledState = { status: 'cancelled'; cancelledAt: Date; reason: string };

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

export type JobAction = ScheduleAction | StartAction | CompleteAction | CancelAction;

export function transitionJob(current: DraftState, action: ScheduleAction): ScheduledState;
export function transitionJob(current: ScheduledState, action: StartAction): InProgressState;
export function transitionJob(current: ScheduledState, action: CancelAction): CancelledState;
export function transitionJob(current: InProgressState, action: CompleteAction): CompletedState;
export function transitionJob(current: InProgressState, action: CancelAction): CancelledState;
export function transitionJob(current: JobState, action: JobAction): JobState {
  if (current.status === 'draft' && action.type === 'schedule') {
    return {
      status: 'scheduled',
      scheduledDate: action.scheduledDate,
      assigneeId: action.assigneeId,
    };
  }

  if (current.status === 'scheduled' && action.type === 'start') {
    return {
      status: 'inProgress',
      startedAt: action.startedAt,
      assigneeId: current.assigneeId,
      photos: [],
    };
  }

  if (current.status === 'scheduled' && action.type === 'cancel') {
    return {
      status: 'cancelled',
      cancelledAt: action.cancelledAt,
      reason: action.reason,
    };
  }

  if (current.status === 'inProgress' && action.type === 'complete') {
    return {
      status: 'completed',
      startedAt: current.startedAt,
      completedAt: action.completedAt,
      assigneeId: current.assigneeId,
      photos: action.photos,
      signatureUrl: action.signatureUrl,
    };
  }

  if (current.status === 'inProgress' && action.type === 'cancel') {
    return {
      status: 'cancelled',
      cancelledAt: action.cancelledAt,
      reason: action.reason,
    };
  }

  throw new Error(`Invalid transition from ${current.status} via ${action.type}`);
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
