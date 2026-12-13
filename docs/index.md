# DevFlow documentation

Start with the [README](../README.md) for the quick start. This index maps the
rest of the docs to their audience.

| Doc | What it covers |
| --- | --- |
| [api.md](api.md) | Endpoint catalogue, auth model, SignalR realtime events |
| [architecture.md](architecture.md) | Clean Architecture layers, request pipeline, deployment shape |
| [requirements.md](requirements.md) | Functional/non-functional requirements (shipped MVP) |
| [mvp-scope.md](mvp-scope.md) | Historical MVP scope and completion criteria |
| [user-roles.md](user-roles.md) | Global, organization, team and project roles; permission matrices |
| [user-stories.md](user-stories.md) | User stories (implemented status noted inline) |
| [databases/entities.md](databases/entities.md) | Entities, fields and enums (source: Domain + EF configurations) |
| [databases/relationships.md](databases/relationships.md) | Relationships and implemented delete behavior |
| [databases/constraints.md](databases/constraints.md) | Lengths, uniqueness, value rules, concurrency |
| [databases/indexes.md](databases/indexes.md) | Implemented indexes; search/pagination strategy |
| [databases/er-diagram.md](databases/er-diagram.md) | Mermaid ER diagram |
| [runbooks/free-deployment.md](runbooks/free-deployment.md) | $0 production deploy: Vercel → Render → Neon/Supabase/Upstash |
| [runbooks/cross-origin-manual-checks.md](runbooks/cross-origin-manual-checks.md) | Post-deploy CORS/cookie/SignalR verification checklist |
| [../CONTRIBUTING.md](../CONTRIBUTING.md) | Branching, commits, local checks |
| [../Dev_Roadmap.md](../Dev_Roadmap.md) | Phased roadmap (Phases 1–17 complete; Phase 18 deployment open) |

Superseded: `DB_Design.md` and `ERDiagram.md` (SQL Server-era stubs) now point
to the `databases/` set above. `reasoning.md` files are historical engineering
notes, not specifications.
