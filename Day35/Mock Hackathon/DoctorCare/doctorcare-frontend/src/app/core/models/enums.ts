// Mirrors Models/Enums/*.cs. System.Text.Json sends enums as numbers by default.

export enum UserRole {
  Patient = 1,
  Doctor = 2,
  Admin = 3,
}

export enum AppointmentStatus {
  Booked = 1,
  Completed = 2,
  Cancelled = 3,
}

export enum ConsultationMode {
  InPerson = 1,
  Online = 2,
}

export enum PaymentStatus {
  Pending = 1,
  Paid = 2,
  Refunded = 3,
}

export const APPOINTMENT_STATUS_LABELS: Record<AppointmentStatus, string> = {
  [AppointmentStatus.Booked]: 'Booked',
  [AppointmentStatus.Completed]: 'Completed',
  [AppointmentStatus.Cancelled]: 'Cancelled',
};

export const CONSULTATION_MODE_LABELS: Record<ConsultationMode, string> = {
  [ConsultationMode.InPerson]: 'In person',
  [ConsultationMode.Online]: 'Online',
};

export const PAYMENT_STATUS_LABELS: Record<PaymentStatus, string> = {
  [PaymentStatus.Pending]: 'Pending',
  [PaymentStatus.Paid]: 'Paid',
  [PaymentStatus.Refunded]: 'Refunded',
};
