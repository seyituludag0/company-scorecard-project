import { useState, type FormEvent, type ReactNode } from 'react';
import { Link } from 'react-router';
import { postJson } from '../../api/http';

/** The brand and card shared by Giriş and Kayıt (mockup S-1…S-4). */
export function AuthLayout({ children, footer }: { children: ReactNode; footer: ReactNode }) {
  return (
    <div className="auth">
      <main className="auth__main">
        <div className="auth__brand">
          ŞİRKET <span className="auth__brand-accent">KARNESİ</span>
        </div>
        <section className="auth__card">{children}</section>
        <p className="auth__footer">{footer}</p>
      </main>
    </div>
  );
}

type Notice = { kind: 'error' | 'warning'; text: string } | null;

const NOTICES: Record<number, Notice> = {
  401: { kind: 'error', text: 'E-posta veya parola hatalı.' },
  423: {
    kind: 'warning',
    text: 'Çok fazla başarısız deneme. Güvenliğiniz için giriş 15 dakika durduruldu; sonra tekrar deneyin.',
  },
  429: { kind: 'warning', text: 'Çok fazla deneme. Lütfen biraz sonra tekrar deneyin.' },
};

const UNREACHABLE: Notice = {
  kind: 'error',
  text: 'Sunucuya ulaşılamıyor. Bağlantınızı kontrol edip tekrar deneyin.',
};

/** Giriş — spec 0002, S-1 (empty), S-2 (wrong credentials), S-3 (lock / rate limit). */
export function LoginScreen({ onSignedIn }: { onSignedIn: () => Promise<void> }) {
  const [notice, setNotice] = useState<Notice>(null);
  const [submitting, setSubmitting] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setSubmitting(true);
    setNotice(null);
    try {
      const response = await postJson('/api/auth/login', {
        email: form.get('email'),
        password: form.get('password'),
        rememberMe: form.get('rememberMe') === 'on',
      });
      if (response.ok) {
        await onSignedIn();
        return;
      }
      setNotice(NOTICES[response.status] ?? UNREACHABLE);
    } catch {
      setNotice(UNREACHABLE);
    }
    setSubmitting(false);
  }

  return (
    <AuthLayout
      footer={
        <>
          Hesabınız yok mu? <Link to="/kayit">Kurumunuzu kaydedin</Link>
        </>
      }
    >
      <div>
        <h1 className="auth__title">Giriş yap</h1>
        <p className="auth__lead">Kurumunuzun karnesine erişmek için giriş yapın.</p>
      </div>
      {notice && (
        <div role="alert" className={`notice notice--${notice.kind}`}>
          {notice.text}
        </div>
      )}
      <form className="form" onSubmit={submit} noValidate>
        <div className="field">
          <label htmlFor="login-email">E-posta</label>
          <input id="login-email" name="email" type="email" autoComplete="username" required />
        </div>
        <div className="field">
          <label htmlFor="login-password">Parola</label>
          <input
            id="login-password"
            name="password"
            type="password"
            autoComplete="current-password"
            required
          />
        </div>
        <label className="check">
          <input name="rememberMe" type="checkbox" /> Beni hatırla (14 gün)
        </label>
        <button type="submit" className="button" disabled={submitting}>
          {submitting ? 'Giriş yapılıyor…' : 'Giriş yap'}
        </button>
      </form>
    </AuthLayout>
  );
}
