import { expect, test } from '@playwright/test';
import { JobsPage } from './pages/jobs.page';

test.describe('Jobs flow', () => {
  test('creates, filters, and completes a job', async ({ page }) => {
    const jobsPage = new JobsPage(page);
    const title = `E2E roof ${Date.now()}`;

    await jobsPage.goto();
    await jobsPage.createJob(title);
    await expect(page.getByTestId('job-row').filter({ hasText: title })).toBeVisible();

    await jobsPage.filterByStatus('draft');
    await expect(page.getByTestId('job-row').filter({ hasText: title })).toBeVisible();

    await jobsPage.completeFirstVisibleJob();
    await expect(page.getByTestId('job-row').filter({ hasText: title })).toContainText(/completed/i);
  });
});
