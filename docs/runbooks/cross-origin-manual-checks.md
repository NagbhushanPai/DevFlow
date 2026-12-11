# Cross-Origin Manual Test Checklist (Vercel → Render)

Run after the first production deploy (and after any CORS/cookie change). Requires:
`CORS_ALLOWED_ORIGINS=https://<your-vercel-app>` and `Cookies__CrossSite=true` on the API.

## Browser checks (production origin)
- [ ] Hard-refresh the app logged out → lands on login (no CORS console errors).
- [ ] Log in → dashboard loads; Network tab: `POST /api/auth/login` has `Access-Control-Allow-Origin: https://<your-vercel-app>` and `Access-Control-Allow-Credentials: true`.
- [ ] Hard-refresh while logged in → session restores (refresh cookie sent; `POST /api/auth/refresh` returns 200 with `x-devflow-client` request header present).
- [ ] Create an issue in one tab → appears in a second tab without refresh (SignalR `issueCreated`).
- [ ] Edit issue status → realtime update in the other tab (`issueUpdated`); comment → `commentAdded`; notification bell updates (`notificationCreated`).
- [ ] Upload an attachment (if Supabase Storage is configured) → downloads via the API origin without CORS errors.
- [ ] Log out → redirected to login; hard refresh stays logged out.
- [ ] DevTools → Application → Cookies (API origin): `devflow_refresh` present with `SameSite=None; Secure; HttpOnly`, Path `/api/auth`.
- [ ] WS frames visible in Network → WS tab for `wss://<render-host>/hubs/issues?access_token=...`; if WebSockets blocked, long-polling fallback still delivers events (`transport=longPolling`).

## Negative checks
- [ ] From a disallowed origin (e.g. `https://evil.example.com` via curl with `Origin:` header): preflight to `/api/auth/login` returns **no** `Access-Control-Allow-Origin`.
- [ ] `POST /api/auth/refresh` with a valid cookie but **without** `X-DevFlow-Client` header returns **403** (CSRF guard).
- [ ] `POST /api/auth/refresh` without any cookie returns **401**.

## Notes
- Cold start: first request after ~15 min idle pays Render spin-up (~1 min) + Neon resume (~1–3 s). The SPA tolerates this (queries show a brief loading state); SignalR auto-reconnects.
- Preview deployments (`*-<team>.vercel.app`) are intentionally **not** allowed by CORS — they will fail API calls by design.
