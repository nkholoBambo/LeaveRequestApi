# Week 2 Review

## What works
- Leave request creation (`POST /api/leave-requests`) validates dates, checks employee existence and leave balance, prevents overlapping active requests, and returns `201` with a `Pending` request.
- Approving (`POST /api/leave-requests/{id}/approve`) and rejecting (`POST /api/leave-requests/{id}/reject`) enforce decision/balance rules, update status and balance when valid, and return `404` or `409` when invalid.
- Listing leave requests (`GET /api/leave-requests`) supports optional `employeeId` and `status` filters, returns `400` for unknown status values, and maps responses through a shared helper method (`MapToResponse`).
- All 51 controller/domain tests pass with `FakeLeaveRepository`.

## What felt hard
- Wiring up the EF Core repository, packages, connection string, and database setup took extra care and time to get aligned.
- Keeping response mapping consistent across endpoints and checking how Scalar/OpenAPI binds query parameters (such as status names vs. numbers and how `null` behaves) took trial and error.

## A mistake I made and how I found it
- When I first tried using a `Map...` helper in `GetAll`, it didn't exist in the current context yet, so I created a private mapping method and extracted the duplicate `LeaveRequestResponse` constructions into it.
- During the debugging drill, Scalar initially sent no `status` value when I expected `Pending`, which made `status` `null` at the breakpoint. Once I set `status=Pending` explicitly and planted `r.Status != status.Value`, I found the bug: with a planted bug, the tests stayed green because they use a fake, and the debugger's `ToQueryString()` showed the wrong operator in the real SQL (`WHERE [l].[Status] <> @status_Value`, returning `Approved` and `Rejected` requests instead of only `Pending`).
- Tests that use a fake can't prove the real query works—only a live check or a test against a real database verifies the generated SQL and database filtering.

## What I want to get better at
- Using the debugger (`Variables`, `Call Stack`, and `Debug Console` expressions like `query.ToQueryString()`) faster as my first check when behavior looks unexpected.
- Keeping commits focused on a single change (`git add <file>`) and verifying working-tree state (`git status`) and tests (`dotnet test`) before moving on.

## Debugger Keys in My Own Words
- **F5:** Starts debugging or continues running until the next breakpoint or the program finishes.
- **F10:** Steps over the current line to the next line in the current method without stepping inside called methods.
- **F11:** Steps into a method call on the current line to trace inside it line by line.
- **Shift+F11:** Steps out of the current method back to the line in the caller that invoked it.