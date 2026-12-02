export const APP_CONFIG = {
  /** Relative URL: `ng serve` forwards it to the API through proxy.conf.json. */
  apiUrl: '/api',

  /**
   * The backend's AuthResponse has no role and registration always creates a Patient.
   * true  = every signed-in user can open the Admin pages (demo mode).
   * false = only users whose JWT carries the Admin role can open them.
   */
  openAdminPages: false,

  /** Currency used to display consultation fees. */
  currency: 'INR',
};
