/**
 * The SPA's only door to the API (same origin, spec 0002). State-changing requests carry the XSRF token
 * the server issued; the token is tied to the session's user, so it is fetched fresh before each POST.
 */
const XSRF_COOKIE = 'XSRF-TOKEN';

function readCookie(name: string): string | undefined {
  return document.cookie
    .split('; ')
    .find((c) => c.startsWith(`${name}=`))
    ?.slice(name.length + 1);
}

export async function postJson(path: string, body: unknown): Promise<Response> {
  await fetch('/api/auth/antiforgery', { credentials: 'same-origin' });
  const token = readCookie(XSRF_COOKIE);
  return fetch(path, {
    method: 'POST',
    credentials: 'same-origin',
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { 'X-XSRF-TOKEN': decodeURIComponent(token) } : {}),
    },
    body: JSON.stringify(body),
  });
}

export function getJson(path: string): Promise<Response> {
  return fetch(path, { credentials: 'same-origin', headers: { Accept: 'application/json' } });
}

/** Field errors of an RFC 9457 validation problem, keyed by field name. */
export async function fieldErrors(response: Response): Promise<Record<string, string>> {
  try {
    const problem = (await response.json()) as { errors?: Record<string, string[]> };
    return Object.fromEntries(Object.entries(problem.errors ?? {}).map(([k, v]) => [k, v[0] ?? '']));
  } catch {
    return {};
  }
}
