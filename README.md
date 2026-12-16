# Leave Request API

## Project Goal
- A REST API for managing employee leave requests and leave balances
- The API is used by employees who apply for leave days
- It is also used by managers to either approve or reject the requests
- It solves the problem of manually approaching managers to ask for leave

## Tech Stack
- C#
- .NET 10
- SQL Server (in-memory SQLite used for repository tests)
- EF Core
- ASP.NET Core
- Scalar
- xUnit

## Business Rules
- A leave request cannot ask for more days than the employee's remaining balance allows, where requested days are calculated inclusively (EndDate - StartDate + 1) and a request for the exact remaining balance is allowed
- Only a Pending leave request can be approved or rejected, and once it is Approved or Rejected it cannot be decided a second time
- A new leave request cannot overlap in dates with an existing Pending or Approved request for the same employee, while Rejected requests do not block a new request
- Requests where EndDate is before StartDate are rejected with a 400 response as input validation

## Known Limitations
- There is no manager table or login, so any caller can currently reject or approve a request
- Weekends and public holidays count as leave days
- The number of leave days left is checked when the request is submitted, not when it's approved
- Only annual leave is supported for now
- Deleting an employee also deletes their leave requests and balance; there is no delete-employee endpoint.
- Overlap validation currently runs in application code before saving, so simultaneous requests for overlapping dates can both succeed if neither has been persisted yet. Enforcing a database-level constraint or transaction would protect against concurrent writes
- **Leave balance checked at request creation, not approval:** A request is validated against the employee's remaining leave balance when submitted rather than deducted or re-checked at approval time, so multiple pending requests can exceed the remaining balance before approval.
- **Concurrent overlapping requests:** Two leave requests for overlapping dates submitted at nearly the same time can both pass the overlap check before either request is saved to the database; in production, this would be prevented with a database constraint or transaction.

## Limitations Day 6

- **Balance checks at submission and approval:** Leave balance is checked when a request is submitted and re-checked when it is approved. If another approval used up days in between and the balance no longer covers the request, approval returns `409 Conflict` without deducting balance or changing the request status.
- **No concurrency protection:** Two managers approving the same request simultaneously could both pass validation before either change is saved. Real systems use a concurrency token or transaction to prevent race conditions.

# Day 8

## Error Handling & Validation
- All error responses follow the `ProblemDetails` JSON format (`title`, `status`, `detail`, and validation `errors` where applicable).
- Unhandled server exceptions are caught by `GlobalExceptionHandler` and return a `500` `ProblemDetails` response without exposing stack traces, connection strings, or internal details to the caller; full exception details and the request path are logged on the server.
- Invalid or unrecognized status values and malformed date formats (such as invalid `DateOnly` values) return `400` responses before business logic runs.

## Known Limitations
- `LeaveRepository` queries are tested against an in-memory SQLite database rather than SQL Server, so behavior or edge cases specific to SQL Server are not covered.
- `GlobalExceptionHandler` does not currently have automated unit or integration tests (verified manually during development).
- `DateOnly` inputs are not checked against a lower or upper date range, so extreme dates (such as a request in year `1`) would still be accepted if they pass other rules.

## Status
- Day 1: design and repo setup
- Day 8: error handling, validation, and consistent `ProblemDetails` responses
- Day 9: `LeaveRepository` tests against in-memory SQLite and `!=` mutation check

# Day 9
- Added `LeaveRepositoryTests` using an in-memory SQLite helper (`TestDatabase`) that keeps one `SqliteConnection` open for the test lifetime and creates fresh `LeaveDbContext` instances to verify persistence.