import { useEffect, useState, useSyncExternalStore, type ReactNode } from 'react';
import { NavMenu } from './NavMenu';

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

export function AppShell({ children }: { children: ReactNode }) {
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
            <div className="sidebar__footer">Şirket Karnesi v1.0</div>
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
        <div className="sidebar__footer">Şirket Karnesi v1.0</div>
      </aside>
      <div className="content">
        <header className="topbar">Karne</header>
        <main>{children}</main>
      </div>
    </div>
  );
}
