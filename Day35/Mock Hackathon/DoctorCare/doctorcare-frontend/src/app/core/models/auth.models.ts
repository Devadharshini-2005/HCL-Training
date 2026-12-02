/** DTOs/Auth/RegisterRequest.cs */
export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  phone?: string | null;
}

/** DTOs/Auth/LoginRequest.cs */
export interface LoginRequest {
  email: string;
  password: string;
}

/** DTOs/Auth/AuthResponse.cs */
export interface AuthResponse {
  patientId: number;
  fullName: string;
  email: string;
  token: string;
}
