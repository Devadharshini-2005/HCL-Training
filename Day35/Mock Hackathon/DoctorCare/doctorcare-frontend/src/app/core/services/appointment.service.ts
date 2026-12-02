import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../config';
import { Appointment } from '../models/entities';
import { AppointmentCreateRequest } from '../models/requests';

@Injectable({ providedIn: 'root' })
export class AppointmentService {
  private readonly http = inject(HttpClient);
  private readonly url = `${APP_CONFIG.apiUrl}/appointments`;

  /** patientId goes in the query string, as the controller expects. */
  book(patientId: number, request: AppointmentCreateRequest): Observable<Appointment> {
    const params = new HttpParams().set('patientId', patientId);
    return this.http.post<Appointment>(this.url, request, { params });
  }

  forPatient(patientId: number): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${this.url}/patient/${patientId}`);
  }

  /** `date` (yyyy-MM-dd) is matched against the UTC date. */
  forDoctor(doctorId: number, date?: string): Observable<Appointment[]> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http.get<Appointment[]>(`${this.url}/doctor/${doctorId}`, { params });
  }

  get(id: number): Observable<Appointment> {
    return this.http.get<Appointment>(`${this.url}/${id}`);
  }

  cancel(id: number): Observable<Appointment> {
    return this.http.patch<Appointment>(`${this.url}/${id}/cancel`, null);
  }

  complete(id: number): Observable<Appointment> {
    return this.http.patch<Appointment>(`${this.url}/${id}/complete`, null);
  }
}
