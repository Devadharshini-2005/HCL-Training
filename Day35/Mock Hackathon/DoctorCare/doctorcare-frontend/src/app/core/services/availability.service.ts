import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../config';
import { Availability } from '../models/entities';
import { AvailabilityCreateRequest } from '../models/requests';

@Injectable({ providedIn: 'root' })
export class AvailabilityService {
  private readonly http = inject(HttpClient);

  /** Future, unbooked slots. `date` (yyyy-MM-dd) is matched against the UTC date. */
  getSlots(doctorId: number, date?: string): Observable<Availability[]> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http.get<Availability[]>(this.url(doctorId), { params });
  }

  create(doctorId: number, request: AvailabilityCreateRequest): Observable<Availability> {
    return this.http.post<Availability>(this.url(doctorId), request);
  }

  delete(doctorId: number, slotId: number): Observable<void> {
    return this.http.delete<void>(`${this.url(doctorId)}/${slotId}`);
  }

  private url(doctorId: number): string {
    return `${APP_CONFIG.apiUrl}/doctors/${doctorId}/availability`;
  }
}
