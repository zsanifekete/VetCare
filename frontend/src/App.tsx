import { lazy, Suspense } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './auth';
import { AppLayout } from './components/AppLayout';

const LoginPage = lazy(() => import('./pages/AuthPages').then(m => ({ default: m.LoginPage })));
const RegisterPage = lazy(() => import('./pages/AuthPages').then(m => ({ default: m.RegisterPage })));
const RegistrationSentPage = lazy(() => import('./pages/AccountFlowPages').then(m => ({ default: m.RegistrationSentPage })));
const EmailConfirmationPage = lazy(() => import('./pages/AccountFlowPages').then(m => ({ default: m.EmailConfirmationPage })));
const InvitationActivationPage = lazy(() => import('./pages/AccountFlowPages').then(m => ({ default: m.InvitationActivationPage })));
const LandingPage = lazy(() => import('./pages/LandingPage').then(m => ({ default: m.LandingPage })));
const ServicesPage = lazy(() => import('./pages/ServicesPage').then(m => ({ default: m.ServicesPage })));
const PricingPage = lazy(() => import('./pages/PricingPage').then(m => ({ default: m.PricingPage })));
const ClinicPage = lazy(() => import('./pages/ClinicPage').then(m => ({ default: m.ClinicPage })));
const ContactPage = lazy(() => import('./pages/ContactPage').then(m => ({ default: m.ContactPage })));
const DashboardPage = lazy(() => import('./pages/DashboardPage').then(m => ({ default: m.DashboardPage })));
const PetsPage = lazy(() => import('./pages/PetsPage').then(m => ({ default: m.PetsPage })));
const OwnersPage = lazy(() => import('./pages/OwnersPage').then(m => ({ default: m.OwnersPage })));
const AppointmentsPage = lazy(() => import('./pages/ClinicalPages').then(m => ({ default: m.AppointmentsPage })));
const AdminAppointmentsPage = lazy(() => import('./pages/AdminAppointmentsPage').then(m => ({ default: m.AdminAppointmentsPage })));
const ExaminationsPage = lazy(() => import('./pages/ClinicalPages').then(m => ({ default: m.ExaminationsPage })));
const VaccinationsPage = lazy(() => import('./pages/ClinicalPages').then(m => ({ default: m.VaccinationsPage })));
const ProfilePage = lazy(() => import('./pages/ProfilePage').then(m => ({ default: m.ProfilePage })));
const PetDetailsPage = lazy(() => import('./pages/PetDetailsPage').then(m => ({ default: m.PetDetailsPage })));
const StaffPage = lazy(() => import('./pages/StaffPage').then(m => ({ default: m.StaffPage })));
const AdminServicesPage = lazy(() => import('./pages/AdminServicesPage').then(m => ({ default: m.AdminServicesPage })));
const AdminCatalogPage = lazy(() => import('./pages/AdminCatalogPage').then(m => ({ default: m.AdminCatalogPage })));
const AdminSettingsPage = lazy(() => import('./pages/AdminSettingsPage').then(m => ({ default: m.AdminSettingsPage })));
const AdminAuditPage = lazy(() => import('./pages/AdminAuditPage').then(m => ({ default: m.AdminAuditPage })));
const AdminReportsPage = lazy(() => import('./pages/AdminReportsPage').then(m => ({ default: m.AdminReportsPage })));

function Protected({children,roles}:{children:React.ReactNode;roles?:string[]}){
  const {user}=useAuth();
  if(!user)return <Navigate to="/bejelentkezes" replace/>;
  if(roles && user.roles.includes('Admin') && !roles.includes('Admin'))return <Navigate to="/dashboard" replace/>;
  if(roles&&!user.roles.some(role=>roles.includes(role)))return <Navigate to="/dashboard" replace/>;
  return <>{children}</>;
}
function Shell({children,roles}:{children:React.ReactNode;roles?:string[]}){
  return <Protected roles={roles}><AppLayout>{children}</AppLayout></Protected>;
}
function AppointmentsRoute(){
  const {user}=useAuth();
  return user?.roles.includes('Admin')?<AdminAppointmentsPage/>:<AppointmentsPage/>;
}

export default function App(){
  return <Suspense fallback={<div className="loading" role="status" aria-live="polite">Betöltés…</div>}><Routes>
    <Route path="/" element={<LandingPage/>}/>
    <Route path="/szolgaltatasok" element={<ServicesPage/>}/>
    <Route path="/arlista" element={<PricingPage/>}/>
    <Route path="/rendelonk" element={<ClinicPage/>}/>
    <Route path="/kapcsolat" element={<ContactPage/>}/>
    <Route path="/bejelentkezes" element={<LoginPage/>}/>
    <Route path="/regisztracio" element={<RegisterPage/>}/>
    <Route path="/regisztracio-sikeres" element={<RegistrationSentPage/>}/>
    <Route path="/email-megerosites" element={<EmailConfirmationPage/>}/>
    <Route path="/fiok-aktivalas" element={<InvitationActivationPage/>}/>
    <Route path="/dashboard" element={<Shell><DashboardPage/></Shell>}/>
    <Route path="/kisallatok" element={<Shell><PetsPage/></Shell>}/>
    <Route path="/kisallatok/:id" element={<Shell><PetDetailsPage/></Shell>}/>
    <Route path="/gazdik" element={<Shell roles={['Admin','Assistant']}><OwnersPage/></Shell>}/>
    <Route path="/csapat" element={<Shell roles={['Admin']}><StaffPage/></Shell>}/>
    <Route path="/admin/szolgaltatasok" element={<Shell roles={['Admin']}><AdminServicesPage/></Shell>}/>
    <Route path="/admin/torzsadatok" element={<Shell roles={['Admin']}><AdminCatalogPage/></Shell>}/>
    <Route path="/admin/beallitasok" element={<Shell roles={['Admin']}><AdminSettingsPage/></Shell>}/>
    <Route path="/admin/audit" element={<Shell roles={['Admin']}><AdminAuditPage/></Shell>}/>
    <Route path="/admin/riportok" element={<Shell roles={['Admin']}><AdminReportsPage/></Shell>}/>
    <Route path="/idopontok" element={<Shell><AppointmentsRoute/></Shell>}/>
    <Route path="/vizsgalatok" element={<Shell roles={['Assistant','Veterinarian','PetOwner']}><ExaminationsPage/></Shell>}/>
    <Route path="/oltasok" element={<Shell roles={['Assistant','Veterinarian','PetOwner']}><VaccinationsPage/></Shell>}/>
    <Route path="/profil" element={<Shell><ProfilePage/></Shell>}/>
    <Route path="*" element={<Navigate to="/" replace/>}/>
  </Routes></Suspense>;
}
