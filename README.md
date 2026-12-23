# Leave Request API

[![CI](https://github.com/nkholoBambo/LeaveRequestApi/actions/workflows/ci.yml/badge.svg)](https://github.com/nkholoBambo/LeaveRequestApi/actions/workflows/ci.yml)

A REST API built with ASP.NET Core and Entity Framework Core for managing employee leave requests and leave balances. Employees use it to submit leave requests, while managers use it to approve or reject pending requests.

## Tech Stack

* C#
* .NET 10 / ASP.NET Core Web API
* Entity Framework Core
* SQL Server / SQL Server Express / LocalDB
* Scalar (API reference UI)
* xUnit (with in-memory SQLite for repository tests)

## Getting Started

1. **Prerequisites:** Install the .NET 10 SDK, SQL Server Express or LocalDB, and the EF Core CLI tool:
   ```powershell
   dotnet tool install --global dotnet-ef --version "10.*"
   ```
2. **Clone the repository:**
   ```powershell
   git clone [https://github.com/nkholoBambo/LeaveRequestApi.git](https://github.com/nkholoBambo/LeaveRequestApi.git)
   cd LeaveRequestApi
   ```
3. **Configure local settings:** Create `LeaveRequest.Api/appsettings.Development.json` using the `LeaveDb` connection string key and a placeholder server name (for example, `Server=YOUR_SERVER\\SQLEXPRESS;Database=LeaveRequestDb;Integrated Security=True;TrustServerCertificate=True;`). This file is git-ignored on purpose so local connection details aren't committed.
4. **Apply migrations:**
   ```powershell
   dotnet ef database update --project LeaveRequest.Api
   ```
5. **Seed sample data:** Choose the target database explicitly instead of letting the script switch context:
   * With `sqlcmd` (pass `-C` to trust the local certificate on ODBC Driver 18):
     ```powershell
     sqlcmd -S YOUR_SERVER\SQLEXPRESS -d LeaveRequestDb -C -i database\seed.sql
     ```
   * Or in SSMS: select `LeaveRequestDb` in the database dropdown first, then execute `database/seed.sql`.
6. **Run the API:**
   ```powershell
   dotnet run --project LeaveRequest.Api
   ```
   Then open `/scalar` on the address the terminal prints (for example, `http://localhost:5272/scalar`).

## API Endpoints

| Method | Path | What it does | Status codes |
| :--- | :--- | :--- | :--- |
| POST | `/api/leave-requests` | Creates a leave request | 201, 400, 404, 409 |
| GET | `/api/leave-requests` | Lists leave requests (with optional filters) | 200 |
| POST | `/api/leave-requests/{id}/approve` | Approves a pending leave request and deducts balance | 200, 404, 409 |
| POST | `/api/leave-requests/{id}/reject` | Rejects a pending leave request | 200, 404, 409 |

Any endpoint can also return a `500` on an unhandled failure.

![Create leave request 201 response](docs/images/create-201.png)
*Successful `201 Created` response when submitting a valid leave request in Scalar.*

![Conflict 409 ProblemDetails response](docs/images/conflict-409.png)
*Example `409 Conflict` response returned as `ProblemDetails` when a request conflicts with existing state.*

## Business Rules

* Inclusive day calculation and overlap checks prevent conflicting leave requests.
* Insufficient balance is rejected on creation, and balances are re-checked at approval time.
* Already-decided requests cannot be approved or rejected again.

## Error Responses

Every error response uses the `ProblemDetails` shape, a `500` never exposes internal stack traces or exception details, and an unknown status or badly formatted date returns `400`:

```json
{
  "type": "[https://tools.ietf.org/html/rfc9110#section-15.5.10](https://tools.ietf.org/html/rfc9110#section-15.5.10)",
  "title": "Conflict",
  "status": 409,
  "detail": "Leave request has already been decided."
}
```

## Running the Tests

```powershell
dotnet test
```

The test suite covers controller tests backed by a fake repository, business rule and validation tests, and repository tests against in-memory SQLite.

## Project Structure

* `LeaveRequest.Api/` — API controllers, `Services/` (business rules), data models, EF Core context, and migrations.
* `LeaveRequest.Tests/` — xUnit unit, validation, and in-memory SQLite repository tests.
* `database/` — Local SQL Server seed script (`seed.sql`).
* `docs/images/` — Scalar screenshots referenced in this README (`create-201.png`, `conflict-409.png`).
* `notes/` — Daily project notes.

## Known Limitations

* Employees and balances are managed outside the API (via `database/seed.sql` or direct DB inserts).
* Repository queries are tested against in-memory SQLite, not SQL Server, so engine-specific differences and migration scripts aren't covered by automated tests.
* The global exception handler has no automated test.
* Date ranges are not bounded against a calendar/year ceiling.
* Concurrency/locking under simultaneous requests is not yet guarded.