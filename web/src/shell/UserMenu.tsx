import { useEffect, useId, useRef, useState } from 'react';
import { ROLE_NAMES, type SessionUser } from '../auth/useSession';

export function initials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]!.toLocaleUpperCase('tr-TR'))
    .join('');
}

/**
 * Top bar user area — spec 0002, S-5: name, role, avatar; the panel holds the e-mail and Çıkış.
 * A disclosure (button + controlled panel), not an ARIA menu (review round 1, L-5).
 */
export function UserMenu({
  user,
  onLogout,
  error,
}: {
  user: SessionUser;
  onLogout: () => void;
  error?: string;
}) {
  const [open, setOpen] = useState(false);
  const menuId = useId();
  const buttonRef = useRef<HTMLButtonElement>(null);

  useEffect(() => {
    if (!open) return;
    const onKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setOpen(false);
        buttonRef.current?.focus();
      }
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [open]);

  return (
    <div className="user-menu">
      <button
        ref={buttonRef}
        type="button"
        className="user-menu__button"
        aria-expanded={open}
        aria-controls={menuId}
        onClick={() => setOpen((o) => !o)}
      >
        <span className="user-menu__who">
          <span className="user-menu__name">{user.displayName}</span>
          <span className="user-menu__role">{ROLE_NAMES[user.role]}</span>
        </span>
        <span className="avatar" aria-hidden="true">
          {initials(user.displayName)}
        </span>
      </button>
      {open && (
        <div id={menuId} className="user-menu__panel">
          <div className="user-menu__email">{user.email}</div>
          <button type="button" className="user-menu__item" onClick={onLogout}>
            Çıkış yap
          </button>
          {error && (
            <p role="alert" className="user-menu__error">
              {error}
            </p>
          )}
        </div>
      )}
    </div>
  );
}
