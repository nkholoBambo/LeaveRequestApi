# Authentication Design (v1.1.0)

Status: approved for implementation. Written before any code, as the plan for JWT authentication with two roles (`Employee` and `Manager`) on the Leave Request API.

## 1. The data

Table: `UserAccount`

- `UserAccountId` (`int`, Primary Key, required) — uniquely identifies each account row and matches the repo's `*Id` naming convention (`EmployeeId`, `LeaveRequestId`, `LeaveBalanceId`).
- `Username` (`nvarchar` / string, Unique index, required) — prevents duplicate logins; populated from the employee's work email on account creation because `Employee.Email` has no unique constraint.
- `PasswordHash` (`nvarchar` / string, required) — stores the salted hash from ASP.NET Core `PasswordHasher<UserAccount>`, never plaintext or reversible encryption.
- `Role` (`nvarchar` / string in DB, C# enum: `Employee` | `Manager`, required) — restricts access by role while keeping database values readable.
- `EmployeeId` (`int`, Foreign Key to `Employee`, Unique index, required) — enforces a one-to-one link so an employee cannot have multiple login accounts.

**Foreign key ownership:** `UserAccount` holds `EmployeeId` referencing `Employee`. Credentials stay out of HR/employee data, and a manager is still an employee.

## 2. The login flow

- Client sends `username` and `password` to `POST /api/auth/login`.
- Server looks up the `UserAccount` by `Username`.
- Server verifies the password against `PasswordHash` using ASP.NET Core's `PasswordHasher<UserAccount>` (never comparing or storing plaintext). On unknown user or invalid password, return `401` with the **same** body (e.g., `"Invalid username or password"`) so attackers cannot enumerate accounts.
- Server issues a signed JWT valid for 60 minutes containing `sub` (user id), `employeeId`, `role`, `exp`, issuer, and audience.
- Client sends `Authorization: Bearer <token>` on later requests; middleware validates signature (with zero clock-skew tolerance), expiry, issuer, and audience before hitting the controller.

## 3. The token

- **Include:** user id (`sub`), employee id, role, expiry (`exp`), issuer, and audience.
- **Never include:** passwords, password hashes, signing keys/secrets, or sensitive HR data.
- **Readable vs. tamper-proof:** Header and payload are Base64Url-encoded (anyone can decode them), while the signature prevents tampering using the server's secret key.

## 4. The access rules and table

**Principle:** the server decides what the caller is allowed to see. A client does not need to know the visibility rules in order to use an endpoint. For example, an employee who asks for the list without a filter gets their own requests, not an error.

Evaluation order (first match wins):

1. No valid token -> `401`
2. Wrong role (`[Authorize]` attribute) -> `403` (even if the id does not exist)
3. Request not found -> `404`
4. Caller's own request (for approve/reject) or mismatched `EmployeeId` (for create, or for an employee's list filter) -> `403`
5. Already decided -> `409`

| Scenario | Not logged in | Employee | Manager |
| --- | --- | --- | --- |
| Login (valid credentials) | `200` — Returns signed JWT | N/A (pre-auth) | N/A (pre-auth) |
| Login (unknown user or wrong password) | `401` — Identical `"Invalid username or password"` body | N/A (pre-auth) | N/A (pre-auth) |
| Create (own `EmployeeId`) | `401` — No valid token | `201` — Created for caller | `201` — Created for caller |
| Create (someone else's `EmployeeId`) | `401` — No valid token | `403` — Ownership mismatch | `403` — Ownership mismatch |
| List (no filter) | `401` — No valid token | `200` — Server applies the caller's own `EmployeeId` as the filter; returns only their requests | `200` — Returns all requests |
| List (own `EmployeeId`) | `401` — No valid token | `200` — Returns caller's requests | `200` — Returns that employee's requests |
| List (someone else's `EmployeeId`) | `401` — No valid token | `403` — Cannot view another employee's list | `200` — Returns that employee's requests |
| Approve (pending, not own, exists) | `401` — No valid token | `403` — Role check runs first | `200` — Approved |
| Approve (own request, pending) | `401` — No valid token | `403` — Role check runs first | `403` — Cannot decide own request |
| Approve (non-existent id) | `401` — No valid token | `403` — Role check runs first | `404` — Not found |
| Approve (already decided, not own) | `401` — No valid token | `403` — Role check runs first | `409` — Conflict |
| Approve (own request, already decided) | `401` — No valid token | `403` — Role check runs first | `403` — Self-decision check precedes `409` |
| Reject (pending, not own, exists) | `401` — No valid token | `403` — Role check runs first | `200` — Rejected |
| Reject (own request, pending) | `401` — No valid token | `403` — Role check runs first | `403` — Cannot decide own request |
| Reject (non-existent id) | `401` — No valid token | `403` — Role check runs first | `404` — Not found |
| Reject (already decided, not own) | `401` — No valid token | `403` — Role check runs first | `409` — Conflict |
| Reject (own request, already decided) | `401` — No valid token | `403` — Role check runs first | `403` — Self-decision check precedes `409` |

Token failure cases:

- Expired token -> `401` (with `ClockSkew = TimeSpan.Zero`).
- Tampered signature -> `401`.

All `401` and `403` responses use the same `ProblemDetails` shape as other errors.

## 5. Account provisioning

- A Development-only startup seeder creates two demo accounts if they are missing, hashing the passwords with `PasswordHasher<UserAccount>` (so it cannot be a plain SQL script). The initial passwords are read from git-ignored settings.
  - `Alex Example` with the role `Employee`
  - `Sam Sample` with the role `Manager`
- Together they cover every rule: Alex asking for Sam's list gets `403`, Sam can approve Alex's request, and Sam deciding their own request gets `403`.
- The accounts are linked to employees by work email, so `database/seed.sql` must run first. If an employee is not found, the seeder logs a warning and skips that account.
- Production account provisioning and admin user management are out of scope for v1.1.0. The demo usernames will be documented in `README.md`.

## 6. The tests

Controller unit tests (fake logged-in user):

- Employee creates for their own `EmployeeId` -> `201`.
- Employee creates for someone else's `EmployeeId` -> `403`.
- Manager creates for someone else's `EmployeeId` -> `403`.
- Employee lists with no filter -> only their own requests.
- Employee lists with someone else's `EmployeeId` -> `403`.
- Manager lists with no filter -> everyone's requests.
- Manager cannot approve or reject their own request -> `403`, including when it is already decided (`403`, not `409`).

Integration tests (whole app in memory, with a test database):

- No token on a protected endpoint -> `401`.
- Employee calls approve -> `403`.
- Employee calls reject -> `403`.
- Manager approves another employee's request -> `200`.
- Manager rejects another employee's request -> `200`.
- Expired token -> `401`.
- Tampered signature -> `401`.

Login tests:

- Unknown user -> `401`.
- Wrong password -> `401`.
- Both failures return the identical response body.
- Valid login -> `200` with a JWT.

Token and password hashing tests:

- The token's claims contain user id, employee id, role, and expiry.
- `PasswordHasher<UserAccount>` verifies the matching password and rejects a wrong one.
- The stored hash does not equal the plaintext password.

## 7. Settings and secrets

- Store the JWT signing key (at least 32 characters), issuer, audience, and expiry in `appsettings.Development.json` (or user secrets / environment variables), with a non-working placeholder in `appsettings.json`, matching how the SQL Server connection string stays out of Git. The placeholder must not be a working key, so a clone of the repository cannot be used to forge tokens.
- Set `ClockSkew = TimeSpan.Zero` on token validation so expiry tests are deterministic.

## 8. 401 vs 403

401 (Unauthorized) means the caller is not authenticated (missing, expired, invalid, or tampered token). 403 (Forbidden) means the caller is authenticated, but their role or ownership rule forbids the action. Clients need the distinction so they redirect to login on 401 and show a permission error without logging the user out on 403.

## 9. Out of scope

- Refresh tokens: adds rotation and revocation complexity not needed for v1.1.0.
- Password reset: requires email/token delivery infrastructure.
- Account lockout: deferred to keep initial auth behavior predictable.
- Self-service registration: accounts stay tied to seeded/provisioned employee records.
- Production user provisioning: deferred past v1.1.0.
- Login timing: checking a password takes longer than rejecting an unknown username, so a caller who measures response times could still tell which usernames exist, even though the messages are identical. This is a known weakness and is not mitigated in v1.1.0.