import { Routes } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from './core/guards/auth.guards';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'doctors' },
  {
    path: 'login',
    title: 'Sign in · DoctorCare',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login').then((m) => m.Login),
  },
  {
    path: 'register',
    title: 'Create account · DoctorCare',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/register').then((m) => m.Register),
  },
  {
    path: 'specialties',
    title: 'Specialties · DoctorCare',
    loadComponent: () =>
      import('./features/specialties/specialty-list').then((m) => m.SpecialtyList),
  },
  {
    path: 'doctors',
    title: 'Doctors · DoctorCare',
    loadComponent: () => import('./features/doctors/doctor-list').then((m) => m.DoctorList),
  },
  {
    path: 'doctors/:id',
    title: 'Book appointment · DoctorCare',
    loadComponent: () => import('./features/doctors/doctor-detail').then((m) => m.DoctorDetail),
  },
  {
    path: 'appointments',
    title: 'My appointments · DoctorCare',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/appointments/my-appointments').then((m) => m.MyAppointments),
  },
  {
    path: 'appointments/:id',
    title: 'Appointment · DoctorCare',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/appointments/appointment-detail').then((m) => m.AppointmentDetail),
  },
  {
    path: 'profile',
    title: 'My profile · DoctorCare',
    canActivate: [authGuard],
    loadComponent: () => import('./features/profile/profile').then((m) => m.Profile),
  },
  {
    path: 'admin',
    canActivate: [adminGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        title: 'Dashboard · DoctorCare',
        loadComponent: () => import('./features/admin/dashboard').then((m) => m.Dashboard),
      },
      {
        path: 'specialties',
        title: 'Manage specialties · DoctorCare',
        loadComponent: () =>
          import('./features/admin/manage-specialties').then((m) => m.ManageSpecialties),
      },
      {
        path: 'doctors',
        title: 'Manage doctors · DoctorCare',
        loadComponent: () =>
          import('./features/admin/manage-doctors').then((m) => m.ManageDoctors),
      },
      {
        path: 'slots',
        title: 'Availability · DoctorCare',
        loadComponent: () => import('./features/admin/manage-slots').then((m) => m.ManageSlots),
      },
      {
        path: 'appointments',
        title: 'Doctor appointments · DoctorCare',
        loadComponent: () =>
          import('./features/admin/doctor-appointments').then((m) => m.DoctorAppointments),
      },
    ],
  },
  {
    path: '**',
    title: 'Not found · DoctorCare',
    loadComponent: () => import('./features/not-found').then((m) => m.NotFound),
  },
];
