import { useState } from 'react';
import { Alert, Button, IconButton, InputAdornment, TextField } from '@mui/material';
import VisibilityRoundedIcon from '@mui/icons-material/VisibilityRounded';
import VisibilityOffRoundedIcon from '@mui/icons-material/VisibilityOffRounded';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import { Link, Navigate, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth';
import { errorMessage } from '../api';
import './AuthPages.css';

type AuthVariant = 'login' | 'register' | 'account';

export function AuthFrame({ children, subtitle, variant = 'account' }: {
  children: React.ReactNode;
  subtitle: string;
  variant?: AuthVariant;
}) {
  const isRegister = variant === 'register';
  return <main className={`vet-auth vet-auth-${variant}`}>
    <header className="vet-auth-header">
      <Link to="/" className="vet-auth-brand"><span><PetsRoundedIcon /></span><b>VetCare<small>ÁLLATORVOSI RENDELŐ</small></b></Link>
      <Link to="/" className="vet-auth-home">← Vissza a kezdőlapra</Link>
    </header>
    <div className="vet-auth-grid">
      <aside className="vet-auth-welcome">
        <span className="vet-auth-pill"><i /> VETCARE GAZDI- ÉS RENDELŐI PORTÁL</span>
        <div className="vet-auth-paw"><PetsRoundedIcon /></div>
        <h2>{isRegister ? <>Kedvence<br />egészsége<br /><em>egy helyen.</em></> : variant === 'login' ? <>Jó újra<br />látni.</> : <>Gondoskodás<br /><em>minden nap.</em></>}</h2>
        <p>{isRegister
          ? 'Hozz létre gazdi fiókot, és tartsd kézben az időpontokat és az egészségügyi előzményeket.'
          : 'Jelentkezz be, hogy elérd a kisállatok adatait, időpontjait és egészségügyi előzményeit.'}</p>
        {isRegister ? <div className="vet-auth-steps">
          <div><i>1</i><span><b>Fiók létrehozása</b><small>Add meg az alapadataidat és az e-mail-címedet.</small></span></div>
          <div><i>2</i><span><b>E-mail-cím megerősítése</b><small>A kapott hivatkozással aktiváld a fiókodat.</small></span></div>
          <div><i>3</i><span><b>Kisállat hozzáadása</b><small>Ezután foglalhatsz időpontot és követheted az adatokat.</small></span></div>
        </div> : <div className="vet-auth-benefits">
          <div><i>✓</i><span><b>Saját állatok és fontos adatok</b><small>Minden, ami kedvence gondozásához kell.</small></span></div>
          <div><i>✓</i><span><b>Időpontok egy helyen</b><small>Kövesd a lefoglalt viziteket és teendőket.</small></span></div>
          <div><i>✓</i><span><b>Biztonságos hozzáférés</b><small>Mindenki csak a szerepkörének megfelelő adatot látja.</small></span></div>
        </div>}
        {isRegister
          ? <div className="vet-auth-note">A rendelői dolgozók fiókját az adminisztrátor hozza létre.</div>
          : <div className="vet-auth-register-callout"><small>GAZDI VAGY ÉS MÉG NINCS FIÓKOD?</small><Link to="/regisztracio">Hozz létre saját fiókot →</Link></div>}
      </aside>
      <section className="vet-auth-card">
        <span className="vet-auth-eyebrow">{isRegister ? 'ÚJ GAZDI FIÓK' : variant === 'login' ? 'BELÉPÉS A VETCARE-BE' : 'VETCARE FIÓK'}</span>
        <h1>{subtitle}</h1>
        {children}
      </section>
    </div>
    <footer className="vet-auth-footer">VetCare <span>·</span> Átlátható gondoskodás minden kis páciensnek</footer>
  </main>;
}

export function LoginPage() {
  const { user, login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [show, setShow] = useState(false);
  const [error, setError] = useState('');
  const [help, setHelp] = useState(false);
  const [busy, setBusy] = useState(false);
  if (user) return <Navigate to="/dashboard" replace />;
  const submit = async (event: React.FormEvent) => {
    event.preventDefault(); setError(''); setBusy(true);
    try { await login(email, password); navigate('/dashboard'); }
    catch (err) { setError(errorMessage(err)); }
    finally { setBusy(false); }
  };
  return <AuthFrame subtitle="Bejelentkezés" variant="login">
    <p className="vet-auth-description">Add meg a fiókodhoz tartozó e-mail-címet és jelszót.</p>
    <form className="vet-auth-form" onSubmit={submit}>
      {error && <Alert severity="error">{error}</Alert>}
      <TextField label="E-mail cím" type="email" value={email} onChange={(event) => setEmail(event.target.value)} required autoComplete="email" fullWidth />
      <TextField label="Jelszó" type={show ? 'text' : 'password'} value={password} onChange={(event) => setPassword(event.target.value)} required autoComplete="current-password" fullWidth InputProps={{ endAdornment: <InputAdornment position="end"><IconButton onClick={() => setShow(!show)} edge="end" aria-label="Jelszó megjelenítése">{show ? <VisibilityOffRoundedIcon /> : <VisibilityRoundedIcon />}</IconButton></InputAdornment> }} />
      <button type="button" className="vet-auth-forgot" onClick={() => setHelp(!help)}>Elfelejtetted a jelszavad?</button>
      {help && <Alert severity="info">A jelszó-visszaállítás még nincs bekapcsolva. Kérj segítséget a rendelő adminisztrátorától.</Alert>}
      <Button type="submit" variant="contained" disableElevation fullWidth disabled={busy}>{busy ? 'Belépés…' : 'Bejelentkezés'}</Button>
    </form>
    <div className="vet-auth-switch">Gazdiként még nincs fiókod? <Link to="/regisztracio">Regisztrálj gazdiként</Link></div>
    <div className="vet-auth-staff-note"><b>Rendelői munkatárs vagy?</b><span>A belépéshez az adminisztrátortól kapott meghívóra van szükséged.</span></div>
  </AuthFrame>;
}

export function RegisterPage() {
  const { user, register } = useAuth();
  const navigate = useNavigate();
  const [form, setForm] = useState({ firstName: '', lastName: '', email: '', password: '', confirmPassword: '' });
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  if (user) return <Navigate to="/dashboard" replace />;
  const change = (key: keyof typeof form) => (event: React.ChangeEvent<HTMLInputElement>) => setForm({ ...form, [key]: event.target.value });
  const submit = async (event: React.FormEvent) => {
    event.preventDefault(); setError('');
    if (form.password !== form.confirmPassword) { setError('A két jelszó nem egyezik.'); return; }
    setBusy(true);
    try { const result = await register(form); navigate(`/regisztracio-sikeres?email=${encodeURIComponent(result.email)}`); }
    catch (err) { setError(errorMessage(err)); }
    finally { setBusy(false); }
  };
  return <AuthFrame subtitle="Regisztráció" variant="register">
    <p className="vet-auth-description">A fiók aktiválásához e-mailben küldünk megerősítő hivatkozást.</p>
    <form className="vet-auth-form vet-auth-register-form" onSubmit={submit}>
      {error && <Alert severity="error">{error}</Alert>}
      <div className="vet-auth-name-fields"><TextField label="Keresztnév" value={form.firstName} onChange={change('firstName')} required fullWidth /><TextField label="Vezetéknév" value={form.lastName} onChange={change('lastName')} required fullWidth /></div>
      <TextField label="E-mail cím" type="email" value={form.email} onChange={change('email')} required autoComplete="email" fullWidth />
      <TextField label="Jelszó" type="password" value={form.password} onChange={change('password')} required autoComplete="new-password" helperText="Legalább 8 karakter, kis- és nagybetű, szám és speciális karakter." fullWidth />
      <TextField label="Jelszó megerősítése" type="password" value={form.confirmPassword} onChange={change('confirmPassword')} required autoComplete="new-password" fullWidth />
      <Button type="submit" variant="contained" disableElevation fullWidth disabled={busy}>{busy ? 'Fiók létrehozása…' : 'Fiók létrehozása'}</Button>
    </form>
    <div className="vet-auth-switch">Már van fiókod? <Link to="/bejelentkezes">Jelentkezz be</Link></div>
  </AuthFrame>;
}
