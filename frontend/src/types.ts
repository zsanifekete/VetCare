export type Role = 'Admin' | 'Assistant' | 'Veterinarian' | 'PetOwner';
export interface User { userId: string; email: string; firstName: string; lastName: string; roles: Role[] }
export interface AuthResponse extends User { token: string; expiresAt: string }
export interface RegistrationResponse { email: string; requiresEmailConfirmation: boolean }
export interface Pet { id: string; ownerId: string; name: string; speciesId: string; speciesName: string; breedId?: string; breedName?: string; gender: number; dateOfBirth?: string; weight?: number; color?: string; microchipNumber?: string; isActive: boolean }
export interface Owner { id: string; firstName: string; lastName: string; email: string; phoneNumber?: string; isActive: boolean; emailConfirmed:boolean; petCount?: number; createdAt?: string }
export interface StaffUser { id:string; firstName:string; lastName:string; email:string; roles:Role[]; isActive:boolean; emailConfirmed:boolean }
export interface StaffInvitationResponse { staff:StaffUser; invitationUrl:string|null }
export interface Veterinarian { id:string; firstName:string; lastName:string }
export interface Species { id: string; name: string; isActive: boolean }
export interface Breed { id: string; speciesId: string; name: string; isActive: boolean }
export interface Appointment { id: string; petId: string; veterinarianId: string; startAt: string; endAt: string; appointmentType: number; status: number; reason?: string; notes?: string }
export interface Examination { id: string; petId: string; veterinarianId: string; examinationDate: string; examinationType: number; diagnosis?: string; treatment?: string; notes?: string }
export interface Vaccination { id: string; petId: string; vaccineName: string; vaccinationType: number; administeredAt: string; nextDueDate?: string; veterinarianId: string; notes?: string }
export interface TimelineItem { id: string; petId: string; entryType: string; date: string; title: string; description: string; examinationType?: number; recordType?: number }
export interface DashboardData { activeOwners: number; activePets: number; todayAppointments: number; upcomingAppointments: number; totalExaminations: number; upcomingAppointmentsList: Array<Appointment & {petName:string;ownerName:string;veterinarianName:string}>; recentExaminations: Array<Examination & {petName:string;veterinarianName:string}> }
export interface AdminDashboardData { activeOwners: number; activePets: number; todayAppointments: number; upcomingAppointments: number; upcomingAppointmentsList: Array<Appointment & {petName:string;ownerName:string;veterinarianName:string}> }
export interface ServiceOffering { id: string; name: string; description: string; durationMinutes: number; price: number; isActive: boolean; createdAt: string; updatedAt?: string }
export interface ClinicSettings { clinicName: string; address: string; phoneNumber: string; email: string; website: string; openingHours: string; timeZoneId: string; updatedAt: string }
export interface AuditLogRecord { id: number; actorId: string; actorName: string; action: string; entityType: string; entityId: string; createdAt: string }
export interface AdminReport { fromDate: string; toDate: string; newOwners: number; newPets: number; appointments: number; scheduledAppointments: number; confirmedAppointments: number; completedAppointments: number; cancelledAppointments: number; noShowAppointments: number }
export interface PetInput { name: string; speciesId: string; breedId?: string | null; gender: number; dateOfBirth?: string | null; weight?: number | null; color?: string | null; microchipNumber?: string | null; ownerId?: string }
