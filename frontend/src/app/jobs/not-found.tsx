import Link from 'next/link';

export default function JobNotFound() {
  return (
    <div className="mx-auto max-w-6xl p-6" data-testid="jobs-not-found">
      <h2 className="text-xl font-semibold">Job not found</h2>
      <Link className="text-blue-600 underline" href="/jobs">
        Back to jobs
      </Link>
    </div>
  );
}
