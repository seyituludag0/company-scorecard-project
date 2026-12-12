import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { KarneScreen } from './KarneScreen';

function healthy() {
  return new Response('Healthy', { status: 200 });
}

function unhealthy() {
  return new Response('Unhealthy', { status: 503 });
}

describe('KarneScreen (spec 0001)', () => {
  it('AC5 shows loading then the empty state without amounts or cards', async () => {
    let answer!: (r: Response) => void;
    vi.stubGlobal(
      'fetch',
      vi.fn(() => new Promise<Response>((resolve) => (answer = resolve))),
    );

    render(<KarneScreen />);

    expect(screen.getByRole('status')).toHaveTextContent('Yükleniyor…');
    answer(healthy());

    expect(await screen.findByRole('heading', { name: 'Henüz veri yok' })).toBeInTheDocument();
    expect(screen.getByText('Teklifler ve işler girildikçe karne burada oluşacak.')).toBeInTheDocument();
    expect(screen.getByText('Tüm tutarlar KDV hariç')).toBeInTheDocument();
    expect(screen.queryByRole('status')).not.toBeInTheDocument();
    expect(screen.queryByText(/₺|\d/)).not.toBeInTheDocument();
    expect(screen.queryAllByRole('article')).toHaveLength(0);
  });

  it('AC7 unreachable shows alert; retry recovers', async () => {
    const fetch = vi.fn<typeof globalThis.fetch>().mockRejectedValueOnce(new TypeError('Failed to fetch'));
    fetch.mockResolvedValueOnce(healthy());
    vi.stubGlobal('fetch', fetch);

    render(<KarneScreen />);

    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent('Sunucuya ulaşılamıyor');
    await userEvent.click(screen.getByRole('button', { name: 'Tekrar dene' }));

    expect(await screen.findByRole('heading', { name: 'Henüz veri yok' })).toBeInTheDocument();
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });

  it('AC7 retry failure keeps the alert and stays retryable', async () => {
    const fetch = vi.fn<typeof globalThis.fetch>().mockResolvedValueOnce(unhealthy());
    fetch.mockRejectedValueOnce(new TypeError('Failed to fetch'));
    fetch.mockResolvedValueOnce(healthy());
    vi.stubGlobal('fetch', fetch);

    render(<KarneScreen />);

    await screen.findByRole('alert');
    await userEvent.click(screen.getByRole('button', { name: 'Tekrar dene' }));
    expect(await screen.findByRole('alert')).toHaveTextContent('Sunucuya ulaşılamıyor');

    await userEvent.click(screen.getByRole('button', { name: 'Tekrar dene' }));
    expect(await screen.findByRole('heading', { name: 'Henüz veri yok' })).toBeInTheDocument();
    expect(fetch).toHaveBeenCalledTimes(3);
  });
});
