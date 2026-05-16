# Conference Migration Demo

A proof-of-capability ASP.NET Core 10 + EF Core 10 solution that demonstrates
migrating a multi-module OutSystems 11 conference-management application onto
modern .NET. Two projects (Web API + Razor Pages frontend), bilingual
English / Arabic UX with right-to-left support, and a Payroll surface that
exposes **both** a clean REST contract and the legacy OutSystems-shaped URL
so existing consumers can keep working unchanged during a phased cutover.

## Projects

- **`src/ConferenceApi`** — ASP.NET Core minimal API. Owns the EF Core
  `DbContext`, the 22-entity conference-domain schema, demo seed data, and
  every endpoint.
- **`src/ConferenceWeb`** — Razor Pages frontend. Three demo screens
  (Employees, Conference details, Payroll create + list), shared layout, a
  language toggle (EN ↔ AR) that swaps the entire UI to right-to-left, and
  a typed `HttpClient` that forwards the chosen language on every API call.

## Data model

22 entities total — 9 static lookups + 13 transactional entities. All
transactional entities carry the same audit + soft-delete column set
(`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `DeletedAt`, `DeletedBy`,
`IsActive`, `IsDeleted`) via the `Auditable` base class. Static lookups carry
both English and Arabic labels (`LabelEn` + `LabelAr`) and are seeded from
EF Core's `HasData(...)`. Transactional entities with localized names use
the same `NameEn` / `NameAr` twin-column pattern.

Demo data is generated on first run (only when the `Employees` table is
empty) via `Data/DemoSeed.cs`: 6 departments, 22 hand-curated bilingual
employees, 8 conferences mixing past/present/future + four statuses, 12
payroll records spread across employees and statuses, and the join rows
linking employees to conferences.

## API surface

| Verb | Path | Notes |
|---|---|---|
| `GET` | `/api/employees` | paginated, searchable, sortable; `?lang=en\|ar` selects the localised column |
| `GET` | `/api/employees/{id}` | both English and Arabic fields in the response |
| `GET` | `/api/conferences` | filterable by status |
| `GET` | `/api/conferences/{id}` | with attendee count and related payrolls |
| `GET` | `/api/payrolls` | clean REST, filterable by status / employee |
| `GET\|POST\|PUT\|DELETE` | `/api/payrolls[/{id}]` | clean REST (DELETE is soft) |
| `POST` | `/AnnualConference_IS/rest/PAYROLL/createPayroll` | legacy URL preserved from the OutSystems contract |
| `POST` | `/AnnualConference_IS/rest/PAYROLL/updatePayroll` | legacy URL preserved |
| `GET` | `/api/allowance-types` · `/api/payroll-statuses` · `/api/conference-statuses` · `/api/conf-request-statuses` | bilingual lookup tables |
| `GET` | `/api/config/languages` | the two supported UI languages |
| `GET` | `/api/config/health` | readiness probe |

Both Payroll surfaces (clean + legacy) call the same `PayrollService` — the
contract migration is a true thin facade with one source of truth.

Swagger UI is wired up in Development at `http://localhost:5500/swagger`. It
is deliberately disabled in Production.

## Running locally

The default connection string in `appsettings.json` points at
`(localdb)\MSSQLLocalDB` and a database named `ConferenceDemo`. On Windows
that works out of the box. On macOS / Linux, point both projects at a real
SQL Server instance by adding a gitignored `appsettings.Local.json`:

```jsonc
{
  "ConnectionStrings": { "Default": "Server=...;Database=ConferenceDemo;..." }
}
```

Then:

```bash
dotnet build ConferenceMigrationDemo.slnx -c Debug

# Terminal 1 — API at http://localhost:5500
dotnet run --project src/ConferenceApi

# Terminal 2 — Web at http://localhost:5400
dotnet run --project src/ConferenceWeb
```

The API applies EF Core migrations on startup and seeds demo data
idempotently (only when the database is empty).

## Bilingual / RTL story

`ConferenceWeb` reads a `ui.lang` cookie (set by the navbar toggle) and
hands the chosen language to the typed `HttpClient` so every API call
includes `?lang=en|ar`. The API picks the matching column for `displayName`
and `departmentName` fields and returns both columns where useful so the UI
can render side-by-side comparisons (see the Employee details modal).

When Arabic is selected, the shared layout swaps `bootstrap.min.css` for
`bootstrap.rtl.min.css`, sets `<html lang="ar" dir="rtl">`, and loads the
Cairo Google Font — the entire UI flips RTL without per-page changes.

## Authentication

Phase 1 demo runs anonymously. The "Login (Demo)" button in the navbar sets
a fake-user cookie that the layout uses to render the signed-in state — a
placeholder until the real identity provider is wired up. Replace
`Infrastructure/DemoAuth.cs` and the placeholder page handlers when adding
real SAML / OIDC.

## Tech choices

- **.NET 10** (both projects target `net10.0`)
- EF Core 10 + SQL Server provider; code-first migrations under
  `src/ConferenceApi/Data/Migrations/`; `HasData(...)` for static-entity
  seeding; `db.Database.Migrate()` invoked at startup
- Minimal APIs grouped by resource via extension methods — no controllers,
  no MediatR, no Repository pattern (keeps the demo legible)
- Razor Pages with a single `_Layout.cshtml`, Bootstrap 5.3 via CDN,
  conditional `bootstrap.rtl.min.css` + Cairo when the chosen language is
  Arabic
- Typed `HttpClient` configured at startup; CORS allow-list is read from
  configuration
- [Bogus](https://github.com/bchrobot/nbuilder) for the demo seed data
- Swashbuckle (Swagger UI) in Development only

## Repo layout

```
ConferenceMigrationDemo.slnx
├── src/
│   ├── ConferenceApi/
│   │   ├── Data/Entities/                     # 22 entity classes + StaticLookup + Auditable
│   │   ├── Data/ConferenceDbContext.cs        # EF Core context + HasData seeds
│   │   ├── Data/DemoSeed.cs                   # Bogus-driven demo data
│   │   ├── Data/Migrations/                   # InitialCreate
│   │   ├── Dtos/                              # Request / response shapes
│   │   ├── Endpoints/                         # Employees / Conferences / Payrolls (clean + legacy) / Lookups / Config
│   │   ├── Services/PayrollService.cs         # Shared by both Payroll surfaces
│   │   └── Program.cs
│   └── ConferenceWeb/
│       ├── Infrastructure/                    # LanguageMiddleware, DemoAuth
│       ├── Localization/LabelDictionary.cs    # ~70 EN/AR UI strings
│       ├── Models/                            # API contracts mirrored as POCOs
│       ├── Services/                          # IConferenceApiClient typed HttpClient
│       ├── Pages/
│       │   ├── Employees/Index.cshtml         # SCREEN 1
│       │   ├── Conferences/Index.cshtml       # SCREEN 2 (list)
│       │   ├── Conferences/Details.cshtml     # SCREEN 2 (detail)
│       │   ├── Payroll/Create.cshtml          # SCREEN 3
│       │   ├── Payroll/Index.cshtml           # SCREEN 3 (list + legacy-API preview)
│       │   ├── Shared/_Layout.cshtml          # Nav + lang toggle + demo login + RTL switch
│       │   ├── Language.cshtml                # POST handler — sets the lang cookie
│       │   └── DemoLogin.cshtml               # POST handler — sets the fake-user cookie
│       └── Program.cs
└── README.md · LICENSE · .gitignore
```

## License

MIT — see [LICENSE](LICENSE).
