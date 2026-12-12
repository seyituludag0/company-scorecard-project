import { useServerStatus } from '../../api/useServerStatus';

/** Karne — spec 0001: empty state only (S-1, S-3) or the unavailable alert (S-2). */
export function KarneScreen() {
  const { status, retry } = useServerStatus();

  return (
    <div className="page">
      <div>
        <h1 className="page__title">Karne</h1>
        <p className="page__subtitle">Tüm tutarlar KDV hariç</p>
      </div>

      {status === 'loading' && (
        <p role="status" className="loading">
          Yükleniyor…
        </p>
      )}

      {status === 'available' && (
        <section className="empty" aria-labelledby="karne-empty-title">
          <div className="empty__icon" aria-hidden="true">
            <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
              <path d="M3 3v18h18" />
              <path d="M7 15l4-4 3 3 5-6" />
            </svg>
          </div>
          <h2 id="karne-empty-title" className="empty__title">
            Henüz veri yok
          </h2>
          <p className="empty__text">Teklifler ve işler girildikçe karne burada oluşacak.</p>
        </section>
      )}

      {status === 'unavailable' && (
        <section role="alert" className="alert">
          <div className="alert__icon" aria-hidden="true">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
              <circle cx="12" cy="12" r="10" />
              <path d="M12 8v5M12 16h.01" />
            </svg>
          </div>
          <div className="alert__body">
            <h2 className="alert__title">Sunucuya ulaşılamıyor</h2>
            <p className="alert__text">
              Karne şu anda yüklenemiyor. Bağlantınızı kontrol edip tekrar deneyin.
            </p>
          </div>
          <button type="button" className="alert__button" onClick={retry}>
            Tekrar dene
          </button>
        </section>
      )}
    </div>
  );
}
