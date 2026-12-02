import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../config';
import { Patient } from '../models/entities';

@Injectable({ providedIn: 'root' })
export class PatientService {
  private readonly http = inject(HttpClient);

  get(id: number): Observable<Patient> {
    return this.http.get<Patient>(`${APP_CONFIG.apiUrl}/patients/${id}`);
  }
}
