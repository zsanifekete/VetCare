import { useEffect, useRef, useState } from 'react';
import ArrowBackIosNewRoundedIcon from '@mui/icons-material/ArrowBackIosNewRounded';
import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import ArrowForwardIosRoundedIcon from '@mui/icons-material/ArrowForwardIosRounded';
import FavoriteBorderRoundedIcon from '@mui/icons-material/FavoriteBorderRounded';
import VaccinesOutlinedIcon from '@mui/icons-material/VaccinesOutlined';
import MedicalServicesOutlinedIcon from '@mui/icons-material/MedicalServicesOutlined';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import LocationOnOutlinedIcon from '@mui/icons-material/LocationOnOutlined';
import AccessTimeRoundedIcon from '@mui/icons-material/AccessTimeRounded';
import MailOutlineRoundedIcon from '@mui/icons-material/MailOutlineRounded';
import CalendarMonthOutlinedIcon from '@mui/icons-material/CalendarMonthOutlined';
import { Button, IconButton } from '@mui/material';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';
import { PublicHeader } from '../components/PublicHeader';
import './LandingPage.css';
import './ServicesPages.css';

const services = [
  { icon: <VaccinesOutlinedIcon />, title: 'Megelőzés és oltások', text: 'Oltási terv és megelőző tanácsadás', to: '/szolgaltatasok#megelozes' },
  { icon: <MedicalServicesOutlinedIcon />, title: 'Vizsgálat és belgyógyászat', text: 'Állapotfelmérés és kontroll', to: '/szolgaltatasok#vizsgalat' },
  { icon: <SearchRoundedIcon />, title: 'Diagnosztika', text: 'Labor- és képalkotó vizsgálatok', to: '/szolgaltatasok#diagnosztika' },
  { icon: <FavoriteBorderRoundedIcon />, title: 'Fogászat', text: 'Szájüregi állapotfelmérés', to: '/szolgaltatasok#fogaszat' },
];

export function LandingPage() {
  const { user } = useAuth();
  const bookingPath = user ? '/idopontok' : '/regisztracio';
  const serviceGridRef = useRef<HTMLDivElement>(null);
  const [canScrollServicesBack, setCanScrollServicesBack] = useState(false);
  const [canScrollServicesForward, setCanScrollServicesForward] = useState(false);

  useEffect(() => {
    const grid = serviceGridRef.current;
    if (!grid) return;

    const updateScrollButtons = () => {
      const maxScroll = grid.scrollWidth - grid.clientWidth;
      setCanScrollServicesBack(grid.scrollLeft > 4);
      setCanScrollServicesForward(maxScroll > 4 && grid.scrollLeft < maxScroll - 4);
    };

    updateScrollButtons();
    grid.addEventListener('scroll', updateScrollButtons, { passive: true });
    window.addEventListener('resize', updateScrollButtons);

    return () => {
      grid.removeEventListener('scroll', updateScrollButtons);
      window.removeEventListener('resize', updateScrollButtons);
    };
  }, []);

  const scrollServices = (direction: -1 | 1) => {
    const grid = serviceGridRef.current;
    if (!grid) return;

    const behavior = window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth';
    grid.scrollBy({ left: direction * grid.clientWidth, behavior });
  };

  return <main className="clinic-home" id="kezdolap">
    <PublicHeader />

    <section className="clinic-hero" aria-labelledby="clinic-title">
      <div className="clinic-hero-copy">
        <span className="clinic-eyebrow"><i /> GONDOSKODÁS KEDVENCÉRŐL</span>
        <h1 id="clinic-title">Egészség és<br />bizalom,<br /><em>minden nap.</em></h1>
        <p>Figyelmes állatorvosi ellátás, átláthatóan.<br />Kisállata egészségügyi adatai egy helyen.</p>
        <div className="clinic-hero-actions">
          <Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontot foglalok</Button>
          {user
            ? <Link to="/idopontok" className="clinic-secondary-link">Megnézem az időpontjaimat</Link>
            : <Link to="/bejelentkezes" className="clinic-secondary-link">Már van fiókom? Belépés</Link>}
        </div>
      </div>
      <div className="clinic-hero-photo">
        <img src="/images/vetcare-pets-hero.png" alt="Staffordshire terrier, cirmos macska, yorkshire terrier és kék hullámos papagáj" />
        <Button component={Link} to={bookingPath} className="clinic-hero-booking-card" aria-label="Időpontfoglalás a VetCare rendelőbe">
          <span className="clinic-hero-booking-copy" aria-hidden="true"><small>VETCARE ONLINE</small><strong>Foglaljon időpontot</strong><em>Kényelmesen, pár kattintással</em></span>
          <span className="clinic-hero-booking-icon" aria-hidden="true"><CalendarMonthOutlinedIcon /></span>
        </Button>
      </div>
    </section>

    <section className="clinic-services" id="szolgaltatasok" aria-labelledby="services-title">
      <div className="clinic-services-heading"><div><h2 id="services-title" className="clinic-section-label">SZOLGÁLTATÁSAINK</h2><p>Figyelmes ellátás kisállata minden életszakaszában.</p></div><Link to="/szolgaltatasok" className="clinic-all-services">Összes szolgáltatás <ArrowForwardRoundedIcon /></Link></div>
      <div className="clinic-service-carousel">
        <IconButton className="clinic-service-carousel-arrow" aria-label="Előző szolgáltatások" onClick={() => scrollServices(-1)} disabled={!canScrollServicesBack}>
          <ArrowBackIosNewRoundedIcon />
        </IconButton>
        <div className="clinic-service-grid" ref={serviceGridRef} role="region" aria-label="Szolgáltatások">
          {services.map((service, index) => <Link className="clinic-service-card clinic-service-link" to={service.to} key={service.title}>
            <span className={`clinic-service-icon clinic-service-icon-${index}`}>{service.icon}</span>
            <div><h3>{service.title}</h3><p>{service.text}</p><small>Részletek →</small></div>
          </Link>)}
        </div>
        <IconButton className="clinic-service-carousel-arrow" aria-label="További szolgáltatások" onClick={() => scrollServices(1)} disabled={!canScrollServicesForward}>
          <ArrowForwardIosRoundedIcon />
        </IconButton>
      </div>
      <div className="clinic-home-prices"><span><b>Árak előre, átláthatóan.</b> A bemutató árlista fiktív mintaösszegeket tartalmaz.</span><Button component={Link} to="/arlista" variant="outlined" disableElevation>Árlista megtekintése</Button></div>
    </section>

    <section className="clinic-about" id="rendelorol">
      <div><span className="clinic-section-label">VETCARE ÁLLATORVOSI RENDELŐ</span><h2>Gondos ellátás,<br />átláthatóan.</h2></div>
      <p>A gazdik saját fiókjukban követhetik a kisállataik időpontjait és egészségügyi előzményeit. A rendelő csapata biztonságos rendszerben kezeli a vizsgálatokat és dokumentációt.</p>
      <div className="clinic-about-action"><Link to="/rendelonk" className="clinic-about-more">Ismerje meg a rendelőt <ArrowForwardRoundedIcon /></Link><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontfoglalás</Button></div>
    </section>

    <section className="clinic-home-contact-preview" aria-label="Rendelőnk és kapcsolat">
      <div className="clinic-home-contact-heading"><span className="clinic-section-label">VÁRJUK ÖNT ÉS KEDVENCÉT</span><h2>Rendelőnk és elérhetőségeink</h2><p>A VetCare egy rendelőre tervezett, fiktív bemutatóprojekt.</p></div>
      <div className="clinic-home-contact-grid">
        <article><span className="clinic-home-contact-icon"><LocationOnOutlinedIcon /></span><div><h3>Hol talál minket?</h3><p>1111 Budapest, Liget tér 4. <small>Fiktív cím</small></p><Link to="/rendelonk">A rendelő bemutatása →</Link></div></article>
        <article><span className="clinic-home-contact-icon clinic-home-contact-icon-peach"><AccessTimeRoundedIcon /></span><div><h3>Nyitvatartás</h3><p>H–P: 8:00–18:00 · Szo: 9:00–13:00 <small>Mintanyitvatartás</small></p><Link to="/kapcsolat">Kapcsolati adatok →</Link></div></article>
        <article><span className="clinic-home-contact-icon clinic-home-contact-icon-blue"><MailOutlineRoundedIcon /></span><div><h3>Kapcsolat</h3><p>Telefon és e-mail a kapcsolat oldalon.</p><Link to="/kapcsolat">Kapcsolatfelvétel →</Link></div></article>
      </div>
    </section>

    <footer className="clinic-footer" id="kapcsolat">
      <Link to="/" className="clinic-brand"><span className="clinic-brand-icon"><PetsRoundedIcon /></span><span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span></Link>
      <span>Átlátható gondoskodás minden kis páciensnek.</span>
      <Link to="/kapcsolat">Kapcsolat</Link>
    </footer>
  </main>;
}
