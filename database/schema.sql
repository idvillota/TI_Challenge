CREATE SCHEMA IF NOT EXISTS jobs;

CREATE TABLE IF NOT EXISTS jobs.jobs (
    id UUID PRIMARY KEY,
    organization_id UUID NOT NULL,
    title TEXT NOT NULL,
    description TEXT,
    status TEXT NOT NULL CHECK (status IN ('Draft', 'Scheduled', 'InProgress', 'Completed', 'Cancelled')),
    street TEXT NOT NULL,
    city TEXT NOT NULL,
    state TEXT NOT NULL,
    zip_code TEXT NOT NULL,
    latitude DOUBLE PRECISION,
    longitude DOUBLE PRECISION,
    scheduled_date TIMESTAMPTZ,
    assignee_id UUID,
    customer_id UUID NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    started_at TIMESTAMPTZ,
    completed_at TIMESTAMPTZ,
    signature_url TEXT,
    cancellation_reason TEXT
);

CREATE TABLE IF NOT EXISTS jobs.job_photos (
    id UUID PRIMARY KEY,
    job_id UUID NOT NULL REFERENCES jobs.jobs(id) ON DELETE CASCADE,
    url TEXT NOT NULL,
    captured_at TIMESTAMPTZ NOT NULL,
    caption TEXT
);

CREATE TABLE IF NOT EXISTS jobs.outbox_messages (
    id UUID PRIMARY KEY,
    type TEXT NOT NULL,
    content JSONB NOT NULL,
    occurred_on TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    processed_on TIMESTAMPTZ
);

CREATE INDEX IF NOT EXISTS idx_jobs_org_status ON jobs.jobs (organization_id, status);
CREATE INDEX IF NOT EXISTS idx_jobs_org_scheduled ON jobs.jobs (organization_id, scheduled_date);
CREATE INDEX IF NOT EXISTS idx_jobs_org_created ON jobs.jobs (organization_id, created_at DESC, id DESC);
CREATE INDEX IF NOT EXISTS idx_jobs_fts ON jobs.jobs USING GIN (to_tsvector('english', title || ' ' || COALESCE(description, '')));

CREATE TABLE IF NOT EXISTS jobs.processed_messages (
    idempotency_key TEXT PRIMARY KEY,
    processed_on TIMESTAMPTZ NOT NULL
);

CREATE SCHEMA IF NOT EXISTS contacts;

CREATE TABLE IF NOT EXISTS contacts.contacts (
    id UUID PRIMARY KEY,
    organization_id UUID NOT NULL,
    full_name TEXT NOT NULL,
    email TEXT NOT NULL,
    phone TEXT NOT NULL,
    is_archived BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE INDEX IF NOT EXISTS idx_contacts_org ON contacts.contacts (organization_id);

