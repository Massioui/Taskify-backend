# Architecture Baseline

**Status:** Initial direction, not a complete architecture design.

## Delivery approach

- Build a modular monolith for the first version.
- Deliver feature-by-feature as vertical slices: UI/API/domain/persistence/tests for a usable capability.
- Avoid microservices until independently deployable services solve a demonstrated problem.
- Keep product requirements separate from technical implementation choices.

## Proposed technology direction

| Concern | Initial direction | Status |
|---|---|---|
| Backend | ASP.NET Core Web API, C# | Proposed |
| IDE | Visual Studio | User preference |
| Frontend | Angular + TypeScript | Proposed |
| Database | Microsoft SQL Server | Proposed; user indicated SQL Server |
| Data access | Entity Framework Core, code-first migrations | Proposed |
| Identity | ASP.NET Core Identity for local accounts | Proposed |
| API contract | OpenAPI | Proposed |
| Backend tests | xUnit | Proposed |
| Real-time | SignalR if confirmed by requirements | Candidate, not required for first slice |
| CI/CD and hosting | GitHub Actions and Azure as a later delivery concern | Candidate |

## Security principles

- Authentication answers who the user is; authorization determines what that user may do.
- Task access is resource-specific. A user's permission can differ from task to task.
- Enforce authorization on the backend for every protected operation.
- Do not rely on hiding buttons or routes in Angular for security.
- Treat real-time messages as user-experience notifications, not as the security mechanism.

## AI-assisted development

AI may help explain, review, generate test ideas, identify edge cases and critique designs. The developer remains responsible for requirements, architecture, code, tests, security and final decisions. See `04-ai/AI_WORKING_AGREEMENT.md`.

## Deferred decisions

Detailed project structure, domain entities, API endpoints, database schema, deployment topology, observability stack, caching, idempotency and container strategy will be designed when a concrete requirement or sprint makes them relevant.
