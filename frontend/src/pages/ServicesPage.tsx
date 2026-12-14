import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import FavoriteBorderRoundedIcon from '@mui/icons-material/FavoriteBorderRounded';
import MedicalServicesOutlinedIcon from '@mui/icons-material/MedicalServicesOutlined';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import VaccinesOutlinedIcon from '@mui/icons-material/VaccinesOutlined';
import BiotechOutlinedIcon from '@mui/icons-material/BiotechOutlined';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import { Button } from '@mui/material';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';
import { PublicHeader } from '../components/PublicHeader';
import './LandingPage.css';
import './ServicesPages.css';

const services = [
  { id: 'megelozes', icon: <VaccinesOutlinedIcon />, title: 'Megelőzés és oltások', description: 'Oltási terv, mikrochip és parazitaellenes védelem a mindennapi egészségért.', details: ['Általános állapotfelmérés', 'Oltási terv egyeztetése', 'Mikrochip beültetése és regisztráció'], example: 'Veszettség elleni oltás · mintaár: 11 500 Ft' },
  { id: 'vizsgalat', icon: <MedicalServicesOutlinedIcon />, title: 'Vizsgálat és belgyógyászat', description: 'Általános vizsgálat, panaszok kivizsgálása és szükség esetén kontroll.', details: ['Fizikális vizsgálat', 'Általános belgyógyászati konzultáció', 'Kontrollvizsgálat'], example: 'Általános vizsgálat · mintaár: 14 500 Ft' },
  { id: 'diagnosztika', icon: <SearchRoundedIcon />, title: 'Diagnosztika', description: 'Az állatorvos javaslata alapján labor- és képalkotó vizsgálatok segíthetik a kivizsgálást.', details: ['Laboratóriumi vérvizsgálat', 'Hasi ultrahang', 'Röntgenvizsgálat előzetes egyeztetéssel'], example: 'Laboratóriumi vérkép · mintaár: 18 900 Ft' },
  { id: 'fogaszat', icon: <FavoriteBorderRoundedIcon />, title: 'Fogászat és szájhigiénia', description: 'Szájüregi állapotfelmérés és a szükséges további ellátás megbeszélése.', details: ['Fogak és íny állapotfelmérése', 'Fogkő eltávolítás előzetes vizsgálat után', 'Otthoni szájápolási tanácsadás'], example: 'Fogkő eltávolítás · mintaár: 39 000 Ft-tól' },
  { id: 'sebeszet', icon: <BiotechOutlinedIcon />, title: 'Ivartalanítás és sebészet', description: 'Tervezett beavatkozásokat minden esetben állatorvosi vizsgálat és előzetes egyeztetés előz meg.', details: ['Ivartalanítási konzultáció', 'Tervezett lágyrész-beavatkozások', 'Műtét utáni kontroll'], example: 'Ivartalanítás · mintaár: 42 000 Ft-tól' },
];

export function ServicesPage() {
  const { user } = useAuth();
  const bookingPath = user ? '/idopontok' : '/regisztracio';
  return <main className="clinic-home clinic-public-subpage">
    <PublicHeader />
    <section className="clinic-subpage-hero">
      <div><span className="clinic-eyebrow"><i /> FIGYELMES GONDOZÁS</span><h1>Szolgáltatások<br /><em>kisállatoknak.</em></h1><p>A megelőzéstől a kivizsgálásig — segítünk áttekinteni, milyen ellátások jöhetnek szóba kedvence számára.</p><div className="clinic-subpage-actions"><Button component={Link} to="/arlista" variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Árlista megtekintése</Button><Link to={bookingPath} className="clinic-secondary-link">Időpontot foglalok</Link></div></div>
      <div className="clinic-service-hero-note"><span>VETCARE</span><strong>Átlátható ellátás,<br />személyes figyelem.</strong><small>Az ellátás menetét és szükséges vizsgálatait az állatorvos egyezteti a gazdival.</small></div>
    </section>
    <div className="clinic-subpage-heading"><div><span className="clinic-section-label">ELLÁTÁSI TERÜLETEK</span><h2>Válasszon témát</h2></div><Link to="/arlista">Minden szolgáltatás és ár →</Link></div>
    <section className="clinic-service-detail-grid">
      {services.map((service, index) => <article className="clinic-service-detail" id={service.id} key={service.id}>
        <div className="clinic-service-detail-title"><span className={`clinic-service-icon clinic-service-icon-${index}`}>{service.icon}</span><div><span className="clinic-service-number">0{index + 1}</span><h3>{service.title}</h3></div></div>
        <p>{service.description}</p>
        <ul>{service.details.map(detail => <li key={detail}>{detail}</li>)}</ul>
        <div className="clinic-example-price">{service.example}<small> Fiktív mintaár</small></div>
        <Link to={`/arlista#${service.id}`} className="clinic-service-more">Tételek és árak <ArrowForwardRoundedIcon /></Link>
      </article>)}
    </section>
    <aside className="clinic-demo-note"><b>Fontos a bemutatóhoz:</b> a szolgáltatások és összegek fiktív mintaadatok. Egyes vizsgálatok, gyógyszerek, altatás és kiegészítő ellátások külön díjat jelenthetnek.</aside>
    <section className="clinic-services-cta"><div><span className="clinic-section-label">KÖVETKEZŐ LÉPÉS</span><h2>Nem biztos benne, mire van szüksége kedvencének?</h2><p>Foglaljon időpontot, és egyeztessen a rendelő csapatával.</p></div><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontot foglalok</Button></section>
    <footer className="clinic-footer"><Link to="/" className="clinic-brand"><span className="clinic-brand-icon"><PetsRoundedIcon /></span><span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span></Link><span>Átlátható gondoskodás minden kis páciensnek.</span><Link to="/kapcsolat">Kapcsolat</Link></footer>
  </main>;
}
