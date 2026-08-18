-- Cursor-based search for tenant jobs with FTS, status, date range, and photo counts.
-- Cursor uses (created_at, id) for stable keyset pagination.

WITH filtered_jobs AS (
    SELECT
        j.id,
        j.title,
        j.description,
        j.status,
        j.created_at,
        COUNT(p.id) AS photo_count
    FROM jobs.jobs j
    LEFT JOIN jobs.job_photos p ON p.job_id = j.id
    WHERE j.organization_id = :organization_id
      AND (:cursor_created_at IS NULL OR (j.created_at, j.id) < (:cursor_created_at, :cursor_id))
      AND (:statuses IS NULL OR j.status = ANY(:statuses))
      AND (:from_date IS NULL OR j.scheduled_date >= :from_date)
      AND (:to_date IS NULL OR j.scheduled_date <= :to_date)
      AND (
          :search_term IS NULL
          OR to_tsvector('english', j.title || ' ' || COALESCE(j.description, ''))
             @@ plainto_tsquery('english', :search_term)
      )
    GROUP BY j.id
    ORDER BY j.created_at DESC, j.id DESC
    LIMIT :page_size
)
SELECT * FROM filtered_jobs;

-- Indexing strategy:
-- 1. (organization_id, status) — tenant isolation + status filter in one range scan
-- 2. (organization_id, scheduled_date) — date-range dashboards
-- 3. (organization_id, created_at DESC, id DESC) — keyset pagination without OFFSET
-- 4. GIN(to_tsvector(title || description)) — full-text search
--
-- Cursor vs OFFSET: OFFSET N still reads/skips N rows. A keyset WHERE (created_at, id) < cursor
-- seeks the index and reads only the next page, so cost stays O(page_size) as the table grows.
