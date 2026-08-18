import { expect, type Locator, type Page } from '@playwright/test';

export class JobsPage {
  readonly page: Page;
  readonly openCreateButton: Locator;
  readonly createModal: Locator;
  readonly titleInput: Locator;
  readonly streetInput: Locator;
  readonly cityInput: Locator;
  readonly stateInput: Locator;
  readonly zipInput: Locator;
  readonly createSubmit: Locator;
  readonly statusFilter: Locator;
  readonly jobsTable: Locator;
  readonly completeButton: Locator;
  readonly completeSubmit: Locator;

  constructor(page: Page) {
    this.page = page;
    this.openCreateButton = page.getByTestId('open-create-job');
    this.createModal = page.getByTestId('create-job-modal');
    this.titleInput = page.getByTestId('create-job-title');
    this.streetInput = page.getByTestId('create-job-street');
    this.cityInput = page.getByTestId('create-job-city');
    this.stateInput = page.getByTestId('create-job-state');
    this.zipInput = page.getByTestId('create-job-zip');
    this.createSubmit = page.getByTestId('create-job-submit');
    this.statusFilter = page.getByTestId('filter-status');
    this.jobsTable = page.getByTestId('jobs-table');
    this.completeButton = page.getByTestId('complete-job-button');
    this.completeSubmit = page.getByTestId('complete-job-submit');
  }

  async goto() {
    await this.page.goto('/jobs');
    await this.openCreateButton.waitFor({ state: 'visible' });
  }

  async createJob(title: string) {
    await this.openCreateButton.click();
    await expect(this.createModal).toBeVisible();
    await this.titleInput.fill(title);
    await this.streetInput.fill('1 Main St');
    await this.cityInput.fill('Austin');
    await this.stateInput.fill('TX');
    await this.zipInput.fill('78701');
    await this.createSubmit.click();
    await expect(this.page.getByRole('cell', { name: title })).toBeVisible({ timeout: 15_000 });
  }

  async filterByStatus(status: string) {
    await this.statusFilter.selectOption(status);
  }

  async completeFirstVisibleJob() {
    await this.completeButton.first().click();
    await expect(this.completeSubmit).toBeVisible();
    await this.completeSubmit.click();
  }
}
