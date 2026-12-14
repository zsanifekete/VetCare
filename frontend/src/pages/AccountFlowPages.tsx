import { useEffect, useState } from 'react';
import { Alert, Button, TextField } from '@mui/material';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { apiService, errorMessage } from '../api';
import { AuthFrame } from './AuthPages';

export function RegistrationSentPage(){
  const [params]=useSearchParams();
  const email=params.get('email')??'';
  const [message,setMessage]=useState('');
  const [error,setError]=useState('');
  const [busy,setBusy]=useState(false);
  const resend=async()=>{setBusy(true);setError('');try{const result=await apiService.resendConfirmation(email);setMessage(result.message??'Ha a fiók megerősítésre vár, új hivatkozást küldtünk.');}catch(e){setError(errorMessage(e));}finally{setBusy(false);}};
  return <AuthFrame subtitle="Már csak egy lépés."><p className="auth-description">Elküldtük a megerősítő hivatkozást a <strong>{email}</strong> címre. A fiókod a cím megerősítése után használható.</p>{message&&<Alert severity="success">{message}</Alert>}{error&&<Alert severity="error">{error}</Alert>}<Button onClick={resend} disabled={busy||!email} variant="outlined" fullWidth>{busy?'Küldés…':'Nem kaptad meg? Küldjük újra'}</Button><div className="auth-switch"><Link to="/bejelentkezes">Vissza a bejelentkezéshez</Link></div></AuthFrame>;
}

export function EmailConfirmationPage(){
  const [params]=useSearchParams();
  const email=params.get('email')??'';
  const token=params.get('token')??'';
  const [state,setState]=useState<'loading'|'success'|'error'>('loading');
  const [error,setError]=useState('');
  useEffect(()=>{let mounted=true;apiService.confirmEmail({email,token}).then(()=>{if(mounted)setState('success');}).catch((e)=>{if(mounted){setError(errorMessage(e));setState('error');}});return()=>{mounted=false;};},[email,token]);
  return <AuthFrame subtitle={state==='loading'?'E-mail-cím ellenőrzése…':state==='success'?'Sikeres megerősítés!':'Nem sikerült megerősíteni'}>{state==='loading'?<p className="auth-description">Egy pillanat, ellenőrizzük a hivatkozást.</p>:state==='success'?<><p className="auth-description">A <strong>{email}</strong> cím megerősítése kész. Most már bejelentkezhetsz.</p><Button component={Link} to="/bejelentkezes" variant="contained" fullWidth>Bejelentkezés</Button></>:<><Alert severity="error">{error}</Alert><p className="auth-description">Kérj új megerősítő hivatkozást, vagy lépj kapcsolatba a rendelővel.</p><Button component={Link} to={`/regisztracio-sikeres?email=${encodeURIComponent(email)}`} variant="outlined" fullWidth>Új hivatkozás kérése</Button></>}</AuthFrame>;
}

export function InvitationActivationPage(){
  const [params]=useSearchParams();
  const navigate=useNavigate();
  const email=params.get('email')??'';
  const token=params.get('token')??'';
  const [password,setPassword]=useState('');
  const [confirmPassword,setConfirmPassword]=useState('');
  const [error,setError]=useState('');
  const [busy,setBusy]=useState(false);
  const submit=async(event:React.FormEvent)=>{event.preventDefault();setError('');if(password!==confirmPassword){setError('A két jelszó nem egyezik.');return;}setBusy(true);try{await apiService.completeInvitation({email,token,password,confirmPassword});navigate('/bejelentkezes?invitation=accepted');}catch(e){setError(errorMessage(e));}finally{setBusy(false);}};
  return <AuthFrame subtitle="Állítsd be a jelszavad."><p className="auth-description">A meghívó a <strong>{email}</strong> címhez szól. A fiók aktiválásához adj meg egy jelszót.</p><form className="auth-form" onSubmit={submit}>{error&&<Alert severity="error">{error}</Alert>}<TextField label="Új jelszó" type="password" value={password} onChange={e=>setPassword(e.target.value)} autoComplete="new-password" required fullWidth/><TextField label="Jelszó megerősítése" type="password" value={confirmPassword} onChange={e=>setConfirmPassword(e.target.value)} autoComplete="new-password" required fullWidth/><Button type="submit" variant="contained" fullWidth disabled={busy||!email||!token}>{busy?'Aktiválás…':'Fiók aktiválása'}</Button></form></AuthFrame>;
}
