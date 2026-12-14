import { useState } from 'react';
import ArrowDropDownRoundedIcon from '@mui/icons-material/ArrowDropDownRounded';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import CloseRoundedIcon from '@mui/icons-material/CloseRounded';
import MenuRoundedIcon from '@mui/icons-material/MenuRounded';
import { Button, Drawer, IconButton, Menu, MenuItem } from '@mui/material';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';

const serviceLinks = [
  { label: 'Megelőzés és oltások', to: '/szolgaltatasok#megelozes' },
  { label: 'Vizsgálat és belgyógyászat', to: '/szolgaltatasok#vizsgalat' },
  { label: 'Diagnosztika', to: '/szolgaltatasok#diagnosztika' },
  { label: 'Fogászat', to: '/szolgaltatasok#fogaszat' },
  { label: 'Ivartalanítás és sebészet', to: '/szolgaltatasok#sebeszet' },
];

export function PublicHeader() {
  const { user } = useAuth();
  const [anchor, setAnchor] = useState<HTMLElement | null>(null);
  const [mobileOpen, setMobileOpen] = useState(false);
  const bookingPath = user ? '/idopontok' : '/regisztracio';
  const openMenu = (event: React.MouseEvent<HTMLElement>) => setAnchor(event.currentTarget);
  const closeMenu = () => setAnchor(null);
  const dropdown = <Menu anchorEl={anchor} open={Boolean(anchor)} onClose={closeMenu} className="clinic-services-menu" MenuListProps={{ 'aria-label': 'Szolgáltatások' }}>
    <MenuItem component={Link} to="/szolgaltatasok" onClick={closeMenu} className="clinic-menu-heading">Minden szolgáltatás</MenuItem>
    {serviceLinks.map((item) => <MenuItem component={Link} to={item.to} key={item.label} onClick={closeMenu}>{item.label}</MenuItem>)}
    <div className="clinic-menu-divider" />
    <MenuItem component={Link} to="/arlista" onClick={closeMenu} className="clinic-menu-price">Árlista és díjak <span>Fiktív mintaárak</span></MenuItem>
  </Menu>;

  return <>
    <header className="clinic-header">
      <Link to="/" className="clinic-brand" aria-label="VetCare kezdőlap">
        <span className="clinic-brand-icon"><PetsRoundedIcon /></span>
        <span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span>
      </Link>
      <nav className="clinic-nav" aria-label="Fő navigáció">
        <Link to="/">Kezdőlap</Link>
        <Button className="clinic-nav-services" onClick={openMenu} aria-haspopup="true" aria-expanded={Boolean(anchor)} endIcon={<ArrowDropDownRoundedIcon />}>Szolgáltatások</Button>
        <Link to="/rendelonk">Rendelőnk</Link>
        <Link to="/kapcsolat">Kapcsolat</Link>
      </nav>
      <Button className="clinic-mobile-menu" onClick={() => setMobileOpen(true)} aria-label="Navigációs menü megnyitása"><MenuRoundedIcon /><span>Menü</span></Button>
      <div className="clinic-header-actions">
        {user
          ? <Button component={Link} to="/dashboard" className="clinic-login">Fiókom</Button>
          : <Button component={Link} to="/bejelentkezes" className="clinic-login">Bejelentkezés</Button>}
        <Button component={Link} to={bookingPath} variant="contained" disableElevation className="clinic-booking">Időpontfoglalás</Button>
      </div>
    </header>
    {dropdown}
    <Drawer anchor="right" open={mobileOpen} onClose={() => setMobileOpen(false)} className="clinic-mobile-drawer" PaperProps={{ className: 'clinic-mobile-drawer-paper' }}>
      <div className="clinic-mobile-drawer-head"><Link to="/" className="clinic-brand" onClick={() => setMobileOpen(false)}><span className="clinic-brand-icon"><PetsRoundedIcon /></span><span className="clinic-brand-name">VetCare<small>ÁLLATORVOSI RENDELŐ</small></span></Link><IconButton onClick={() => setMobileOpen(false)} aria-label="Menü bezárása"><CloseRoundedIcon /></IconButton></div>
      <nav className="clinic-mobile-drawer-nav" aria-label="Mobil navigáció">
        <Link to="/" onClick={() => setMobileOpen(false)}>Kezdőlap</Link>
        <Link to="/szolgaltatasok" onClick={() => setMobileOpen(false)}>Szolgáltatások</Link>
        {serviceLinks.map(item => <Link className="clinic-mobile-subnav" to={item.to} key={item.label} onClick={() => setMobileOpen(false)}>{item.label}</Link>)}
        <Link className="clinic-mobile-subnav clinic-mobile-price-link" to="/arlista" onClick={() => setMobileOpen(false)}>Árlista és díjak</Link>
        <Link to="/rendelonk" onClick={() => setMobileOpen(false)}>Rendelőnk</Link>
        <Link to="/kapcsolat" onClick={() => setMobileOpen(false)}>Kapcsolat</Link>
      </nav>
      <div className="clinic-mobile-drawer-actions">
        {user ? <Button component={Link} to="/dashboard" onClick={() => setMobileOpen(false)} className="clinic-login">Fiókom</Button> : <Button component={Link} to="/bejelentkezes" onClick={() => setMobileOpen(false)} className="clinic-login">Bejelentkezés</Button>}
        <Button component={Link} to={bookingPath} onClick={() => setMobileOpen(false)} variant="contained" disableElevation className="clinic-booking">Időpontfoglalás</Button>
      </div>
    </Drawer>
  </>;
}
