import { useEffect, useState, useSyncExternalStore, type ReactNode } from 'react';
import { ROLE_NAMES, type SessionUser } from '../auth/useSession';
import { NavMenu } from './NavMenu';
import { initials, UserMenu } from './UserMenu';

/** Below 768px the phone layout applies (spec 0001, AC-8). */
const PHONE_QUERY = '(max-width: 767.98px)';

function subscribe(onChange: () => void) {
  const query = window.matchMedia(PHONE_QUERY);
  query.addEventListener('change', onChange);
  return () => query.removeEventListener('change', onChange);
}

function useIsPhone() {
  return useSyncExternalStore(subscribe, () => window.matchMedia(PHONE_QUERY).matches);
}

function Brand() {
  return (
    <div className="brand">
      ŞİRKET <span className="brand__accent">KARNESİ</span>
    </div>
  );
}

/** Signed-in user and sign-out (spec 0002); without them the shell shows no user area. */
interface ShellProps {
  children: ReactNode;
  user?: SessionUser;
  onLogout?: () => void;
  /** Shown where Çıkış was chosen when the server did not end the session. */
  logoutError?: string;
}

function Footer({ user }: { user?: SessionUser }) {
  return (
    <div className="sidebar__footer">
      Şirket Karnesi v1.0
      {user && <div>{user.orgName}</div>}
    </div>
  );
}

export function AppShell({ children, user, onLogout, logoutError }: ShellProps) {
  const isPhone = useIsPhone();
  const [menuOpen, setMenuOpen] = useState(false);

  // Widening to the desktop layout closes the phone menu.
  const [wasPhone, setWasPhone] = useState(isPhone);
  if (wasPhone !== isPhone) {
    setWasPhone(isPhone);
    if (!isPhone) setMenuOpen(false);
  }

  useEffect(() => {
    if (!menuOpen) return;
    const onKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setMenuOpen(false);
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [menuOpen]);

  if (isPhone) {
    return (
      <div className="shell shell--phone">
        <header className="phonebar">
          <Brand />
          <button
            type="button"
            className="menu-button"
            aria-label={menuOpen ? 'Menüyü kapat' : 'Menüyü aç'}
            aria-expanded={menuOpen}
            aria-controls="phone-menu"
            onClick={() => setMenuOpen((open) => !open)}
          >
            <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
              <path d={menuOpen ? 'M6 6l12 12M18 6L6 18' : 'M4 6h16M4 12h16M4 18h16'} />
            </svg>
          </button>
        </header>
        {menuOpen ? (
          <div id="phone-menu" className="sidebar">
            <NavMenu />
            {user && onLogout ? (
              <div className="phone-user">
                <div className="phone-user__who">
                  <span className="avatar" aria-hidden="true">
                    {initials(user.displayName)}
                  </span>
                  <div>
                    <div className="phone-user__name">{user.displayName}</div>
                    <div className="phone-user__meta">
                      {ROLE_NAMES[user.role]} · {user.orgName}
                    </div>
                  </div>
                </div>
                <button type="button" className="phone-user__logout" onClick={onLogout}>
                  Çıkış yap
                </button>
                {logoutError && (
                  <p role="alert" className="phone-user__error">
                    {logoutError}
                  </p>
                )}
              </div>
            ) : (
              <Footer />
            )}
          </div>
        ) : (
          <main className="content">{children}</main>
        )}
      </div>
    );
  }

  return (
    <div className="shell">
      <aside className="sidebar">
        <Brand />
        <NavMenu />
        <Footer user={user} />
      </aside>
      <div className="content">
        <header className="topbar">
          <span>Karne</span>
          {user && onLogout && <UserMenu user={user} onLogout={onLogout} error={logoutError} />}
        </header>
        <main>{children}</main>
      </div>
    </div>
  );
}
