import type { ReactNode } from 'react';
import { Avatar, Button, Card, CardContent, Skeleton } from '@mui/material';
import PetsRoundedIcon from '@mui/icons-material/PetsRounded';
import GroupsRoundedIcon from '@mui/icons-material/GroupsRounded';
import EventAvailableRoundedIcon from '@mui/icons-material/EventAvailableRounded';
import MedicalServicesRoundedIcon from '@mui/icons-material/MedicalServicesRounded';
import BadgeRoundedIcon from '@mui/icons-material/BadgeRounded';
import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import { useQuery } from '@tanstack/react-query';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth';
import { apiService } from '../api';
import { ErrorState, EmptyState } from '../components/Feedback';
import { AppointmentStatusChip } from '../components/StatusChip';
import type { DashboardData } from '../types';

const dateLong = new Intl.DateTimeFormat('hu-HU', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' });
const dateShort = new Intl.DateTimeFormat('hu-HU', { month: 'short', day: 'numeric' });
const time = new Intl.DateTimeFormat('hu-HU', { hour: '2-digit', minute: '2-digit' });

type Stat = { label: string; value: number | undefined; icon: ReactNode; tone: string; note: string };

function Shortcut({ to, children }: { to: string; children: string }) {
  return <Button component={Link} to={to} variant="outlined" endIcon={<ArrowForwardRoundedIcon />}>{children}</Button>;
}

export function DashboardPage() {
  const { user } = useAuth();
  const isAdmin = user?.roles.includes('Admin') ?? false;
  const role = isAdmin ? 'Admin' : user?.roles[0];
  const isOwner = !isAdmin && role === 'PetOwner';
  const isVeterinarian = !isAdmin && role === 'Veterinarian';
  const isAssistant = !isAdmin && role === 'Assistant';
  const query = useQuery({ queryKey: ['dashboard', role], queryFn: isAdmin ? apiService.adminDashboard : apiService.dashboard });
  const staffQuery = useQuery({ queryKey: ['staff'], queryFn: apiService.staff, enabled: isAdmin });
  const data = query.data as DashboardData | undefined;

  const stats: Stat[] = isOwner ? [
    { label: 'Kisállataim', value: data?.activePets, icon: <PetsRoundedIcon />, tone: 'mint', note: 'Saját adatlapok' },
    { label: 'Mai időpontjaim', value: data?.todayAppointments, icon: <EventAvailableRoundedIcon />, tone: 'peach', note: 'A rendelőben' },
    { label: 'Közelgő időpontjaim', value: data?.upcomingAppointments, icon: <MedicalServicesRoundedIcon />, tone: 'blue', note: 'Foglalásaim' },
    { label: 'Vizsgálati előzmények', value: data?.totalExaminations, icon: <MedicalServicesRoundedIcon />, tone: 'lilac', note: 'Kisállataimhoz' },
  ] : isVeterinarian ? [
    { label: 'Mai saját időpontok', value: data?.todayAppointments, icon: <EventAvailableRoundedIcon />, tone: 'peach', note: 'A naptáradban' },
    { label: 'Saját közelgő időpontok', value: data?.upcomingAppointments, icon: <MedicalServicesRoundedIcon />, tone: 'blue', note: 'Hozzád rendelve' },
    { label: 'Saját vizsgálatok', value: data?.totalExaminations, icon: <MedicalServicesRoundedIcon />, tone: 'lilac', note: 'Rögzített előzmények' },
    { label: 'Aktív kisállatok', value: data?.activePets, icon: <PetsRoundedIcon />, tone: 'mint', note: 'A teljes rendelőben' },
  ] : isAssistant ? [
    { label: 'Mai időpontok', value: data?.todayAppointments, icon: <EventAvailableRoundedIcon />, tone: 'peach', note: 'A rendelőben' },
    { label: 'Közelgő időpontok', value: data?.upcomingAppointments, icon: <MedicalServicesRoundedIcon />, tone: 'blue', note: 'A rendelő naptárában' },
    { label: 'Aktív gazdik', value: data?.activeOwners, icon: <GroupsRoundedIcon />, tone: 'lilac', note: 'Ügyfél-nyilvántartás' },
    { label: 'Aktív kisállatok', value: data?.activePets, icon: <PetsRoundedIcon />, tone: 'mint', note: 'Páciens-nyilvántartás' },
  ] : [
    { label: 'Mai időpontok', value: data?.todayAppointments, icon: <EventAvailableRoundedIcon />, tone: 'peach', note: 'A rendelőben' },
    { label: 'Aktív gazdik', value: data?.activeOwners, icon: <GroupsRoundedIcon />, tone: 'lilac', note: 'Ügyfél-nyilvántartás' },
    { label: 'Aktív kisállatok', value: data?.activePets, icon: <PetsRoundedIcon />, tone: 'mint', note: 'Páciens-nyilvántartás' },
    { label: 'Aktív munkatársak', value: staffQuery.data?.filter(item => item.isActive && !item.roles.includes('Admin')).length, icon: <BadgeRoundedIcon />, tone: 'blue', note: 'Asszisztensek és állatorvosok' },
  ];

  const intro = isOwner
    ? 'Kisállataid időpontjai és egészségügyi előzményei egy helyen.'
    : isVeterinarian
      ? 'A saját napi teendőid és vizsgálataid. A rendelő összes kisállat-adatlapját elérheted.'
      : isAssistant
        ? 'A napi időpontok, gazdik és kisállatok ügyintézése.'
        : 'A rendelő működésének és felhasználói hozzáféréseinek áttekintése.';

  if (query.isPending) return <>
    <div className="welcome-row"><div><div className="eyebrow">{dateLong.format(new Date())}</div><h1>Szia, {user?.firstName}!</h1><p>{intro}</p></div></div>
    <div className="stats-grid">{stats.map((_, index) => <Card key={index} className="stat-card"><CardContent><Skeleton width={130} /><Skeleton height={45} width={70} /></CardContent></Card>)}</div>
  </>;
  if (query.isError) return <ErrorState error={query.error} onRetry={() => query.refetch()} />;

  return <>
    <div className="welcome-row">
      <div><div className="eyebrow">{dateLong.format(new Date())}</div><h1>Szia, {user?.firstName}! <span className="wave">✦</span></h1><p>{intro}</p></div>
      <div className="welcome-illustration"><div className="illustration-sun" /><div className="illustration-paw">🐾</div><span>Jó kezekben vannak.</span></div>
    </div>
    <div className="stats-grid">{stats.map(item => <Card className="stat-card" key={item.label}><CardContent><div className="stat-top"><span>{item.label}</span><Avatar className={`stat-icon ${item.tone}`}>{item.icon}</Avatar></div><strong className="stat-value">{item.value ?? 0}</strong><span className="stat-note">{item.note}</span></CardContent></Card>)}</div>

    <div className="dashboard-grid">
      <Card className="panel appointments-panel"><CardContent>
        <div className="panel-heading"><div><span className="eyebrow">{isOwner ? 'SAJÁT NAPTÁR' : isVeterinarian ? 'SAJÁT NAPTÁR' : 'RENDELŐI NAPTÁR'}</span><h2>{isOwner ? 'Közelgő időpontjaim' : isVeterinarian ? 'Saját közelgő időpontok' : 'Mai és közelgő időpontok'}</h2></div><Button component={Link} to="/idopontok" endIcon={<ArrowForwardRoundedIcon />}>Naptár</Button></div>
        {data?.upcomingAppointmentsList?.length ? <div className="appointment-list">{data.upcomingAppointmentsList.slice(0, 5).map((appointment, index) => <div className="appointment-row" key={appointment.id}><div className="appointment-date"><strong>{time.format(new Date(appointment.startAt))}</strong><span>{dateShort.format(new Date(appointment.startAt))}</span></div><Avatar className={`pet-avatar pet-${index % 4}`}>{['🐕', '🐈', '🐇', '🐾'][index % 4]}</Avatar><div className="appointment-info"><strong>{appointment.petName}</strong><span>{isOwner ? appointment.veterinarianName : `${appointment.ownerName} · ${appointment.veterinarianName}`}</span></div><AppointmentStatusChip status={appointment.status} /></div>)}</div> : <EmptyState title="Nincs közelgő időpont" description="Az újonnan foglalt időpontok itt jelennek meg." />}
      </CardContent></Card>

      <Card className="panel activity-panel"><CardContent>
        {isOwner || isVeterinarian ? <>
          <div className="panel-heading"><div><span className="eyebrow">EGÉSZSÉGÜGY</span><h2>{isVeterinarian ? 'Saját vizsgálatok' : 'Legutóbbi vizsgálatok'}</h2></div><Button component={Link} to="/vizsgalatok" endIcon={<ArrowForwardRoundedIcon />}>Összes</Button></div>
          {data?.recentExaminations?.length ? <div className="activity-list">{data.recentExaminations.slice(0, 4).map((exam, index) => <div className="activity-row" key={exam.id}><div className={`activity-dot dot-${index % 3}`} /><div className="activity-info"><strong>{exam.petName}</strong><span>{exam.diagnosis || exam.treatment || 'Vizsgálat rögzítve'} · {exam.veterinarianName}</span></div><time>{dateShort.format(new Date(exam.examinationDate))}</time></div>)}</div> : <EmptyState title="Még nincs vizsgálat" description="A vizsgálati előzmények itt lesznek elérhetők." />}
          <div className="dashboard-cta"><div><strong>{isOwner ? 'Kisállataim adatlapja' : 'Rendelői páciensek'}</strong><span>{isOwner ? 'Saját egészségügyi adatok' : 'Szükség esetén minden adatlap elérhető'}</span></div><Button component={Link} to="/kisallatok" variant="contained" size="small" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Megnyitás</Button></div>
        </> : <>
          <div className="panel-heading"><div><span className="eyebrow">GYORS ELÉRÉS</span><h2>{isAdmin ? 'Rendelő kezelése' : 'Napi ügyintézés'}</h2></div></div>
          <p className="panel-subtitle">{isAdmin ? 'Kezeld a rendelői fiókokat és tekintsd át a nyilvántartást.' : 'Nyisd meg gyorsan a napi beteg- és időpontkezeléshez szükséges nézeteket.'}</p>
          <div className="dashboard-shortcuts"><Shortcut to="/idopontok">Időpontok</Shortcut><Shortcut to="/kisallatok">Kisállatok</Shortcut><Shortcut to="/gazdik">Gazdik</Shortcut>{isAdmin && <Shortcut to="/csapat">Munkatársak</Shortcut>}</div>
          {isAdmin && <div className="dashboard-cta"><div><strong>Felhasználói hozzáférések</strong><span>Meghívás, deaktiválás és törlés kezelése</span></div><Button component={Link} to="/csapat" variant="contained" size="small" disableElevation endIcon={<ArrowForwardRoundedIcon />}>Munkatársak</Button></div>}
        </>}
      </CardContent></Card>
    </div>
  </>;
}
