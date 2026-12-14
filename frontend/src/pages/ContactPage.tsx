import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import AccessTimeRoundedIcon from '@mui/icons-material/AccessTimeRounded';
import LocationOnOutlinedIcon from '@mui/icons-material/LocationOnOutlined';
import MailOutlineRoundedIcon from '@mui/icons-material/MailOutlineRounded';
import PhoneInTalkOutlinedIcon from '@mui/icons-material/PhoneInTalkOutlined';
import CalendarMonthOutlinedIcon from '@mui/icons-material/CalendarMonthOutlined';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import { Button, Chip } from '@mui/material';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';
import { PublicHeader } from '../components/PublicHeader';
import './LandingPage.css';
import './ServicesPages.css';

function ContactMapIllustration() {
  return <div className="clinic-contact-map" role="img" aria-label="A VetCare fiktív címének térképszerű illusztrációja">
    <svg viewBox="0 0 760 400" aria-hidden="true" focusable="false">
      <rect width="760" height="400" fill="#edf1e8" />
      <path d="M-30 97 790 300M-35 284 790 70M122-25l161 460M452-25 312 430M675-30 542 430" fill="none" stroke="#fff" strokeWidth="32" strokeLinecap="round" />
      <path d="M-30 97 790 300M-35 284 790 70M122-25l161 460M452-25 312 430M675-30 542 430" fill="none" stroke="#d8e1d6" strokeWidth="2" strokeDasharray="8 9" />
      <path d="M53 32h114v72H53zm171 0h83v57h-83zm260 6h119v66H484zm143 121h100v76H627zM65 220h104v83H65zm204 81h116v75H269zm228-63h97v94h-97z" fill="#dce8da" />
      <path d="M85 125h68v49H85zm323-86h51v59h-51zM195 221h61v58h-61zm386 96h52v53h-52z" fill="#e6d9c7" />
      <path d="M377 135c-28 0-51 22-51 50 0 39 51 98 51 98s51-59 51-98c0-28-23-50-51-50z" fill="#226653" />
      <circle cx="377" cy="185" r="18" fill="#fff"/><path d="M377 174v22m-8-7c3 7 13 7 16 0" fill="none" stroke="#226653" strokeWidth="3" strokeLinecap="round" />
      <rect x="285" y="302" width="184" height="42" rx="18" fill="#fff"/><text x="377" y="328" textAnchor="middle" fill="#345443" fontSize="13" fontFamily="Arial" fontWeight="700">VETCARE · LIGET TÉR</text>
    </svg>
    <span className="clinic-contact-map-note">Sematikus térkép · fiktív helyszín</span>
  </div>;
}

export function ContactPage() {
  const { user } = useAuth();
  const bookingPath = user ? '/idopontok' : '/regisztracio';
  return <main className="clinic-home clinic-public-subpage clinic-contact-page">
    <PublicHeader />
    <section className="clinic-contact-hero">
      <div><span className="clinic-eyebrow"><i /> KERESSEN MINKET</span><h1>Kapcsolat<br /><em>a VetCare-rel.</em></h1><p>Kérdése van a rendelőről vagy időpontot szeretne? A bemutató oldalon megtalálja a fiktív elérhetőségeket és az online foglalás útját.</p><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontot foglalok</Button></div>
      <div className="clinic-contact-hero-mark"><span><PetsMark /></span><strong>Figyelmes válasz,<br />gondos ellátás.</strong><small>Fiktív rendelő · projektbemutató</small></div>
    </section>
    <div className="clinic-fiction-banner"><Chip label="FIKTÍV ELÉRHETŐSÉGEK" /><span>A cím, a telefonszám, az e-mail-cím és a nyitvatartás mintadat. Valós kapcsolatfelvételre nem alkalmasak.</span></div>
    <section className="clinic-contact-layout">
      <div className="clinic-contact-info-grid">
        <article className="clinic-contact-info-card"><span className="clinic-contact-info-icon"><LocationOnOutlinedIcon /></span><div><h2>Címünk</h2><p>1111 Budapest,<br />Liget tér 4.</p><small>Fiktív cím</small></div></article>
        <article className="clinic-contact-info-card"><span className="clinic-contact-info-icon clinic-contact-icon-peach"><PhoneInTalkOutlinedIcon /></span><div><h2>Telefon</h2><p>+36 1 555 0142</p><small>Fiktív telefonszám</small></div></article>
        <article className="clinic-contact-info-card"><span className="clinic-contact-info-icon clinic-contact-icon-blue"><MailOutlineRoundedIcon /></span><div><h2>E-mail</h2><p><a href="mailto:kapcsolat@vetcare.example">kapcsolat@vetcare.example</a></p><small>Bemutató e-mail-cím</small></div></article>
        <article className="clinic-contact-info-card"><span className="clinic-contact-info-icon clinic-contact-icon-sand"><AccessTimeRoundedIcon /></span><div><h2>Nyitvatartás</h2><p>Hétfő–péntek: 8:00–18:00<br />Szombat: 9:00–13:00<br />Vasárnap: zárva</p><small>Mintanyitvatartás</small></div></article>
      </div>
      <aside className="clinic-contact-booking-card"><div className="clinic-contact-info-icon"><CalendarMonthOutlinedIcon /></div><span>ONLINE IDŐPONTFOGLALÁS</span><h2>Foglaljon időpontot kényelmesen.</h2><p>A gazdi fiókjában kiválaszthatja kedvencét és áttekintheti a foglalható időpontokat.</p><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Tovább a foglaláshoz</Button><Link to="/arlista">Szolgáltatások és mintaárak</Link></aside>
    </section>
    <section className="clinic-contact-location"><div className="clinic-contact-location-heading"><div><span className="clinic-section-label">HOL TALÁL MEG MINKET?</span><h2>Budapest, Liget tér.</h2></div><span><LocationOnOutlinedIcon /> 1111 Budapest, Liget tér 4.</span></div><ContactMapIllustration /></section>
    <aside className="clinic-contact-note"><strong>Sürgős esetben</strong><span>Ez a projektbemutató oldal nem nyújt sürgősségi szolgáltatást, és a fenti fiktív elérhetőségek nem hívhatók. Éles használat előtt a rendelő valós elérhetőségeit és sürgősségi tájékoztatását kell feltüntetni.</span></aside>
    <footer className="clinic-footer"><Link to="/" className="clinic-brand"><span className="clinic-brand-icon">V</span><span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span></Link><span>Átlátható gondoskodás minden kis páciensnek.</span><Link to="/rendelonk">Rendelőnk</Link></footer>
  </main>;
}

function PetsMark() {
  return <PetsRoundedIcon />;
}
