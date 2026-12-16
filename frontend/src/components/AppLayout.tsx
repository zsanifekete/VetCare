import { useState } from 'react';
import {
  Avatar,
  Box,
  Button,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Menu,
  MenuItem,
} from '@mui/material';
import DashboardRoundedIcon from '@mui/icons-material/DashboardRounded';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import GroupsRoundedIcon from '@mui/icons-material/GroupsRounded';
import BadgeRoundedIcon from '@mui/icons-material/BadgeRounded';
import BuildRoundedIcon from '@mui/icons-material/BuildRounded';
import CategoryRoundedIcon from '@mui/icons-material/CategoryRounded';
import SettingsRoundedIcon from '@mui/icons-material/SettingsRounded';
import HistoryRoundedIcon from '@mui/icons-material/HistoryRounded';
import AssessmentRoundedIcon from '@mui/icons-material/AssessmentRounded';
import EventAvailableRoundedIcon from '@mui/icons-material/EventAvailableRounded';
import MedicalServicesRoundedIcon from '@mui/icons-material/MedicalServicesRounded';
import VaccinesRoundedIcon from '@mui/icons-material/VaccinesRounded';
import PersonRoundedIcon from '@mui/icons-material/PersonRounded';
import MenuRoundedIcon from '@mui/icons-material/MenuRounded';
import LogoutRoundedIcon from '@mui/icons-material/LogoutRounded';
import KeyboardArrowDownRoundedIcon from '@mui/icons-material/KeyboardArrowDownRounded';
import { NavLink, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth';
import './AppTheme.css';

const nav = [
  { label: 'Áttekintés', to: '/dashboard', icon: <DashboardRoundedIcon />, roles: ['Admin', 'Assistant', 'Veterinarian', 'PetOwner'] },
  { label: 'Kisállatok', to: '/kisallatok', icon: <PetsRoundedIcon />, roles: ['Admin', 'Assistant', 'Veterinarian', 'PetOwner'] },
  { label: 'Gazdik', to: '/gazdik', icon: <GroupsRoundedIcon />, roles: ['Admin', 'Assistant'] },
  { label: 'Munkatársak', to: '/csapat', icon: <BadgeRoundedIcon />, roles: ['Admin'] },
  { label: 'Szolgáltatások', to: '/admin/szolgaltatasok', icon: <BuildRoundedIcon />, roles: ['Admin'] },
  { label: 'Fajok és fajták', to: '/admin/torzsadatok', icon: <CategoryRoundedIcon />, roles: ['Admin'] },
  { label: 'Rendelőbeállítások', to: '/admin/beallitasok', icon: <SettingsRoundedIcon />, roles: ['Admin'] },
  { label: 'Auditnapló', to: '/admin/audit', icon: <HistoryRoundedIcon />, roles: ['Admin'] },
  { label: 'Riportok', to: '/admin/riportok', icon: <AssessmentRoundedIcon />, roles: ['Admin'] },
  { label: 'Időpontok', to: '/idopontok', icon: <EventAvailableRoundedIcon />, roles: ['Admin', 'Assistant', 'Veterinarian', 'PetOwner'] },
  { label: 'Vizsgálatok', to: '/vizsgalatok', icon: <MedicalServicesRoundedIcon />, roles: ['Assistant', 'Veterinarian', 'PetOwner'] },
  { label: 'Oltások', to: '/oltasok', icon: <VaccinesRoundedIcon />, roles: ['Assistant', 'Veterinarian', 'PetOwner'] },
  { label: 'Saját profil', to: '/profil', icon: <PersonRoundedIcon />, roles: ['Admin', 'Assistant', 'Veterinarian', 'PetOwner'] },
];

const titles: Record<string, string> = {
  '/dashboard': 'Áttekintés',
  '/csapat': 'Munkatársak',
  '/admin/szolgaltatasok': 'Szolgáltatások',
  '/admin/torzsadatok': 'Fajok és fajták',
  '/admin/beallitasok': 'Rendelőbeállítások',
  '/admin/audit': 'Auditnapló',
  '/admin/riportok': 'Riportok',
  '/kisallatok': 'Kisállatok',
  '/gazdik': 'Gazdik',
  '/idopontok': 'Időpontok',
  '/vizsgalatok': 'Vizsgálatok',
  '/oltasok': 'Oltások',
  '/profil': 'Saját profil',
};

export function AppLayout({ children }: { children: React.ReactNode }) {
  const { user, logout } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const [mobileOpen, setMobileOpen] = useState(false);
  const [anchor, setAnchor] = useState<HTMLElement | null>(null);
  const links = nav.filter(item =>
    !(user?.roles.includes('Admin') && !item.roles.includes('Admin')) &&
    user?.roles.some(role => item.roles.includes(role)),
  );
  const fullName = `${user?.firstName ?? ''} ${user?.lastName ?? ''}`.trim();
  const initials = (user?.firstName?.[0] ?? 'V') + (user?.lastName?.[0] ?? '');
  const roleLabel = ({
    Admin: 'Adminisztrátor',
    Assistant: 'Asszisztens',
    Veterinarian: 'Állatorvos',
    PetOwner: 'Kisállat-tulajdonos',
  } as Record<string, string>)[
    user?.roles.includes('Admin') ? 'Admin' : user?.roles[0] ?? ''
  ] ?? 'Felhasználó';

  const sidebar = <div className="sidebar-inner">
    <NavLink to="/dashboard" className="brand">
      <div className="brand-icon"><PetsRoundedIcon /></div>
      <div><strong>VetCare</strong><small>RENDELŐI RENDSZER</small></div>
    </NavLink>
    <div className="nav-caption">MENÜ</div>
    <List className="nav-list">
      {links.map(item => <ListItemButton
        component={NavLink}
        to={item.to}
        key={item.to}
        end={item.to === '/dashboard'}
        className={location.pathname === item.to || (item.to !== '/' && location.pathname.startsWith(`${item.to}/`)) ? 'nav-item active' : 'nav-item'}
        onClick={() => setMobileOpen(false)}
      >
        <ListItemIcon>{item.icon}</ListItemIcon>
        <ListItemText primary={item.label} />
      </ListItemButton>)}
    </List>
    <div className="sidebar-bottom">
      <div className="help-card">
        <div className="help-paw">✿</div>
        <strong>Mindig mellettük</strong>
        <span>Gondoskodás, amitől<br />jobban érzik magukat.</span>
      </div>
      <div className="sidebar-foot">VetCare <span>•</span> v1.0</div>
    </div>
  </div>;

  return <div className="app-shell">
    <Drawer variant="permanent" className="desktop-drawer" PaperProps={{ className: 'sidebar-paper' }}>{sidebar}</Drawer>
    <Drawer variant="temporary" open={mobileOpen} onClose={() => setMobileOpen(false)} className="mobile-drawer" PaperProps={{ className: 'sidebar-paper' }}>{sidebar}</Drawer>
    <main className="main-shell">
      <header className="topbar">
        <div className="topbar-left">
          <IconButton className="mobile-menu" onClick={() => setMobileOpen(true)}><MenuRoundedIcon /></IconButton>
          <div><div className="breadcrumb">VetCare <span>/</span> <b>{titles[location.pathname] ?? (location.pathname.startsWith('/kisallatok/') ? 'Kisállat adatlap' : 'Áttekintés')}</b></div></div>
        </div>
        <div className="topbar-actions">
          <div className="today-pill"><span className="online-dot" /> Rendelői rendszer</div>
          <Button className="profile-menu" onClick={event => setAnchor(event.currentTarget)}>
            <Avatar className="user-avatar">{initials.toUpperCase()}</Avatar>
            <Box className="profile-name"><strong>{fullName || 'Felhasználó'}</strong><span>{roleLabel}</span></Box>
            <KeyboardArrowDownRoundedIcon fontSize="small" />
          </Button>
          <Menu anchorEl={anchor} open={Boolean(anchor)} onClose={() => setAnchor(null)}>
            <MenuItem onClick={() => { setAnchor(null); navigate('/profil'); }}><PersonRoundedIcon fontSize="small" sx={{ mr: 1 }} />Saját profil</MenuItem>
            <MenuItem onClick={() => { setAnchor(null); logout(); }}><LogoutRoundedIcon fontSize="small" sx={{ mr: 1 }} />Kijelentkezés</MenuItem>
          </Menu>
        </div>
      </header>
      <div className="page-content">{children}</div>
    </main>
  </div>;
}
