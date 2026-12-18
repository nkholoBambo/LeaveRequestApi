# Leave Request API

A REST API built with ASP.NET Core and Entity Framework Core for managing employee leave requests and leave balances. Employees use it to submit leave requests, while managers use it to approve or reject pending requests rather than handling leave requests manually. It enforces core scheduling, overlap, and balance rules while returning consistent error responses.


## Tech Stack
- C#
- .NET 10
- SQL Server (in-memory SQLite used for repository tests)
- EF Core
- ASP.NET Core
- Scalar
- xUnit


## Getting Started
1. Install the prerequisites: **.NET 10 SDK**, **SQL Server Express** or **LocalDB**, and the EF Core CLI tool pinned to .NET 10:
   ```powershell
   dotnet tool install --global dotnet-ef --version "10.*"
   ```

2. Clone the repo
   ```powershell
   git clone <your-repo-url>
   cd LeaveRequestApi
   ```

3. Create *LeaveRequest.Api/appsettings.Development.json* with your local connection string shape, this file is git-ignored on purpose so the local machine connection details are not committed.
   for example:
   ```json
   {
     "ConnectionStrings": {
       "LeaveDb": "Server=YOUR_SERVER\\SQLEXPRESS;Database=LeaveRequestDb;Integrated Security=True;TrustServerCertificate=True;"
     }
   }
   ```

4. Applying the database migrations to create LeaveRequestDb:
   ```powershell
   dotnet ef database update --project LeaveRequest.Api
   ```

5. Running the Api seed data test:
   use *database/seed.sql*

6. Starting the Api:
   ```powershell
   dotnet run --project LeaveRequest.Api
   ```
   then open */scalar* on the address terminal


## API Endpoints

| Method | Path | What it does | Status codes |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/leave-requests` | Creates a new leave request after checking employee existence, date order, overlap rules, and available balance | `201`, `400`, `404`, `409` |
| `GET` | `/api/leave-requests` | Lists leave requests with optional `employeeId` and `status` filters | `200`, `400` |
| `POST` | `/api/leave-requests/{id}/approve` | Approves a pending leave request and deducts the requested days from the employee's balance | `200`, `400`, `404`, `409` |
| `POST` | `/api/leave-requests/{id}/reject` | Rejects a pending leave request without deducting leave balance | `200`, `400`, `404`, `409` |

Any endpoint can also return `500` if an unhandled server exception occurs.


## Business Rules

1. A leave request cannot ask for more days than the employee's remaining balance allows, where requested days are calculated inclusively (EndDate - StartDate + 1) and a request for the exact remaining balance is allowed.

2. Leave balance is checked when a request is submitted and re-checked when it is approved; if another approval consumed days in between and the balance no longer covers the request, approval returns 409 Conflict without modifying status or balance.

3. Only a Pending leave request can be approved or rejected, and once a request is Approved or Rejected it cannot be decided a second time.

4. A new leave request cannot overlap in dates with an existing Pending or Approved request for the same employee, while Rejected requests do not block a new request.

5. Requests where EndDate is before StartDate are rejected with a 400 response.


## Error Response

All error responses use the ProblemDetails JSON format (title, status, detail, and errors where applicable) so clients handle errors consistently. Unhandled exceptions are caught by GlobalExceptionHandler and return a 500 ProblemDetails response without leaking stack traces, connection strings, or internal details to the caller (full details and the request path are logged on the server), while invalid/unrecognized status values or malformed date formats return 400.

Example:
```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "Leave request has already been decided.",
  "errors": null
}
```


## Running The Test

In the terminal, run:
   ```powershell
   dotnet test
   ```

There are 75 tests split across 3 areas:

- Controller tests using fake repositories to verify HTTP status codes, routing, and controller decisions without a database.

- Business rule and DTO validation tests to verify leave calculations, state transitions, overlap checks, and input validation attributes.

- Repository tests against an in-memory SQLite database to verify real EF Core queries, foreign keys, unique constraints, generated IDs, and persistence across contexts.


## Project Structure

1. LeaveRequest.Api — ASP.NET Core Web API controllers, DTOs, EF Core DbContext, migrations, repository implementation, and GlobalExceptionHandler.

2. LeaveRequest.Tests — xUnit test suite covering controller behavior, business/DTO validation rules, fake repositories, and SQLite repository tests.

3. database — SQL scripts such as seed.sql for local database setup.

4. docs/images — API response screenshots referenced in this README.


## Known Limitations

- Employees and leave balances are managed outside the API (there are no endpoints or UI to create/manage employees or balances).

- There is no manager authentication or authorization, so any caller can approve or reject a request.

- Repository queries are tested against in-memory SQLite rather than SQL Server, so SQL Server-specific behavior (such as column types, locking/concurrency, or migration scripts) is not covered by those tests.

- GlobalExceptionHandler does not currently have automated unit or integration tests.

- DateOnly inputs are not checked against a lower or upper date range, so extreme dates (such as year 1) can still pass if other rules allow.

- Weekends and public holidays count as leave days, and only annual leave is supported.

- Overlap and balance checks are not protected by database-level locking or concurrency tokens against simultaneous requests.