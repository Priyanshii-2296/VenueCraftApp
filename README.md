# VenueCraft

## Problem Statement
College tech fests, exhibitions and hackathons are usually planned with scattered spreadsheets and chat groups: floor plans, budgets, vendors, volunteers, guest lists and deadlines live in different places, are hard to keep in sync, and are lost when a team changes. VenueCraft gives organisers one web portal to plan the venue, track money and coordinate people.

## Objectives
- Interactive venue blueprint (drag/resize/rotate stages, tables, stalls, seating, AV booths) with PDF floor-plan export
- Budget diary (estimated vs actual) with over-budget alerts
- Vendor directory, role allocation, guest/RSVP list, timeline and task tracker
- Secure multi-user access with three roles: **Administrator, Participant, Viewer**
- Persistent storage in SQL Server using **ADO.NET** (parameterized queries, transactions)

## Technology Stack
ASP.NET Core MVC (.NET 8) · C# · Razor Views · ADO.NET with Microsoft.Data.SqlClient · SQL Server (LocalDB/Express) · Cookie authentication + role-based authorization · PBKDF2 password hashing · iText 7 (PDF) · HTML5/CSS3 · JavaScript (fetch/AJAX)

## Architecture
```
Browser (Razor views + JS) --fetch/JSON--> Controllers (MVC + /api/*)
                                              |-- Services (validation, hashing, PDF, throttle)
                                              '-- Data (Db helper + repositories, ADO.NET) --> SQL Server
```
| Layer | Files |
|---|---|
| Controllers | `Account`, `Dashboard`, `Admin`, `Export`, `Api/AuthApi`, `Api/StateApi`, `Api/AdminApi` |
| Data (ADO.NET) | `Db`, `UserRepository`, `EventRepository`, `AuditRepository`, `DbInitializer` |
| Services | `PasswordHasher`, `EventValidator`, `PdfService`, `LoginThrottle`, `AuthHelper` |
| Database | `Database/schema.sql` (run automatically on first start) |

### Roles
| Role | Can do |
|---|---|
| Administrator | Everything a Participant can + `/Admin` panel (change roles, delete users, activity log) + export any event |
| Participant (default on register) | Create/edit/delete their own events and all event data; export their own floor plans |
| Viewer | Read-only access to all events; saving is rejected by the server (HTTP 403) |

### Database (ERD)
```mermaid
erDiagram
  Users ||--o{ Events : owns
  Events ||--o{ BudgetItems : has
  Events ||--o{ Vendors : has
  Events ||--o{ TeamRoles : has
  Events ||--o{ Guests : has
  Events ||--o{ Tasks : has
  Events ||--o{ TimelineItems : has
  Events ||--o{ LayoutItems : has
  Users ||--o{ AuditLog : writes
```

### Endpoints
`POST /api/auth/register|login|logout` · `GET/PUT /api/state` · `GET /Export/FloorPlan/{eventId}` (PDF) · `GET /Admin` · `GET /api/admin/users|audit|stats` · `PUT /api/admin/users/{id}/role` · `DELETE /api/admin/users/{id}`

## Installation / Execution
1. Install the .NET 8 SDK and SQL Server LocalDB (comes with Visual Studio) or SQL Express.
2. Check `ConnectionStrings:DefaultConnection` in `appsettings.json` (default targets `(localdb)\MSSQLLocalDB`). For SQL Express use `Server=.\SQLEXPRESS;Database=VenueCraftDB;Trusted_Connection=True;TrustServerCertificate=True`.
3. Run:
   ```
   dotnet restore
   dotnet run
   ```
4. Open http://localhost:5080. The database and tables are created automatically on first start.  
5. Demo admin: `bansi@gmail.com` / `1234` (change it before any real deployment). New sign-ups become Participants.
6. PDF floor plan: while logged in open `/Export/FloorPlan/<eventId>`.

## Security notes
Parameterized SQL only · PBKDF2-SHA256 hashes (210k iterations) · HttpOnly SameSite=Lax cookie · server-side validation of every field · role re-checked against the database on each request · login lock-out after 5 failures.

## University / Faculty: Faculty of Engineering and Technology — Department of Computer Science and Engineering

## Course - 01CE1523 - .NET Technologies

## Batch: B

## Team Members
- Priyanshi Solanki (Enrollment 92510120063)
- Bansi Bhimani (Enrollment 92510120059)

