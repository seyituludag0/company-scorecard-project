import { useState } from 'react';
import { BrowserRouter, Navigate, Route, Routes, useNavigate } from 'react-router';
import { useSession } from './auth/useSession';
import { KarneScreen } from './screens/Karne/KarneScreen';
import { LoginScreen } from './screens/Login/LoginScreen';
import { SignupScreen } from './screens/Signup/SignupScreen';
import { AppShell } from './shell/AppShell';

const LOGOUT_FAILED = 'Çıkış yapılamadı. Bağlantınızı kontrol edip tekrar deneyin.';

/** Spec 0002, AC-9: without a session only Giriş and Kayıt; with one, those addresses show Karne. */
function Screens() {
  const { session, refresh, logout } = useSession();
  const navigate = useNavigate();
  const [logoutFailed, setLogoutFailed] = useState(false);

  if (session.state === 'loading') {
    return (
      <p role="status" className="loading">
        Yükleniyor…
      </p>
    );
  }

  const signedIn = async () => {
    await refresh();
    await navigate('/', { replace: true });
  };

  if (session.state === 'signedIn') {
    const signOut = async () => {
      if (!(await logout())) {
        setLogoutFailed(true);
        return;
      }
      setLogoutFailed(false);
      await navigate('/giris', { replace: true });
    };
    return (
      <Routes>
        <Route path="/giris" element={<Navigate to="/" replace />} />
        <Route path="/kayit" element={<Navigate to="/" replace />} />
        <Route
          path="*"
          element={
            <AppShell
              user={session.user}
              onLogout={() => void signOut()}
              logoutError={logoutFailed ? LOGOUT_FAILED : undefined}
            >
              <KarneScreen />
            </AppShell>
          }
        />
      </Routes>
    );
  }

  // Anonymous, or the session could not be read: the server decides again at sign-in.
  return (
    <Routes>
      <Route path="/kayit" element={<SignupScreen onSignedIn={signedIn} />} />
      <Route path="/giris" element={<LoginScreen onSignedIn={signedIn} />} />
      <Route path="*" element={<Navigate to="/giris" replace />} />
    </Routes>
  );
}

export function App() {
  return (
    <BrowserRouter>
      <Screens />
    </BrowserRouter>
  );
}
