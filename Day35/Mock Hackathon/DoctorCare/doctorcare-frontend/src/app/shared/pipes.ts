import { Pipe, PipeTransform } from '@angular/core';
import {
  APPOINTMENT_STATUS_LABELS,
  AppointmentStatus,
  CONSULTATION_MODE_LABELS,
  ConsultationMode,
  PAYMENT_STATUS_LABELS,
  PaymentStatus,
} from '../core/models/enums';
import { parseApiDate } from '../core/utils/date';

/** API UTC string -> Date, ready for Angular's date pipe (shown in local time). */
@Pipe({ name: 'apiDate' })
export class ApiDatePipe implements PipeTransform {
  transform(value: string): Date {
    return parseApiDate(value);
  }
}

@Pipe({ name: 'statusLabel' })
export class StatusLabelPipe implements PipeTransform {
  transform(value: AppointmentStatus): string {
    return APPOINTMENT_STATUS_LABELS[value] ?? String(value);
  }
}

@Pipe({ name: 'modeLabel' })
export class ModeLabelPipe implements PipeTransform {
  transform(value: ConsultationMode): string {
    return CONSULTATION_MODE_LABELS[value] ?? String(value);
  }
}

@Pipe({ name: 'paymentLabel' })
export class PaymentLabelPipe implements PipeTransform {
  transform(value: PaymentStatus): string {
    return PAYMENT_STATUS_LABELS[value] ?? String(value);
  }
}
