declare global {
  interface Window {
    __DEVFLOW_CONFIG__?: { apiBaseUrl?: string };
  }
}

/**
 * Endpoints, resolved at startup:
 * - `assets/runtime-config.js` (loaded before the app bundle) may set
 *   `window.__DEVFLOW_CONFIG__.apiBaseUrl` (Vercel production builds inject the Render URL there).
 * - Default `/api` keeps same-origin behavior (nginx proxies /api and /hubs in Docker Compose/local dev).
 * `apiBaseUrl` must not have a trailing slash. The SignalR hub URL is derived from it:
 * `/api` -> `/hubs/issues`, `https://api.example.com/api` -> `https://api.example.com/hubs/issues`.
 */
const runtimeApiBaseUrl: unknown =
  typeof window !== 'undefined' ? window.__DEVFLOW_CONFIG__?.apiBaseUrl : undefined;

export const environment = {
  apiBaseUrl:
    typeof runtimeApiBaseUrl === 'string' && runtimeApiBaseUrl.length > 0 ? runtimeApiBaseUrl : '/api',
  hubUrl: deriveHubUrl(
    typeof runtimeApiBaseUrl === 'string' && runtimeApiBaseUrl.length > 0 ? runtimeApiBaseUrl : '/api',
  ),
};

/** Derives the SignalR hub URL hosted next to the API (`<origin>/hubs/issues`). */
export function deriveHubUrl(apiBaseUrl: string): string {
  if (!apiBaseUrl.startsWith('http')) {
    return '/hubs/issues';
  }

  const { origin } = new URL(apiBaseUrl);
  return `${origin}/hubs/issues`;
}

/** True when `url` targets our API (same-origin `/api` locally, or the configured absolute base). */
export const isApiUrl = (url: string): boolean =>
  url.startsWith(`${environment.apiBaseUrl}/`) || url === environment.apiBaseUrl;

/** True for auth endpoints, which must never carry the bearer token or toast errors. */
export const isAuthUrl = (url: string): boolean =>
  url.startsWith(`${environment.apiBaseUrl}/auth/`);

/** Custom header required by the API on cookie-authenticated calls in cross-site mode (CSRF defense). */
export const crossSiteClientHeader = {
  name: 'X-DevFlow-Client',
  value: 'devflow-web',
} as const;
