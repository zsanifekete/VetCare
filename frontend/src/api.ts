import axios from 'axios';
import type { Appointment, AuthResponse, Breed, DashboardData, Examination, Owner, Pet, PetInput, RegistrationResponse, Species, StaffInvitationResponse, StaffUser, TimelineItem, Vaccination, Veterinarian } from './types';

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || '/api',
  timeout: 15_000,
  headers: { 'Content-Type': 'application/json' },
});
api.interceptors.request.use((config) => { const token = localStorage.getItem('vetcare-token'); if (token) config.headers.Authorization = `Bearer ${token}`; return config; });
api.interceptors.response.use((response) => response, (error) => { if (error.response?.status === 401) window.dispatchEvent(new Event('vetcare:unauthorized')); return Promise.reject(error); });
export function errorMessage(error: unknown) { if (axios.isAxiosError(error)) { const data = error.response?.data; if (typeof data === 'string') return data; if (data?.detail) return data.detail; if (data?.title) return data.title; if (data?.message) return data.message; if (data?.errors) return Object.values(data.errors).flat().join(' '); if (!error.response) return 'Nem érhető el a szerver. Ellenőrizd az API-címet és azt, hogy fut-e a backend.'; } return 'Váratlan hiba történt. Próbáld újra.'; }
export const apiService = {
  login: async (data: {email:string;password:string}) => (await api.post<AuthResponse>('/Auth/login', data)).data,
  register: async (data: {firstName:string;lastName:string;email:string;password:string;confirmPassword:string}) => (await api.post<RegistrationResponse>('/Auth/register', data)).data,
  confirmEmail: async (data:{email:string;token:string}) => (await api.post('/Auth/confirm-email',data)).data,
  resendConfirmation: async (email:string) => (await api.post('/Auth/resend-confirmation',{email})).data,
  completeInvitation: async (data:{email:string;token:string;password:string;confirmPassword:string}) => (await api.post('/Auth/complete-invitation',data)).data,
  dashboard: async () => (await api.get<DashboardData>('/Dashboard')).data,
  pets: async () => (await api.get<Pet[]>('/Pets')).data,
  pet: async (id:string) => (await api.get<Pet>(`/Pets/${id}`)).data,
  createPet: async (data:PetInput) => (await api.post<Pet>('/Pets', data)).data,
  updatePet: async (id:string,data:PetInput) => (await api.put<Pet>(`/Pets/${id}`,data)).data,
  deactivatePet: async (id:string) => api.delete(`/Pets/${id}`),
  owners: async () => (await api.get<Owner[]>('/Owners')).data,
  veterinarians: async () => (await api.get<Veterinarian[]>('/Users/veterinarians')).data,
  staff: async () => (await api.get<StaffUser[]>('/Users/staff')).data,
  inviteStaff: async (data:{firstName:string;lastName:string;email:string;role:'Assistant'|'Veterinarian'}) => (await api.post<StaffInvitationResponse>('/Users/staff/invitations',data)).data,
  deactivateStaff: async (id:string) => api.patch(`/Users/${id}/deactivate`),
  deleteStaff: async (id:string) => api.delete(`/Users/${id}`),
  owner: async (id:string) => (await api.get<Owner>(`/Owners/${id}`)).data,
  inviteOwner: async (data:{firstName:string;lastName:string;email:string;phoneNumber?:string}) => (await api.post<Owner>('/Owners/invitations',data)).data,
  deactivateOwner: async (id:string) => api.patch(`/Owners/${id}/deactivate`),
  deleteOwner: async (id:string) => api.delete(`/Owners/${id}`),
  myProfile: async () => (await api.get<Owner>('/Owners/me')).data,
  updateProfile: async (data:{firstName:string;lastName:string;phoneNumber?:string}) => (await api.put<Owner>('/Owners/me',data)).data,
  appointments: async () => (await api.get<Appointment[]>('/Appointments')).data,
  createAppointment: async (data:Partial<Appointment>) => (await api.post<Appointment>('/Appointments',data)).data,
  updateAppointment: async (id:string,data:Partial<Appointment>) => (await api.put<Appointment>(`/Appointments/${id}`,data)).data,
  cancelAppointment: async (id:string) => api.patch(`/Appointments/${id}/cancel`),
  updateAppointmentStatus: async (id:string,status:number) => (await api.patch<Appointment>(`/Appointments/${id}/status`,{status})).data,
  examinations: async () => (await api.get<Examination[]>('/Examinations')).data,
  createExamination: async (data:Partial<Examination>) => (await api.post<Examination>('/Examinations',data)).data,
  updateExamination: async (id:string,data:Partial<Examination>) => (await api.put<Examination>(`/Examinations/${id}`,data)).data,
  createMedicalRecord: async (data:{petId:string;recordType:number;title:string;description:string;recordedAt:string}) => (await api.post('/MedicalRecords',data)).data,
  vaccinations: async (petId?:string) => (await api.get<Vaccination[]>('/Vaccinations',{params:petId?{petId}:undefined})).data,
  createVaccination: async (data:Omit<Partial<Vaccination>,'nextDueDate'> & {nextDueDate?:string|null}) => (await api.post<Vaccination>('/Vaccinations',data)).data,
  updateVaccination: async (id:string,data:Omit<Partial<Vaccination>,'nextDueDate'> & {nextDueDate?:string|null}) => (await api.put<Vaccination>(`/Vaccinations/${id}`,data)).data,
  timeline: async (petId:string) => (await api.get<TimelineItem[]>(`/MedicalRecords/pets/${petId}/timeline`)).data,
  species: async () => (await api.get<Species[]>('/Species')).data,
  breeds: async (speciesId?:string) => (await api.get<Breed[]>('/Breeds',{params:speciesId?{speciesId}:undefined})).data,
};
