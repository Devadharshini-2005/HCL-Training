import { ConsultationMode } from './enums';

/** DTOs/Doctor/DoctorCreateRequest.cs (used for create and update) */
export interface DoctorCreateRequest {
  fullName: string;
  email: string;
  phone?: string | null;
  qualification: string;
  experienceYears: number;
  consultationFee: number;
  specialtyId: number;
}

/** DTOs/Availability/AvailabilityCreateRequest.cs (ISO 8601 UTC strings) */
export interface AvailabilityCreateRequest {
  slotStart: string;
  slotEnd: string;
}

/** DTOs/Appointment/AppointmentCreateRequest.cs */
export interface AppointmentCreateRequest {
  doctorId: number;
  availabilityId: number;
  mode: ConsultationMode;
  notes?: string | null;
}

/** DTOs/Specialty/SpecialtyRequest.cs */
export interface SpecialtyRequest {
  name: string;
  description?: string | null;
}
