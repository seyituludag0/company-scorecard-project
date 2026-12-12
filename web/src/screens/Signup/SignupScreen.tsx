import { useRef, useState, type FormEvent } from 'react';
import { Link } from 'react-router';
import { fieldErrors, postJson } from '../../api/http';
import { AuthLayout } from '../Login/LoginScreen';

const FIELDS = [
  { name: 'displayName', label: 'Adınız soyadınız', type: 'text', autoComplete: 'name' },
  { name: 'orgName', label: 'Kurum adı', type: 'text', autoComplete: 'organization' },
  { name: 'email', label: 'E-posta', type: 'email', autoComplete: 'email' },
  { name: 'password', label: 'Parola', type: 'password', autoComplete: 'new-password' },
] as const;

/** Kurum kaydı — spec 0002, S-4: field errors from the server, the first invalid field focused. */
export function SignupScreen({ onSignedIn }: { onSignedIn: () => Promise<void> }) {
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [notice, setNotice] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const formRef = useRef<HTMLFormElement>(null);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setSubmitting(true);
    setNotice(null);
    try {
      const response = await postJson(
        '/api/auth/signup',
        Object.fromEntries(FIELDS.map((f) => [f.name, form.get(f.name)])),
      );
      if (response.ok) {
        await onSignedIn();
        return;
      }
      if (response.status === 400) {
        const found = await fieldErrors(response);
        setErrors(found);
        const first = FIELDS.find((f) => found[f.name]);
        if (first) {
          formRef.current?.querySelector<HTMLInputElement>(`[name="${first.name}"]`)?.focus();
        } else {
          // A refusal that names no field (e.g. the XSRF check): never fail silently (review round 1, L-6).
          setNotice('Kayıt tamamlanamadı. Sayfayı yenileyip tekrar deneyin.');
        }
      } else if (response.status === 429) {
        setNotice('Çok fazla deneme. Lütfen biraz sonra tekrar deneyin.');
      } else {
        setNotice('Sunucuya ulaşılamıyor. Bağlantınızı kontrol edip tekrar deneyin.');
      }
    } catch {
      setNotice('Sunucuya ulaşılamıyor. Bağlantınızı kontrol edip tekrar deneyin.');
    }
    setSubmitting(false);
  }

  return (
    <AuthLayout
      footer={
        <>
          Zaten hesabınız var mı? <Link to="/giris">Giriş yapın</Link>
        </>
      }
    >
      <div>
        <h1 className="auth__title">Kurumunuzu kaydedin</h1>
        <p className="auth__lead">
          Kurumunuz açılır ve siz Şirket Sahibi olarak giriş yaparsınız. Ekibinizi daha sonra davet
          edebilirsiniz.
        </p>
      </div>
      {notice && (
        <div role="alert" className="notice notice--error">
          {notice}
        </div>
      )}
      <form ref={formRef} className="form" onSubmit={submit} noValidate>
        {FIELDS.map((field) => {
          const error = errors[field.name];
          const id = `signup-${field.name}`;
          return (
            <div className="field" key={field.name}>
              <label htmlFor={id}>{field.label}</label>
              <input
                id={id}
                name={field.name}
                type={field.type}
                autoComplete={field.autoComplete}
                aria-invalid={error ? true : undefined}
                aria-describedby={error ? `${id}-error` : undefined}
              />
              {error && (
                <span id={`${id}-error`} className="field__error" role="alert">
                  {error}
                </span>
              )}
            </div>
          );
        })}
        <button type="submit" className="button" disabled={submitting}>
          {submitting ? 'Kurum oluşturuluyor…' : 'Kurumu oluştur'}
        </button>
      </form>
    </AuthLayout>
  );
}
