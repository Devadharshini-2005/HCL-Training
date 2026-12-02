import { UserRole } from '../models/enums';

const ROLE_CLAIMS = ['role', 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

/** Reads the JWT payload for UI decisions only. The signature is NOT verified here. */
function readPayload(token: string): Record<string, unknown> | null {
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    return JSON.parse(atob(base64.padEnd(Math.ceil(base64.length / 4) * 4, '=')));
  } catch {
    return null;
  }
}

export function isTokenExpired(token: string): boolean {
  const payload = readPayload(token);
  if (!payload) return true;
  const exp = payload['exp'];
  return typeof exp === 'number' && exp * 1000 <= Date.now();
}

export function hasAdminRole(token: string): boolean {
  const payload = readPayload(token);
  return ROLE_CLAIMS.some((claim) => {
    const value = String(payload?.[claim] ?? '');
    return value === 'Admin' || value === String(UserRole.Admin);
  });
}
