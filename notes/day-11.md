# 15 Q & A

1. In your design, which table holds the foreign key between Employee and LeaveRequest, and why that one and not the other?

LeaveRequest holds the EmployeeId foreign key because the relationship between Employee and LeaveRequest is one-to-many—one employee can submit many requests, so the "many" side stores the reference. Putting it on Employee wouldn't naturally represent multiple requests. LeaveBalance also references EmployeeId, though that side is constrained to one balance per employee rather than multiple requests.

2. Why is Employee.LeaveBalance declared with a ?, while LeaveRequest.Employee is set to null!?

Employee.LeaveBalance? (nullable reference): A leave balance is optional on the navigation property side—an employee might not have a LeaveBalance row loaded (or created yet), so EF Core's nullable reference type signals that it can legitimately be null without a compiler warning.
LeaveRequest.Employee = null! (null-forgiving operator): In C# with nullable reference types enabled, a required navigation property on an entity still needs an initial value (or constructor/required setup) so the compiler doesn't warn about uninitialized non-nullable properties. null! tells the compiler "trust me, EF Core or my code will populate this before it's used," even though it's not meant to stay null in a valid persisted entity.

3. What does a migration do, and why do you read it before applying it?

A migration is a versioned set of schema changes, like creating tables, adding columns, or altering indexes—that EF Core generates from your model to update the database. Reading it before applying catches unintended mismatches, such as accidental drops, wrong column types, or missing constraints that could fail or corrupt data

4. What exactly does the unique index on LeaveBalance.EmployeeId stop, and why have it in the database as well as in your code?

A unique index on LeaveBalance.EmployeeId prevents more than one balance row from being created for the same employee, not duplicate leave requests or double-approvals. Having it in the database as well as in code protects data integrity against race conditions, concurrent requests, or direct SQL inserts that bypass C# checks

5. Why does the API return DTOs and not the entities themselves?

Returning DTOs separates the public API contract from the database schema so internal model or migration changes don't automatically break clients. It also prevents over-exposing internal fields and avoids JSON serialization headaches like circular navigation references or unintended data shapes. Input DTOs likewise let you control exactly which fields callers are allowed to send

6. In Create, balance is checked before overlap. Why does that order matter, and which test protects it?

In Create, checking balance before overlap fails fast on a missing/insufficient balance before running conflict checks, so balance errors take precedence over overlap conflicts (and save work). Balance is still re-checked at approval time because it can change before a manager decides

7. Give one example from this project of a 400, a 404 and a 409, and say what makes each one different.

A 400 is a reversed date range (EndDate before StartDate), meaning the request input itself is invalid. A 404 is creating or acting on a non-existent employee or leave request—the target resource can't be found. A 409 is trying to approve or reject an already-decided leave request (or submitting one that overlaps an existing approved request), where the input and target exist but clash with current state

8. Why does HasEnoughBalance call CountDays and not do its own subtraction?

Because CountDays already handles inclusive day counting and date validation, calling it avoids repeating that logic in two places and keeps the balance check focused on comparing requested days to remaining days

9. Explain the overlap condition startA <= endB && startB <= endA using a real pair of date ranges, including one that touches on a single day

startA <= endB && startB <= endA is true whenever two inclusive ranges share at least one day—it's the complement of one range ending strictly before the other starts. For example, 2026-07-01..2026-07-05 and 2026-07-05..2026-07-10 touch on 2026-07-05, so both comparisons hold and they count as overlapping. By contrast, 2026-07-01..2026-07-05 and 2026-07-08..2026-07-12 fail startB <= endA and don't overlap

10. Why does Approve change the request and the balance and then call SaveChangesAsync only once?

Approve mutates both the leave request status and the employee's remaining balance in memory, then calls SaveChangesAsync() once so both updates commit atomically in a single transaction. If either write fails, neither change is left half-applied in the database, and it also avoids an extra round trip

11. What does AsNoTracking() do, and where did you use it?

AsNoTracking() tells EF Core to return entities from a query without registering them in the change tracker, reducing memory and snapshot overhead for read-only reads. Because those instances aren't tracked, edits to them won't be picked up automatically by SaveChangesAsync(). I used it in GetRequestsAsync (though I'll double-check its exact placement at the start of the query during the review fixes)

12. What can your controller tests (with a fake repository) prove, what can't they prove, and which tests cover the gap?

Controller tests with a fake repository can prove HTTP routing, status codes, DTO mapping, and how the controller reacts to mocked outcomes. They cannot prove real EF Core translation, SQL constraints (like foreign keys and unique indexes), or SQLite/SQL Server dialect quirks. Those gaps are covered by your repository/integration tests against in-memory SQLite (and, for anything still unverified, manual/local DB checks)

13. What does GlobalExceptionHandler do, and who sees what: the caller, and you?

GlobalExceptionHandler catches unhandled exceptions in the pipeline and translates them into a consistent ProblemDetails response instead of leaking raw stack traces. The caller sees only safe metadata (status, title, generic/controlled detail, and correlation info like traceId if present), while you (the developer/ops side) get the full exception details and stack trace in server logs

14. Why did the dates need the required keyword, and why wouldn't [Required] have worked for them?

In C# with nullable reference types, required is a compile-time/deserialization guarantee that a non-nullable date property must be initialized rather than left at a compiler-default/uninitialized state. [Required] is a data-annotation validation attribute—for value types like DateOnly, a default/missing value can still bind as default(DateOnly) (0001-01-01) or behave differently during model binding/validation than callers expect, so it alone doesn't enforce C# construction guarantees.

15. Pick one limitation from your README and explain how you would fix it in a real system.

A known limitation is that simultaneous requests aren't guarded against race conditions—two managers approving at once or two overlapping requests racing could slip past read-then-write checks. In a real system, I'd add optimistic concurrency tokens (rowversion) on LeaveRequest and LeaveBalance to catch DbUpdateConcurrencyException as a 409, backed by a database transaction with conditional updates or row locking so balances and status transitions stay atomic. I'd also add idempotency keys on mutations so client retries don't repeat side effects.


## AI Response

Marking

Correct: 1, 2, 3, 5, 7, 9, 10, 11, 12, 13. I'm marking 8 as correct too, with a note below.

Two of your answers are very good, and I'll say why:

9: your two sample ranges are the right ones to pick, one that touches on a single day and one that clearly doesn't. In an interview, an example beats a definition.
12: you named what the fake can prove, what it can't, and which tests cover the rest. That's the whole testing story of this project.

Partial:

6. (check order): Your reason, failing fast, is fine, but it's the smaller reason. The bigger one is what the status codes mean: a request that is wrong on its own is a 400, and it should be reported before we look at how it clashes with other data, which is a 409. The test that pins it is Create_Returns400_WhenBalanceIsInsufficientEvenIfRequestOverlaps.
14. (required vs [Required]): You're close. The missing sentence is the key one: a DateOnly can never be null, so a missing date arrives as 0001-01-01, which is a value, and [Required] only checks for null. required is enforced by the JSON reader, which rejects a body where the property is absent.
15. (concurrency): Your fix for the approve race is right: a rowversion token makes the second writer fail, and you can turn that into a 409. But a token can't protect the two overlapping creates race. Both requests insert new rows, and a row that doesn't exist yet has nothing to conflict on. For that one you need something both writers must touch: a transaction at serializable isolation, or a lock on the employee's balance row. Idempotency keys are a good extra, though they solve a different problem (client retries)


## Closing Notes 

1. Bug hunts are only useful if I actually know what my own tests assert.
2. In Snippet B, I first doubted that a test would catch a mutated balance on 409, but Approve_AlreadyDecidedRequest_ReturnsConflictWithoutChangingState already protects it.
3. All 15 closed-book questions are now answered in my own words, including the redone unique-index, CountDays, and DateOnly notes.
4. In Part 3, I moved AsNoTracking() to the start of GetRequestsAsync and split the missing-balance message in Approve with a test keeping all 76 tests green.
5. Next up is removing the hard-coded test count from README.md, committing these notes, and pushing with a clean working tree.