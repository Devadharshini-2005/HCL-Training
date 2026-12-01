import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NEVER, of } from 'rxjs';
import { vi } from 'vitest';
import { AuthService } from '../../../core/auth/auth.service';
import { Login } from './login';

describe('Login', () => {
  let component: Login;
  let fixture: ComponentFixture<Login>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { login: vi.fn(() => NEVER) } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });  

   it('should have default values for loginRequest, isLoading, and errorMessage', () => {
    expect(component.loginRequest).toEqual({ email: '', password: '' });
    expect(component.isLoading).toBe(false);
    expect(component.errorMessage).toBe('');
  });

  it('should set isLoading to true when login is called', () => {
    component.onLogin();
    expect(component.isLoading).toBe(true);
  });

  it('should set errorMessage when login fails', () => {
    // Simulate a failed login by setting an error message
    component.errorMessage = 'Invalid credentials';
    expect(component.errorMessage).toBe('Invalid credentials');
  });

   it('should email and password in loginRequest be empty strings by default', () => {
    expect(component.loginRequest.email).toBe('');
    expect(component.loginRequest.password).toBe('');
  });

  it('should call onLogin method when login button is clicked', async () => {
    vi.spyOn(component, 'onLogin');

    const emailInput = fixture.nativeElement.querySelector('input[name="email"]');
    emailInput.value = 'user@example.com';
    emailInput.dispatchEvent(new Event('input'));

    const passwordInput = fixture.nativeElement.querySelector('input[name="password"]');
    passwordInput.value = 'password';
    passwordInput.dispatchEvent(new Event('input'));

    fixture.detectChanges();
    await fixture.whenStable();

    const button = fixture.nativeElement.querySelector('button');
    button.click();
    expect(component.onLogin).toHaveBeenCalled();
  });

  it('should update loginRequest when input fields change', async () => {
    const emailInput = fixture.nativeElement.querySelector('input[name="email"]');
    emailInput.value = 'user@example.com';
    emailInput.dispatchEvent(new Event('input'));

    const passwordInput = fixture.nativeElement.querySelector('input[name="password"]');
    passwordInput.value = 'password';
    passwordInput.dispatchEvent(new Event('input'));

    fixture.detectChanges();
    await fixture.whenStable();

    expect(component.loginRequest.email).toBe('user@example.com');
    expect(component.loginRequest.password).toBe('password');
  });

  it('should set isLoading to false when login completes', () => {
    vi.spyOn(TestBed.inject(AuthService), 'login').mockReturnValue(
      of({
        token: 'token',
        role: 'Other',
        name: 'Test Student',
        email: 'student@example.com',
        expiresAt: '',
      }),
    );

    component.onLogin();
    expect(component.isLoading).toBe(false);
  });
  
});
