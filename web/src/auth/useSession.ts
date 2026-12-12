import { useCallback, useEffect, useState } from 'react';
import { getJson, postJson } from '../api/http';

export type Role = 'Owner' | 'Sales' | 'Finance' | 'Viewer';

export interface SessionUser {
  displayName: string;
  email: string;
  role: Role;
  orgName: string;
}

export type Session =
  | { state: 'loading' }
  | { state: 'anonymous' }
  | { state: 'signedIn'; user: SessionUser }
  | { state: 'unavailable' };

/** Role names as the business says them (docs/domain.md). */
export const ROLE_NAMES: Record<Role, string> = {
  Owner: 'Şirket Sahibi',
  Sales: 'Satış Sorumlusu',
  Finance: 'Finans',
  Viewer: 'Görüntüleyici',
};

/** Who is signed in, from the server's session — the SPA never keeps a token of its own. */
export function useSession() {
  const [session, setSession] = useState<Session>({ state: 'loading' });

  const refresh = useCallback(async () => {
    try {
      const response = await getJson('/api/auth/me');
      if (response.ok) {
        setSession({ state: 'signedIn', user: (await response.json()) as SessionUser });
      } else if (response.status === 401) {
        setSession({ state: 'anonymous' });
      } else {
        setSession({ state: 'unavailable' });
      }
    } catch {
      setSession({ state: 'unavailable' });
    }
  }, []);

  /** True when the server ended the session (or had none); otherwise the session is kept (review round 1, L-2). */
  const logout = useCallback(async (): Promise<boolean> => {
    try {
      const response = await postJson('/api/auth/logout', {});
      if (response.ok || response.status === 401) {
        setSession({ state: 'anonymous' });
        return true;
      }
    } catch {
      // unreachable server: the session may still be valid
    }
    return false;
  }, []);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- the session is read once from the server
    void refresh();
  }, [refresh]);

  return { session, refresh, logout };
}
