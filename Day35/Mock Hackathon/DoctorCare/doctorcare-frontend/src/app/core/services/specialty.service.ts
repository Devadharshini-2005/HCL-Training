import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../config';
import { Specialty } from '../models/entities';
import { SpecialtyRequest } from '../models/requests';

@Injectable({ providedIn: 'root' })
export class SpecialtyService {
  private readonly http = inject(HttpClient);
  private readonly url = `${APP_CONFIG.apiUrl}/specialties`;

  getAll(): Observable<Specialty[]> {
    return this.http.get<Specialty[]>(this.url);
  }

  get(id: number): Observable<Specialty> {
    return this.http.get<Specialty>(`${this.url}/${id}`);
  }

  create(request: SpecialtyRequest): Observable<Specialty> {
    return this.http.post<Specialty>(this.url, request);
  }

  update(id: number, request: SpecialtyRequest): Observable<Specialty> {
    return this.http.put<Specialty>(`${this.url}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
