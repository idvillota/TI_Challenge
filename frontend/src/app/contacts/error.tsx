'use client';

export default function ContactsError({
  error,
  reset,
}: {
  error: Error & { digest?: string };
  reset: () => void;
}) {
  return (
    <div className="mx-auto max-w-6xl p-6" data-testid="contacts-error">
      <h2 className="text-xl font-semibold">Something went wrong</h2>
      <p className="text-sm text-gray-600">{error.message}</p>
      <button className="mt-4 rounded bg-blue-600 px-4 py-2 text-white" onClick={reset} type="button">
        Retry
      </button>
    </div>
  );
}
