import { act, renderHook } from '@testing-library/react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { useCreateJob } from './use-create-job.hook';

const createJobAction = vi.fn();

vi.mock('../actions/create-job.action', () => ({
  createJobAction: (...args: unknown[]) => createJobAction(...args),
}));

describe('useCreateJob', () => {
  beforeEach(() => {
    createJobAction.mockReset();
    createJobAction.mockResolvedValue('job-id');
  });

  it('calls the server action after validation succeeds', async () => {
    const onSuccess = vi.fn();
    const { result } = renderHook(() => useCreateJob(onSuccess));

    act(() => {
      result.current.updateField('title', 'Roof leak');
      result.current.updateField('street', '1 Main');
      result.current.updateField('city', 'Austin');
      result.current.updateField('state', 'TX');
      result.current.updateField('zipCode', '78701');
    });

    await act(async () => {
      await result.current.submit();
    });

    expect(createJobAction).toHaveBeenCalledTimes(1);
    expect(onSuccess).toHaveBeenCalled();
  });

  it('does not call the server action when title is missing', async () => {
    const { result } = renderHook(() => useCreateJob(vi.fn()));

    await act(async () => {
      await result.current.submit();
    });

    expect(createJobAction).not.toHaveBeenCalled();
    expect(result.current.state.error).toBe('Title is required');
  });
});
