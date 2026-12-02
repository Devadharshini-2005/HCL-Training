// Mirrors Models/*.cs as returned by the API (camelCase JSON).
// Navigation properties are optional: they are present only when the endpoint includes them.
import { AppointmentStatus, ConsultationMode, PaymentStatus } from './enums';

export interface Specialty {
  id: number;
  name: string;
  description?: string | null;
  doctors?: (Doctor | null)[] | null;
}

export interface Doctor {
  id: number;
  fullName: string;
  email: string;
  phone?: string | null;
  qualification: string;
  experienceYears: number;
  consultationFee: number;
  isActive: boolean;
  specialtyId: number;
  specialty?: Specialty | null;
}

export interface Availability {
  id: number;
  doctorId: number;
  slotStart: string;
  slotEnd: string;
  isBooked: boolean;
}

/** Shape returned by GET /api/patients/{id}. PasswordHash is deliberately not modelled. */
export interface Patient {
  id: number;
  fullName: string;
  email: string;
  phone?: string | null;
  createdAt: string;
}

export interface Appointment {
  id: number;
  patientId: number;
  patient?: Patient | null;
  doctorId: number;
  doctor?: Doctor | null;
  availabilityId: number;
  availability?: Availability | null;
  appointmentDate: string;
  status: AppointmentStatus;
  mode: ConsultationMode;
  paymentStatus: PaymentStatus;
  notes?: string | null;
  createdAt: string;
}

/** Anonymous object returned by GET /api/dashboard/summary. */
export interface DashboardSummary {
  patients: number;
  doctors: number;
  specialties: number;
  todayAppointments: number;
  upcomingAppointments: number;
  cancelledAppointments: number;
}
