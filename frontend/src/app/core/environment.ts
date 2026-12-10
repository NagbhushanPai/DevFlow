/**
 * Runtime-configurable endpoints. Defaults keep same-origin behavior (nginx proxies /api and
 * /hubs to the API in Docker Compose). For split hosting (e.g. Static Web Apps + App Service),
 * set these at build/deploy time via `environment.prod.ts` or a runtime config; both are
 * absolute-or-rooted URLs, and `apiBaseUrl` must not have a trailing slash.
 */
export const environment = {
  apiBaseUrl: '/api',
  hubUrl: '/hubs/issues',
};

/** True when `url` targets our API (same-origin `/api` locally, or the configured absolute base). */
export const isApiUrl = (url: string): boolean =>
  url.startsWith(`${environment.apiBaseUrl}/`) || url === environment.apiBaseUrl;

/** True for auth endpoints, which must never carry the bearer token or toast errors. */
export const isAuthUrl = (url: string): boolean =>
  url.startsWith(`${environment.apiBaseUrl}/auth/`);
