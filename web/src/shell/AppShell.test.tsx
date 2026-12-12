import { act, cleanup, render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { App } from '../App';
import type { SessionUser } from '../auth/useSession';
import { AppShell } from './AppShell';

const PHONE_QUERY = '(max-width: 767.98px)';

/** A controllable matchMedia: jsdom has none, and the phone layout is decided by this query. */
function stubViewport(phone: boolean) {
  const listeners = new Set<(e: MediaQueryListEvent) => void>();
  let matches = phone;
  vi.stubGlobal('matchMedia', (query: string) => ({
    get matches() {
      return query === PHONE_QUERY ? matches : false;
    },
    media: query,
    addEventListener: (_: string, l: (e: MediaQueryListEvent) => void) => listeners.add(l),
    removeEventListener: (_: string, l: (e: MediaQueryListEvent) => void) => listeners.delete(l),
  }));
  return (toPhone: boolean) =>
    act(() => {
      matches = toPhone;
      listeners.forEach((l) => l({ matches: toPhone, media: PHONE_QUERY } as MediaQueryListEvent));
    });
}

const SOON = ['Teklif Hattı', 'İşler ve Gelir', 'Giderler', 'Hedefler', 'Ayarlar'];

describe('AppShell (spec 0001)', () => {
  it('AC6 Karne is current; five items are disabled, labelled yakında and not focusable', async () => {
    stubViewport(false);
    render(
      <AppShell>
        <p>içerik</p>
      </AppShell>,
    );

    const nav = screen.getByRole('navigation', { name: 'Ana menü' });
    expect(within(nav).getByText('Karne').closest('[aria-current]')).toHaveAttribute('aria-current', 'page');

    for (const label of SOON) {
      const item = within(nav).getByText(label).closest('[aria-disabled]');
      expect(item).toHaveAttribute('aria-disabled', 'true');
      expect(item).toHaveTextContent('yakında');
      expect(item).not.toHaveAttribute('tabindex');
      expect(item?.tagName).not.toMatch(/^(A|BUTTON)$/);
    }
    expect(within(nav).queryAllByRole('link')).toHaveLength(0);
    expect(within(nav).queryAllByRole('button')).toHaveLength(0);

    await userEvent.click(within(nav).getByText('Giderler'));
    await userEvent.tab();
    expect(screen.getByText('içerik')).toBeInTheDocument();
    expect(nav).not.toContainElement(document.activeElement as HTMLElement);
  });

  it('AC8 below 768px menu button toggles the menu, announces state, Escape closes', async () => {
    stubViewport(true);
    render(
      <AppShell>
        <p>içerik</p>
      </AppShell>,
    );

    expect(screen.queryByRole('navigation', { name: 'Ana menü' })).not.toBeInTheDocument();
    const button = screen.getByRole('button', { name: 'Menüyü aç' });
    expect(button).toHaveAttribute('aria-expanded', 'false');

    await userEvent.click(button);
    expect(screen.getByRole('button', { name: 'Menüyü kapat' })).toHaveAttribute('aria-expanded', 'true');
    expect(screen.getByRole('navigation', { name: 'Ana menü' })).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Menüyü kapat' }));
    expect(screen.queryByRole('navigation', { name: 'Ana menü' })).not.toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Menüyü aç' }));
    await userEvent.keyboard('{Escape}');
    expect(screen.queryByRole('navigation', { name: 'Ana menü' })).not.toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Menüyü aç' })).toHaveAttribute('aria-expanded', 'false');
    expect(screen.getByText('içerik')).toBeInTheDocument();
  });

  it('AC8 widening to 768px closes the menu and shows the sidebar', async () => {
    const resize = stubViewport(true);
    render(
      <AppShell>
        <p>içerik</p>
      </AppShell>,
    );
    await userEvent.click(screen.getByRole('button', { name: 'Menüyü aç' }));

    resize(false);

    expect(screen.queryByRole('button', { name: /Menüyü/ })).not.toBeInTheDocument();
    expect(screen.getByRole('navigation', { name: 'Ana menü' })).toBeInTheDocument();
    expect(screen.getByText('içerik')).toBeInTheDocument();

    resize(true);
    expect(screen.getByRole('button', { name: 'Menüyü aç' })).toHaveAttribute('aria-expanded', 'false');
  });
});

const SELIM: SessionUser = {
  displayName: 'Selim Boreas',
  email: 'selim@boreas.com.tr',
  role: 'Owner',
  orgName: 'Boreas Mühendislik A.Ş.',
};

/** The API as the SPA sees it: one session that sign-out ends. */
function stubApi(signedIn: boolean) {
  let session = signedIn;
  const fetch = vi.fn((input: RequestInfo | URL) => {
    const url = String(input);
    if (url === '/api/auth/me') {
      return Promise.resolve(
        session ? new Response(JSON.stringify(SELIM), { status: 200 }) : new Response(null, { status: 401 }),
      );
    }
    if (url === '/api/auth/logout') {
      session = false;
      return Promise.resolve(new Response(null, { status: 204 }));
    }
    if (url === '/health') return Promise.resolve(new Response('Healthy', { status: 200 }));
    return Promise.resolve(new Response(null, { status: 204 }));
  });
  vi.stubGlobal('fetch', fetch);
  return fetch;
}

function renderAppAt(path: string) {
  window.history.pushState({}, '', path);
  render(<App />);
}

describe('App and AppShell (spec 0002)', () => {
  it('AC9 unauthenticated shows login; signed in on login path shows Karne', async () => {
    stubViewport(false);
    stubApi(false);
    renderAppAt('/');
    expect(await screen.findByRole('heading', { name: 'Giriş yap' })).toBeInTheDocument();
    expect(window.location.pathname).toBe('/giris');
    expect(screen.queryByRole('navigation', { name: 'Ana menü' })).not.toBeInTheDocument();
    cleanupApp();

    stubApi(true);
    renderAppAt('/kayit');
    expect(await screen.findByRole('heading', { name: 'Karne', level: 1 })).toBeInTheDocument();
    expect(window.location.pathname).toBe('/');
  });

  it('AC11 user menu shows name, role, avatar, email; keyboard and Escape', async () => {
    stubViewport(false);
    render(
      <AppShell user={SELIM} onLogout={() => {}}>
        <p>içerik</p>
      </AppShell>,
    );

    const button = screen.getByRole('button', { name: /Selim Boreas/ });
    expect(button).toHaveTextContent('Şirket Sahibi');
    expect(button).toHaveTextContent('SB');
    expect(button).toHaveAttribute('aria-expanded', 'false');

    button.focus();
    await userEvent.keyboard('{Enter}');
    const panel = document.getElementById(button.getAttribute('aria-controls')!)!;
    expect(button).toHaveAttribute('aria-expanded', 'true');
    expect(panel).toHaveTextContent('selim@boreas.com.tr');
    expect(within(panel).getByRole('button', { name: 'Çıkış yap' })).toBeInTheDocument();
    expect(screen.queryByRole('menu')).not.toBeInTheDocument(); // a disclosure, not an ARIA menu (L-5)

    await userEvent.keyboard('{Escape}');
    expect(screen.queryByText('selim@boreas.com.tr')).not.toBeInTheDocument();
    expect(button).toHaveAttribute('aria-expanded', 'false');
    expect(button).toHaveFocus();
  });

  it('AC11 phone menu shows user, org and logout', async () => {
    stubViewport(true);
    render(
      <AppShell user={SELIM} onLogout={() => {}}>
        <p>içerik</p>
      </AppShell>,
    );

    await userEvent.click(screen.getByRole('button', { name: 'Menüyü aç' }));

    expect(screen.getByText('Selim Boreas')).toBeInTheDocument();
    expect(screen.getByText('Şirket Sahibi · Boreas Mühendislik A.Ş.')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Çıkış yap' })).toBeInTheDocument();
  });

  it('AC8 logout from user menu and phone menu shows login', async () => {
    stubViewport(false);
    const fetch = stubApi(true);
    renderAppAt('/');
    await userEvent.click(await screen.findByRole('button', { name: /Selim Boreas/ }));
    await userEvent.click(screen.getByRole('button', { name: 'Çıkış yap' }));

    expect(await screen.findByRole('heading', { name: 'Giriş yap' })).toBeInTheDocument();
    expect(window.location.pathname).toBe('/giris');
    expect(fetch).toHaveBeenCalledWith('/api/auth/logout', expect.objectContaining({ method: 'POST' }));
    cleanupApp();

    stubViewport(true);
    stubApi(true);
    renderAppAt('/');
    await userEvent.click(await screen.findByRole('button', { name: 'Menüyü aç' }));
    await userEvent.click(screen.getByRole('button', { name: 'Çıkış yap' }));

    expect(await screen.findByRole('heading', { name: 'Giriş yap' })).toBeInTheDocument();
  });
});

describe('Sign-out failure (spec 0002, review round 1 L-2)', () => {
  it('L2 a failed sign-out keeps the session and says so', async () => {
    stubViewport(false);
    const api = stubApi(true);
    renderAppAt('/');
    const healthy = api.getMockImplementation()!;
    api.mockImplementation((input: RequestInfo | URL) =>
      String(input) === '/api/auth/logout'
        ? Promise.resolve(new Response(null, { status: 500 }))
        : healthy(input),
    );

    await userEvent.click(await screen.findByRole('button', { name: /Selim Boreas/ }));
    await userEvent.click(screen.getByText('Çıkış yap'));

    expect(await screen.findByRole('alert')).toHaveTextContent('Çıkış yapılamadı');
    expect(screen.queryByRole('heading', { name: 'Giriş yap' })).not.toBeInTheDocument();
    expect(window.location.pathname).toBe('/');
  });
});

function cleanupApp() {
  cleanup();
  vi.unstubAllGlobals();
}
