/** Screens that arrive with their own specs: shown, not reachable (spec 0001, AC-6). */
const COMING_SOON = ['Teklif Hattı', 'İşler ve Gelir', 'Giderler', 'Hedefler', 'Ayarlar'];

export function NavMenu() {
  return (
    <nav aria-label="Ana menü">
      <ul className="nav">
        <li className="nav__item nav__item--current" aria-current="page">
          <svg
            width="14"
            height="14"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            aria-hidden="true"
          >
            <rect x="3" y="3" width="18" height="18" rx="2" />
            <path d="M3 9h18M9 21V9" />
          </svg>
          Karne
        </li>
        {COMING_SOON.map((label) => (
          <li key={label} className="nav__item" aria-disabled="true">
            <span>{label}</span>
            <span className="nav__tag">yakında</span>
          </li>
        ))}
      </ul>
    </nav>
  );
}
