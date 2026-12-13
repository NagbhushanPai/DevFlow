# Free-Tier Deployment Runbook

Production target: **$0/month** using
- Frontend: Vercel static Angular build
- API + Admin + SignalR: Render free web services (Docker)
- Database: Neon PostgreSQL
- Cache: Upstash Redis (optional; in-memory fallback)
- Files: Supabase Storage via the S3-compatible API

This runbook tracks Phase 18 in [`../../Dev_Roadmap.md`](../../Dev_Roadmap.md):
the descriptors (`render.yaml`, `vercel.json`) are committed; provisioning and
verification are still open. Do not paste real secrets into Git.

---

## 1. Environment variables

### Neon PostgreSQL
| Variable / setting | Where | Notes |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | Render API + Admin | Use the **pooled** Neon endpoint for runtime traffic; include SSL (`sslmode=require` or the provider URL). |
| Direct Neon connection string | Your machine only | Use for `dotnet ef database update`. Do not use the pooled endpoint for migrations. |

### Render — API (`devflow-api`)
Defined in `render.yaml`; set secret values in the Render dashboard.

| Variable | Value / notes |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | Neon pooled endpoint |
| `JwtSettings__Secret` | Secret, at least 32 characters. Must match the Admin service. |
| `Seed__DemoData` | `false` |
| `HttpsRedirection__Enabled` | `false` (Render terminates TLS) |
| `ForwardedHeaders__Enabled` | `true` |
| `CORS_ALLOWED_ORIGINS` | Production Vercel origin only, e.g. `https://your-app.vercel.app` |
| `Cookies__CrossSite` | `true` |
| `REDIS_CONNECTION_STRING` | Optional Upstash `rediss://...`; unset = in-memory cache |
| `STORAGE_ENDPOINT` | `https://<project-ref>.storage.supabase.co/storage/v1/s3` |
| `STORAGE_ACCESS_KEY` | Supabase Storage S3 access key (server-side secret) |
| `STORAGE_SECRET_KEY` | Supabase Storage S3 secret key |
| `STORAGE_BUCKET` | `devflow-attachments` |
| `STORAGE_REGION` | Region shown in the Supabase Storage S3 configuration |
| `RUN_MIGRATIONS` | Leave unset by default. Set to `true` only for a deliberate one-off migration deploy, then unset. |

Render injects `PORT`; the Dockerfile binds to `http://+:${PORT:-8080}`. The liveness probe is
`/health` (does not query PostgreSQL). `/health/ready` checks the database.

### Render — Admin (`devflow-admin`)
Uses `backend/Dockerfile.admin`.

| Variable | Value / notes |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | Same Neon pooled endpoint as API |
| `JwtSettings__Secret` | Same secret as API |
| `HttpsRedirection__Enabled` | `false` |
| `ForwardedHeaders__Enabled` | `true` |

Admin uses its own cookie authentication and does not need storage, Redis, or CORS variables.

### Vercel — frontend
| Variable | Value / notes |
|---|---|
| `API_BASE_URL` | Build-time only: `https://<render-api-host>/api` (no trailing slash) |

`vercel.json` (`buildCommand: npm ci && npm run build:vercel`,
`outputDirectory: dist/devflow/browser`) runs `ng build` plus
`scripts/inject-runtime-config.mjs`, which stamps `API_BASE_URL` into
`assets/runtime-config.js` (loaded before the bundle; also served `no-cache`
via `vercel.json` headers). The default remains `/api` for Docker Compose and
local development. Changing `API_BASE_URL` requires a new Vercel deployment/build.

### Upstash Redis (optional)
- Set `REDIS_CONNECTION_STRING` to the Upstash `rediss://...` URL on Render.
- If unset, the API uses distributed memory cache and remains functional on a single instance.
- There is **no SignalR backplane**. Do not scale the API horizontally unless a Redis SignalR backplane is added.

### Supabase Storage
- Enable the S3 protocol under Storage configuration and generate S3 credentials. These credentials have broad server-side access across buckets; keep them only in Render's API environment.
- Create a **private** bucket named `devflow-attachments` (or set `STORAGE_BUCKET` to the bucket you created). Keep attachments private because the API authorizes downloads by project membership.
- Copy the S3 endpoint and region from Supabase's Storage S3 configuration, then set `STORAGE_ENDPOINT`, `STORAGE_ACCESS_KEY`, `STORAGE_SECRET_KEY`, `STORAGE_BUCKET`, and `STORAGE_REGION` on the Render API service.
- If replacing an existing storage provider, copy its objects into the same bucket/key paths before switching the API endpoint. Attachment records store opaque object keys, so preserving those keys keeps existing records valid.

---

## 2. Deploy order

1. **Create Neon database** and copy both pooled and direct connection strings.
2. **Apply migrations from your machine** using the direct endpoint (below).
3. **Enable Supabase's S3 protocol**, create the private bucket and credentials, and copy the endpoint and region into Render's API environment.
4. **Create the Neon branch/backup point** if available (rollback checkpoint).
5. **Deploy Render Blueprint/services** from `render.yaml`; fill secret placeholders in the dashboard.
6. Wait for API `/health` to return 200, then check `/health/ready`.
7. **Deploy Vercel** with `API_BASE_URL=https://<render-api-host>/api`.
8. Set/verify `CORS_ALLOWED_ORIGINS` to the exact production Vercel origin.
9. Run `docs/runbooks/cross-origin-manual-checks.md`.
10. Only after smoke tests pass, update the roadmap Phase 18 checkboxes.

### Apply migrations against Neon from your machine

Use the **direct** Neon endpoint (not the `-pooler` host). From the repo root:

```powershell
$env:ConnectionStrings__DefaultConnection = '<NEON_DIRECT_CONNECTION_STRING>'
$env:JwtSettings__Secret = '<any-design-time-secret-at-least-32-chars>'
dotnet ef database update --project backend/src/DevFlow.Infrastructure --startup-project backend/src/DevFlow.API
```

Do not commit the connection string. Remove the local env vars afterwards if desired.

---

## 3. Cold starts and free-tier caveats

- **Render free**: services spin down after inactivity. The first request can take ~30–60s while the container wakes. `/health` is intentionally DB-free so platform wake/liveness checks stay cheap; avoid probing `/health/ready` externally on a schedule.
- **Neon**: compute auto-suspends when idle; the first database query pays resume latency. EF retry-on-failure is enabled for transient connect failures.
- **SignalR**: a sleeping single instance drops realtime connections; the client auto-reconnects after wake. There is no backplane, so realtime only works within the one running API instance.
- **Cache**: Upstash is optional. Fail-open cache behavior means Redis outages degrade performance, not correctness.
- **Storage**: without Supabase storage env vars the API falls back to local disk, which is **not durable on Render**. Configure Supabase Storage before relying on attachments.
- **CORS**: only the production Vercel origin is allowed by design. Vercel preview URLs will not call the API unless you explicitly add them (not recommended for these credentials).
- **Demo seeding**: keep `Seed__DemoData=false` in production. Demo credentials are local-development only.

---

## 4. Rollback

- **Code**: revert the specific migration-step commit/PR on GitHub, redeploy Render/Vercel.
- **Database schema**: prefer restoring the Neon branch/backup taken before migration. Do not hand-edit applied migration history in production.
- **Config-only issues**: revert the changed Render/Vercel dashboard variable and redeploy/rebuild (Vercel env changes require a new deployment).
- **Data**: Neon branching/restore is the database recovery path; object deletion is not reversible from the app.

---

## 5. Verification checklist

- [ ] `GET https://<render-api>/health` → 200
- [ ] `GET https://<render-api>/health/ready` → 200 after Neon is awake
- [ ] Vercel app loads and calls `%API_ORIGIN%/api/...` (not same-origin `/api` 404s)
- [ ] Login persists after hard refresh (cross-site refresh cookie + `X-DevFlow-Client` header)
- [ ] SignalR connects and delivers issue/comment/notification events
- [ ] Attachment upload/download works through Supabase Storage
- [ ] Admin portal loads on its Render URL and `/health` returns 200

- Local development without these values uses local disk (`Storage__LocalPath`, or Compose volume `/data/attachments`).
