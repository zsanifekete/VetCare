import { useMemo, useState } from 'react';
import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import { Button, Chip } from '@mui/material';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';
import { PublicHeader } from '../components/PublicHeader';
import './LandingPage.css';
import './ServicesPages.css';

const prices = [
  { category: 'vizsgalat', group: 'Vizsgálatok', service: 'Általános állatorvosi vizsgálat', note: 'Alapvizsgálat', price: '14 500 Ft' },
  { category: 'vizsgalat', group: 'Vizsgálatok', service: 'Kontrollvizsgálat', note: 'Korábbi vizsgálat után', price: '8 500 Ft' },
  { category: 'megelozes', group: 'Megelőzés és oltások', service: 'Veszettség elleni oltás', note: 'Oltóanyaggal', price: '11 500 Ft' },
  { category: 'megelozes', group: 'Megelőzés és oltások', service: 'Mikrochip beültetés és regisztráció', note: 'Mintaár', price: '9 900 Ft' },
  { category: 'diagnosztika', group: 'Diagnosztika', service: 'Laboratóriumi vérkép', note: 'Alap vérkép', price: '18 900 Ft' },
  { category: 'diagnosztika', group: 'Diagnosztika', service: 'Hasi ultrahang', note: 'Állatorvosi javaslat alapján', price: '24 500 Ft' },
  { category: 'fogaszat', group: 'Fogászat', service: 'Fogkő eltávolítás', note: 'Előzetes vizsgálat után', price: '39 000 Ft-tól' },
  { category: 'sebeszet', group: 'Ivartalanítás és sebészet', service: 'Ivartalanítás', note: 'A díj állat és beavatkozás szerint változhat', price: '42 000 Ft-tól' },
];
const categories = ['Minden tétel', 'Vizsgálatok', 'Megelőzés és oltások', 'Diagnosztika', 'Fogászat', 'Ivartalanítás és sebészet'];

export function PricingPage() {
  const { user } = useAuth();
  const bookingPath = user ? '/idopontok' : '/regisztracio';
  const [active, setActive] = useState('Minden tétel');
  const visible = useMemo(() => active === 'Minden tétel' ? prices : prices.filter(item => item.group === active), [active]);
  return <main className="clinic-home clinic-public-subpage">
    <PublicHeader />
    <section className="clinic-price-hero"><div><span className="clinic-eyebrow"><i /> ÁTLÁTHATÓ TÁJÉKOZTATÁS</span><h1>Árlista és<br /><em>szolgáltatási díjak.</em></h1><p>Tájékoztató jellegű, fiktív mintaárak a VetCare bemutató felületéhez.</p></div><div className="clinic-price-hero-card"><span>VETCARE · MINTAÁRLISTA</span><strong>Előre tervezhető<br />gondoskodás.</strong><small>A pontos díjról és a szükséges vizsgálatokról minden esetben a rendelő tájékoztat.</small></div></section>
    <section className="clinic-price-section">
      <div className="clinic-price-heading"><div><span className="clinic-section-label">MINTAÁRAK</span><h2>Szolgáltatások díjai</h2></div><Chip label="Minden összeg fiktív" className="clinic-demo-chip" /></div>
      <div className="clinic-price-filters" aria-label="Árkategória szűrése">{categories.map(category => <button type="button" className={active === category ? 'active' : ''} onClick={() => setActive(category)} key={category}>{category}</button>)}</div>
      <div className="clinic-price-card-list">{visible.map(item => <article className="clinic-price-card" key={item.service}><div><span>{item.group}</span><h3>{item.service}</h3><small>{item.note}</small></div><strong>{item.price}</strong></article>)}</div>
      <div className="clinic-price-table-wrap"><table className="clinic-price-table"><thead><tr><th>Szolgáltatás</th><th>Kategória / megjegyzés</th><th>Mintaár</th></tr></thead><tbody>{visible.map(item => <tr id={item.category} key={item.service}><td><strong>{item.service}</strong></td><td><span>{item.group}</span><small>{item.note}</small></td><td className="clinic-price-value">{item.price}</td></tr>)}</tbody></table></div>
      <aside className="clinic-demo-note"><b>Fontos:</b> ezek kizárólag fiktív, fejlesztési célú mintaösszegek, nem a VetCare tényleges árai és nem minősülnek ajánlatnak. A végleges díj az állat állapotától, testsúlyától, a szükséges vizsgálatoktól, gyógyszerektől és az ellátás menetétől függhet. Kiegészítő költségek felmerülhetnek.</aside>
      <div className="clinic-price-actions"><Link to="/szolgaltatasok">Vissza a szolgáltatásokhoz</Link><Button component={Link} to={bookingPath} variant="contained" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Időpontot foglalok</Button></div>
    </section>
    <footer className="clinic-footer"><Link to="/" className="clinic-brand"><span className="clinic-brand-icon">V</span><span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span></Link><span>Átlátható gondoskodás minden kis páciensnek.</span><Link to="/kapcsolat">Kapcsolat</Link></footer>
  </main>;
}
