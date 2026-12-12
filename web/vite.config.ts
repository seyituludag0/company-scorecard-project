import react from '@vitejs/plugin-react';
import { loadEnv } from 'vite';
import { defineConfig } from 'vitest/config';

// Development only: the SPA proxies the API to the Host (dotnet run). Same-origin serving in
// production comes with the identity spec (plan 0001, risk R-7).
export default defineConfig(({ mode }) => ({
  plugins: [react()],
  server: {
    proxy: Object.fromEntries(
      ['/health', '/api'].map((path) => [
        path,
        loadEnv(mode, '.', '').SCORECARD_API || 'http://localhost:5000',
      ]),
    ),
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./vitest.setup.ts'],
    // docs/testing.md, Determinism: fixed time zone and locale, single run (no watch) in check.
    env: { TZ: 'Europe/Istanbul', LANG: 'tr_TR.UTF-8', VITE_DISABLE_MOTION: '1' },
  },
}));
