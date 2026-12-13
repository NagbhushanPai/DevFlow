# Contributing to DevFlow

Thanks for contributing. Keep changes small, layered, and tested.

## Workflow

1. Open an issue describing the change (or link the PR to one).
2. Branch from `main`: `feature/<short-desc>` or `fix/<short-desc>`
   (`docs/<short-desc>` for documentation).
3. Implement with tests; keep the diff focused — no unrelated refactors.
4. Run the checks below; CI must be green (formatting is enforced).
5. Open a PR describing what changed and how it was verified.

## Conventions

- **Architecture:** Clean Architecture — Domain ← Application ← Infrastructure,
  API/Admin on top. Business rules live in Application services; controllers
  and hubs stay thin. Dependencies point inward only.
- **Style:** idiomatic C#/.NET 10 naming, small focused methods, constructor
  injection, `dotnet format` clean (CI fails otherwise; migrations excluded).
- **Commits:** Conventional Commits — `feat:`, `fix:`, `docs:`, `test:`, `chore:`.
- **Docs:** update the relevant file under `docs/` (start at
  [`docs/index.md`](docs/index.md)) in the same PR as behaviour changes.
  Never commit secrets or demo credentials.
- **Database:** add EF migrations with the Infrastructure project and commit
  them; CI fails on pending model changes.

## Local checks

```bash
# Backend (needs the .NET 10 SDK)
dotnet restore backend/DevFlow.slnx
dotnet format backend/DevFlow.slnx --verify-no-changes --exclude backend/src/DevFlow.Infrastructure/Persistence/Migrations
dotnet build backend/DevFlow.slnx --configuration Release
dotnet test backend/DevFlow.slnx

# Frontend (needs Node.js 22)
cd frontend
npm ci
npm run typecheck
npm test
npm run build

# Docker images (same builds CI performs)
docker build -f backend/Dockerfile -t devflow-api .
docker build -t devflow-frontend frontend
```

Integration tests need no database. To run the full stack locally see the
[README quick start](README.md#quick-start).
