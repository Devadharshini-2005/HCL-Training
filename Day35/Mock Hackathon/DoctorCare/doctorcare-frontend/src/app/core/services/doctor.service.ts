import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../config';
import { Doctor } from '../models/entities';
import { DoctorCreateRequest } from '../models/requests';

@Injectable({ providedIn: 'root' })
export class DoctorService {
  private readonly http = inject(HttpClient);
  private readonly url = `${APP_CONFIG.apiUrl}/doctors`;

  getAll(specialtyId?: number): Observable<Doctor[]> {
    let params = new HttpParams();
    if (specialtyId) params = params.set('specialtyId', specialtyId);
    return this.http.get<Doctor[]>(this.url, { params });
  }

  get(id: number): Observable<Doctor> {
    return this.http.get<Doctor>(`${this.url}/${id}`);
  }

  create(request: DoctorCreateRequest): Observable<Doctor> {
    return this.http.post<Doctor>(this.url, request);
  }

  update(id: number, request: DoctorCreateRequest): Observable<Doctor> {
    return this.http.put<Doctor>(`${this.url}/${id}`, request);
  }

  /** Soft delete: the API sets IsActive = false. */
  deactivate(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
