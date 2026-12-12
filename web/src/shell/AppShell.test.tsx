import { act, render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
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
