'use client';

import { useState } from 'react';
import { useJobsStore } from '@/shared/stores/jobs.store';
import type { JobStatus } from '@/domain/job/job-state';
import { completeJobAction } from '../actions/complete-job.action';

export function useCompleteJob(onSuccess: (jobId: string) => void) {
  const [isOpen, setIsOpen] = useState(false);
  const [selectedJobId, setSelectedJobId] = useState<string | null>(null);
  const applyOptimisticStatus = useJobsStore((state) => state.applyOptimisticStatus);
  const rollbackOptimisticStatus = useJobsStore((state) => state.rollbackOptimisticStatus);

  const open = (jobId: string) => {
    setSelectedJobId(jobId);
    setIsOpen(true);
  };

  const close = () => {
    setIsOpen(false);
    setSelectedJobId(null);
  };

  const submit = async (previousStatus: JobStatus) => {
    if (!selectedJobId) {
      return;
    }

    applyOptimisticStatus(selectedJobId, previousStatus, 'completed');

    try {
      await completeJobAction(selectedJobId, 'https://example.com/signature.png');
      onSuccess(selectedJobId);
      close();
    } catch {
      rollbackOptimisticStatus(selectedJobId);
    }
  };

  return { isOpen, selectedJobId, open, close, submit };
}
