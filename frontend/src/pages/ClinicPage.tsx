import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import AccessTimeRoundedIcon from '@mui/icons-material/AccessTimeRounded';
import LocationOnOutlinedIcon from '@mui/icons-material/LocationOnOutlined';
import FavoriteBorderRoundedIcon from '@mui/icons-material/FavoriteBorderRounded';
import MedicalServicesOutlinedIcon from '@mui/icons-material/MedicalServicesOutlined';
import { Button, Chip } from '@mui/material';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';
import { PublicHeader } from '../components/PublicHeader';
import './LandingPage.css';
import './ServicesPages.css';

const team = [
  { initials: 'EV', name: 'Dr. Eszter Varga', role: 'állatorvos', focus: 'A megelőző ellátás és a belgyógyászati vizsgálatok híve. Minden vizitnél fontosnak tartja, hogy a gazdik is értsék a következő lépéseket.', color: 'sage' },
  { initials: 'BM', name: 'Dr. Bálint Molnár', role: 'állatorvos', focus: 'A diagnosztikai kivizsgálások és a nyugodt, türelmes betegellátás áll közel hozzá. Külön figyel a félősebb páciensekre.', color: 'peach' },
  { initials: 'KN', name: 'Kovács Nóra', role: 'állatorvosi asszisztens', focus: 'Segít a vizsgálatok előkészítésében, a gazdik tájékoztatásában és abban, hogy a rendelői látogatás minél gördülékenyebb legyen.', color: 'blue' },
  { initials: 'TA', name: 'Tóth Anna', role: 'állatorvosi asszisztens', focus: 'A mindennapi betegellátásban és az időpontok szervezésében támogatja a csapatot, kedvesen fogadva minden gazdit és kis pácienst.', color: 'sand' },
];

function ClinicIllustration() {
  return <div className="clinic-building-art" role="img" aria-label="A fiktív VetCare rendelő barátságos, zöld homlokzatú épületének illusztrációja">
    <span className="clinic-art-sun" /><span className="clinic-art-cloud clinic-art-cloud-one" /><span className="clinic-art-cloud clinic-art-cloud-two" />
    <svg viewBox="0 0 720 430" aria-hidden="true" focusable="false">
      <path d="M0 350h720v80H0z" fill="#d9e5d7"/><path d="M63 350c17-44 37-57 60-57 24 0 42 21 51 57m-94 0c8-28 18-38 34-38 16 0 26 12 33 38" fill="#8dab8e"/><path d="M577 350c12-55 38-79 67-79s53 31 64 79" fill="#91ad91"/><path d="M601 350c13-34 25-48 43-48 15 0 28 16 37 48" fill="#76977b"/>
      <path d="M151 186 360 74l209 112v164H151z" fill="#f7f4e9"/><path d="m132 190 228-130 228 130-16 25-212-119-212 119z" fill="#477d67"/><path d="M183 207h354v143H183z" fill="#e9eee2"/>
      <path d="M206 226h94v124h-94z" fill="#afc9c4"/><path d="M214 235h78v107h-78z" fill="#d9e8e4"/><path d="M256 235v107m-42-55h78" stroke="#fff" strokeWidth="6"/>
      <path d="M324 225h74v125h-74z" fill="#356b57"/><path d="M337 238h48v112h-48z" fill="#8eb3a4"/><circle cx="376" cy="291" r="3" fill="#f7f0d7"/>
      <path d="M422 226h94v124h-94z" fill="#afc9c4"/><path d="M430 235h78v107h-78z" fill="#d9e8e4"/><path d="M469 235v107m-39-55h78" stroke="#fff" strokeWidth="6"/>
      <path d="M250 183h220v33H250z" rx="8" fill="#fff"/><text x="360" y="205" textAnchor="middle" fill="#356b57" fontSize="15" fontFamily="Arial" fontWeight="700" letterSpacing="2">VETCARE</text>
      <path d="M105 350h510" stroke="#fff" strokeWidth="7" strokeLinecap="round" opacity=".8"/>
      <path d="M162 349v-24m0 9-11-9m11 15 11-11m410 20v-30m0 14-13-12m13 19 14-15" stroke="#5d8165" strokeWidth="5" strokeLinecap="round"/>
    </svg>
    <span className="clinic-art-caption">A VetCare fiktív rendelőjének illusztrációja</span>
  </div>;
}

export function ClinicPage() {
  const { user } = useAuth();
  const bookingPath = user ? '/idopontok' : '/regisztracio';
  return <main className="clinic-home clinic-public-subpage clinic-about-page">
    <PublicHeader />
    <section className="clinic-about-hero">
      <div className="clinic-about-hero-copy"><span className="clinic-eyebrow"><i /> ISMERJE MEG A VETCARE-T</span><h1>Gondoskodás,<br /><em>közös bizalommal.</em></h1><p>A VetCare egy fiktív, egy rendelőre tervezett állatorvosi rendelő. Azért hozzuk létre, hogy a kisállatok ellátása és egészségügyi előzményei átláthatóan, egy helyen legyenek követhetők.</p><div className="clinic-subpage-actions"><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontot foglalok</Button><Link to="/szolgaltatasok" className="clinic-secondary-link">Szolgáltatásaink</Link></div></div>
      <ClinicIllustration />
    </section>
    <div className="clinic-fiction-banner"><Chip label="FIKTÍV BEMUTATÓTARTALOM" /><span>A rendelő, a munkatársak, a cím és az elérhetőségek a projekt bemutatásához kitalált adatok.</span></div>
    <section className="clinic-approach-section"><div className="clinic-about-section-heading"><span className="clinic-section-label">AHOGYAN DOLGOZUNK</span><h2>Figyelem a kis részletekre is.</h2><p>Az állatorvosi ellátás akkor működik igazán jól, ha a kis páciens és a gazdi is biztonságban érzi magát.</p></div><div className="clinic-approach-grid"><article><span><FavoriteBorderRoundedIcon /></span><h3>Türelmes gondoskodás</h3><p>Minden állat más. Igyekszünk az életkorához, állapotához és temperamentumához igazítani a vizsgálatot.</p></article><article><span><MedicalServicesOutlinedIcon /></span><h3>Érthető tájékoztatás</h3><p>Megbeszéljük a vizsgálat menetét és az eredményeket, hogy a gazdi magabiztosan dönthessen a továbbiakról.</p></article><article><span><AccessTimeRoundedIcon /></span><h3>Követhető előzmények</h3><p>A gazdi fiókjában az időpontok és az egészségügyi dokumentáció egy helyen érhetők el.</p></article></div></section>
    <section className="clinic-team-section"><div className="clinic-about-section-heading"><span className="clinic-section-label">A VETCARE CSAPATA</span><h2>Ismerje meg munkatársainkat.</h2><p>A következő csapat kizárólag a bemutató kedvéért kitalált személyekből áll.</p></div><div className="clinic-team-grid">{team.map((member) => <article className="clinic-team-card" key={member.name}><div className={`clinic-team-avatar clinic-team-avatar-${member.color}`}>{member.initials}</div><div className="clinic-team-card-copy"><span>{member.role}</span><h3>{member.name}</h3></div><p>{member.focus}</p></article>)}</div></section>
    <section className="clinic-visit-section"><div><span className="clinic-section-label">LÁTOGASSON EL HOZZÁNK</span><h2>Barátságos tér,<br />nyugodt találkozások.</h2><p>A fiktív rendelőt úgy képzeltük el, mint egy világos, könnyen megközelíthető helyet, ahol a gazdik és kedvenceik is kényelmesen várakozhatnak.</p><div className="clinic-visit-meta"><span><LocationOnOutlinedIcon /> 1111 Budapest, Liget tér 4. <small>Fiktív cím</small></span><span><AccessTimeRoundedIcon /> H–P: 8:00–18:00 · Szo: 9:00–13:00 <small>Mintanyitvatartás</small></span></div></div><div className="clinic-visit-card"><div className="clinic-visit-icon"><LocationOnOutlinedIcon /></div><span>VETCARE ÁLLATORVOSI RENDELŐ</span><strong>Találkozunk<br />a rendelőben?</strong><small>Időpontfoglalás előtt válassza ki az állatát és a megfelelő időpontot a fiókjában.</small><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontfoglalás</Button></div></section>
    <footer className="clinic-footer"><Link to="/" className="clinic-brand"><span className="clinic-brand-icon">V</span><span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span></Link><span>Átlátható gondoskodás minden kis páciensnek.</span><Link to="/kapcsolat">Kapcsolat</Link></footer>
  </main>;
}
