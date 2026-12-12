import { useCallback, useEffect, useState } from 'react';

export type ServerStatus = 'loading' | 'available' | 'unavailable';

/** Longer than the server's own 2 s database budget, so a slow answer still arrives. */
const REQUEST_TIMEOUT_MS = 5000;

/**
 * Asks the health endpoint whether the service can serve the scorecard. A network error, a timeout and
 * an "Unhealthy" answer all mean the same to the user: the service is unavailable (plan 0001, risk R-3).
 */
export function useServerStatus(): { status: ServerStatus; retry: () => void } {
  const [status, setStatus] = useState<ServerStatus>('loading');
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    let active = true;
    fetch('/health', { signal: AbortSignal.timeout(REQUEST_TIMEOUT_MS) })
      .then(async (response) => response.ok && (await response.text()) === 'Healthy')
      .catch(() => false)
      .then((available) => {
        if (active) setStatus(available ? 'available' : 'unavailable');
      });
    return () => {
      active = false;
    };
  }, [attempt]);

  const retry = useCallback(() => {
    setStatus('loading');
    setAttempt((n) => n + 1);
  }, []);

  return { status, retry };
}
