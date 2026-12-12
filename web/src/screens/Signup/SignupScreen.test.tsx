import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { describe, expect, it, vi } from 'vitest';
import { SignupScreen } from './SignupScreen';

describe('SignupScreen (spec 0002)', () => {
  it('AC2 shows field errors and focuses the first', async () => {
    const problem = {
      status: 400,
      errors: { orgName: ['Kurum adı zorunludur.'], password: ['Parola en az 10 karakter olmalıdır.'] },
    };
    vi.stubGlobal(
      'fetch',
      vi.fn((input: RequestInfo | URL) =>
        Promise.resolve(
          String(input).endsWith('/antiforgery')
            ? new Response(null, { status: 204 })
            : new Response(JSON.stringify(problem), { status: 400 }),
        ),
      ),
    );
    const onSignedIn = vi.fn(() => Promise.resolve());
    render(
      <MemoryRouter>
        <SignupScreen onSignedIn={onSignedIn} />
      </MemoryRouter>,
    );

    await userEvent.type(screen.getByLabelText('Adınız soyadınız'), 'Selim Boreas');
    await userEvent.type(screen.getByLabelText('E-posta'), 'selim@boreas.com.tr');
    await userEvent.type(screen.getByLabelText('Parola'), 'kisa');
    await userEvent.click(screen.getByRole('button', { name: 'Kurumu oluştur' }));

    const orgName = screen.getByLabelText('Kurum adı');
    expect(await screen.findByText('Kurum adı zorunludur.')).toBeInTheDocument();
    expect(orgName).toHaveAttribute('aria-invalid', 'true');
    expect(orgName).toHaveAccessibleDescription('Kurum adı zorunludur.');
    expect(screen.getByLabelText('Parola')).toHaveAccessibleDescription(
      'Parola en az 10 karakter olmalıdır.',
    );
    expect(screen.getByLabelText('Adınız soyadınız')).not.toHaveAttribute('aria-invalid');
    expect(orgName).toHaveFocus();
    expect(onSignedIn).not.toHaveBeenCalled();
  });

  it('L6 a 400 without field errors still tells the user', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn((input: RequestInfo | URL) =>
        Promise.resolve(
          String(input).endsWith('/antiforgery')
            ? new Response(null, { status: 204 })
            : new Response(JSON.stringify({ status: 400, title: 'Geçersiz istek.' }), { status: 400 }),
        ),
      ),
    );
    render(
      <MemoryRouter>
        <SignupScreen onSignedIn={() => Promise.resolve()} />
      </MemoryRouter>,
    );

    await userEvent.click(screen.getByRole('button', { name: 'Kurumu oluştur' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Kayıt tamamlanamadı');
    expect(screen.getByRole('button', { name: 'Kurumu oluştur' })).toBeEnabled();
  });
});
