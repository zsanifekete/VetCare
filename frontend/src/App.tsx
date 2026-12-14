import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './auth';
import { AppLayout } from './components/AppLayout';
import { LoginPage, RegisterPage } from './pages/AuthPages';
import { RegistrationSentPage, EmailConfirmationPage, InvitationActivationPage } from './pages/AccountFlowPages';
import { LandingPage } from './pages/LandingPage';
import { ServicesPage } from './pages/ServicesPage';
import { PricingPage } from './pages/PricingPage';
import { ClinicPage } from './pages/ClinicPage';
import { ContactPage } from './pages/ContactPage';
import { DashboardPage } from './pages/DashboardPage';
import { PetsPage } from './pages/PetsPage';
import { OwnersPage } from './pages/OwnersPage';
import { AppointmentsPage, ExaminationsPage, VaccinationsPage } from './pages/ClinicalPages';
import { ProfilePage } from './pages/ProfilePage';
import { PetDetailsPage } from './pages/PetDetailsPage';
import { StaffPage } from './pages/StaffPage';

function Protected({children,roles}:{children:React.ReactNode;roles?:string[]}){
  const {user}=useAuth();
  if(!user)return <Navigate to="/bejelentkezes" replace/>;
  if(roles&&!user.roles.some(role=>roles.includes(role)))return <Navigate to="/dashboard" replace/>;
  return <>{children}</>;
}
function Shell({children,roles}:{children:React.ReactNode;roles?:string[]}){
  return <Protected roles={roles}><AppLayout>{children}</AppLayout></Protected>;
}

export default function App(){
  return <Routes>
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
    <Route path="/idopontok" element={<Shell><AppointmentsPage/></Shell>}/>
    <Route path="/vizsgalatok" element={<Shell><ExaminationsPage/></Shell>}/>
    <Route path="/oltasok" element={<Shell><VaccinationsPage/></Shell>}/>
    <Route path="/profil" element={<Shell><ProfilePage/></Shell>}/>
    <Route path="*" element={<Navigate to="/" replace/>}/>
  </Routes>;
}
