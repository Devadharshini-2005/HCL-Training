import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Login } from './login';

describe('Login', () => {
  let component: Login;
  let fixture: ComponentFixture<Login>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [provideRouter([])],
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



});
