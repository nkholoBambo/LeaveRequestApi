# Notes

1. Why does the approve endpoint save the request's status and the balance with one SaveChangesAsync call, and what could go wrong if there were two?

2. Why is an empty list from a GET a 200 and not a 404?

# Answers

1. In Approve, both the request's Status (Approved) and the employee's RemainingLeaveDays are saved together in one SaveChangesAsync() call so they commit as a single unit. If there were two separate saves and the second one failed, you could end up with an approved request whose leave days weren't deducted.

2. An empty list from a GET returns 200 OK rather than 404 Not Found because the collection itself exists—having zero items match the filter is a valid empty result, whereas 404 means a specific requested resource wasn't found.


# Day 7 Notes

## Overview
Day 7 focused on finishing the `GET /api/leave-requests` list endpoint with filtering, aligning OpenAPI enum behavior with string status values, extracting a single shared response mapping helper in `LeaveRequestsController`, running a controlled debugging drill with EF Core's `ToQueryString()`, and wrapping up Week 2 with a review and `README.md` limitations.

## What I Built & Verified
- **Filtered `GET /api/leave-requests` endpoint:** Added optional `employeeId` and `status` query parameters passed straight through to `ILeaveRepository.GetRequestsAsync(employeeId, status)` and mapped results with `Select`, returning `200 OK` with an empty list `[]` when no records match (no `404` or `400` inside the controller action for empty results).
- **OpenAPI enum contract (`JsonStringEnumConverter`):** Added `[JsonConverter(typeof(JsonStringEnumConverter))]` (from `System.Text.Json.Serialization`) to `LeaveStatus` so OpenAPI/Scalar describes status values by name (`Pending`, `Approved`, `Rejected`) instead of raw numbers while EF Core continues persisting status as text via `HasConversion<string>()`.
- **Shared response mapping (`MapToResponse`):** Created a private mapping method in `LeaveRequestsController` and routed `Create`, `Approve`, `Reject`, and `GetAll` through it so `new LeaveRequestResponse` is constructed in one place (`git grep -n "new LeaveRequestResponse"` returns a single match).
- **Unit test suite:** Kept all 51 controller/domain tests passing against `FakeLeaveRepository`.

## Mistakes I Made & How I Resolved Them
- **Looking for a `Map...` helper that didn't exist yet:** When writing `GetAll`, referencing a `Map...` helper failed because I hadn't created a private mapping method yet. I wrote the private mapping helper myself, wired it into `GetAll`, verified all 51 tests passed, and then replaced the remaining inline `new LeaveRequestResponse` blocks in `Create`, `Approve`, and `Reject`.
- **Two unrelated changes in a single commit:** Staging everything with `git add .` bundled controller changes into the `"Describe LeaveStatus by name in OpenAPI"` commit. Lesson for next time: stage one file at a time with `git add <file>` so each commit stays focused on one change.
- **Incomplete first `git grep` cleanup:** After reverting `LeaveRepository.cs`, `git grep -n "new LeaveRequestResponse"` still showed four matches (lines 60, 98, 127, and 153) because `Create`, `Approve`, and `Reject` still had inline object initializers. Updating those three call sites to call the private helper brought the grep count down to one match.
- **Null `status` during the first debugger pass:** In the first planted-bug (`!=`) check, Scalar did not actually send `status=Pending` in the query string, so `status` arrived as `null` at the breakpoint and `if (status.HasValue)` never ran. Setting `status` explicitly to `Pending` in Scalar and checking the request URL (`http://localhost:5272/api/leave-requests?status=Pending`) fixed the test input.

## Debugging Drill Takeaways (`LeaveRepository.GetRequestsAsync`)
- **Why tests stayed green on a planted `!=` bug:** Changing `r.Status == status.Value` to `r.Status != status.Value` in `LeaveRepository` did not fail the 51 unit tests because those tests use `FakeLeaveRepository`, which runs its own in-memory filter rather than the real EF Core repository. Tests with a fake can't prove the real query works.
- **Clean run (`r.Status == status.Value`, `status=Pending`):**
  - `Variables` / `Locals` showed `status = Pending` and `employeeId = null`.
  - `Call Stack` showed `LeaveRequestsController.GetAll` directly below `LeaveRepository.GetRequestsAsync`.
  - `query.ToQueryString()` showed `WHERE [l].[Status] = @status_Value` with `DECLARE @status_Value nvarchar(4000) = N'Pending'` (parameterized, not concatenated into SQL text).
  - Scalar returned `200 OK` with only `Pending` requests.
- **Planted-bug run (`r.Status != status.Value`, `status=Pending`):**
  - `query.ToQueryString()` showed `WHERE [l].[Status] <> @status_Value`.
  - Scalar returned non-`Pending` requests (`Approved` and `Rejected`) instead of only `Pending`.
- **Cleanup & verification:** Reverted `LeaveRepository.cs` with `git restore LeaveRequest.Api/Repositories/LeaveRepository.cs` and verified a clean working tree (`git status`) and 51 passing tests (`dotnet test`).

## Documentation & Next Steps
- **README limitations:** Document that unknown status values return `400` (from model binding before the action runs) and that EF Core repository queries have no automated tests and were checked manually in Scalar.
- **Week 2 review & job search:** Complete `notes/week-2-review.md` with the four required headings, finish the 30-minute job search block, confirm `git status` is clean and pushed, and head into Day 8 (`UseExceptionHandler` with `ProblemDetails` and request validation attributes).