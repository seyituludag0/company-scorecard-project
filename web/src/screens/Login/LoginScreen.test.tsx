import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { describe, expect, it, vi } from 'vitest';
import { LoginScreen } from './LoginScreen';

function answerLoginWith(status: number) {
  vi.stubGlobal(
    'fetch',
    vi.fn((input: RequestInfo | URL) =>
      Promise.resolve(
        String(input).endsWith('/antiforgery')
          ? new Response(null, { status: 204 })
          : new Response(status === 204 ? null : JSON.stringify({ status }), { status }),
      ),
    ),
  );
}

async function submitLogin() {
  const onSignedIn = vi.fn(() => Promise.resolve());
  render(
    <MemoryRouter>
      <LoginScreen onSignedIn={onSignedIn} />
    </MemoryRouter>,
  );
  await userEvent.type(screen.getByLabelText('E-posta'), 'asli@boreas.com.tr');
  await userEvent.type(screen.getByLabelText('Parola'), 'parola-1234');
  await userEvent.click(screen.getByRole('button', { name: 'Giriş yap' }));
  return onSignedIn;
}

describe('LoginScreen (spec 0002)', () => {
  it('AC4 shows the generic error', async () => {
    answerLoginWith(401);

    const onSignedIn = await submitLogin();

    expect(await screen.findByRole('alert')).toHaveTextContent('E-posta veya parola hatalı.');
    expect(onSignedIn).not.toHaveBeenCalled();
    expect(screen.getByRole('button', { name: 'Giriş yap' })).toBeEnabled();
  });

  it('AC5 shows the lock message', async () => {
    answerLoginWith(423);

    await submitLogin();

    expect(await screen.findByRole('alert')).toHaveTextContent(
      'Güvenliğiniz için giriş 15 dakika durduruldu',
    );
  });

  it('AC4 signs in on success', async () => {
    answerLoginWith(204);

    const onSignedIn = await submitLogin();

    expect(onSignedIn).toHaveBeenCalledOnce();
    const login = vi.mocked(fetch).mock.calls.find(([url]) => String(url) === '/api/auth/login');
    expect(JSON.parse(String(login?.[1]?.body))).toEqual({
      email: 'asli@boreas.com.tr',
      password: 'parola-1234',
      rememberMe: false,
    });
  });
});
