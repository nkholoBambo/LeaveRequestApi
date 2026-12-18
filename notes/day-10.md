## Notes

1. Why test the repository against SQLite when you already have controller tests with a fake?

2. Name one thing that testing against SQLite still can't prove about how the app behaves on SQL Server.

# Answers

1. Controller tests with a fake only test how the controller handles fake results, whereas testing LeaveRepository against SQLite checks real EF Core queries, foreign keys, unique indexes, and generated IDs against a real database engine

2. Using SQLite in memory still doesn't prove SQL Server-specific behavior or cover GlobalExceptionHandler with automated tests

## Revised answer

2. What SQLite can't prove: The first half is right, but it needs a concrete example, and the second half is a different gap. The missing handler test isn't a SQLite problem. It's a gap in the test suite, which you've already listed in the README. Examples of what SQLite can't prove about SQL Server:

- Column types: DateOnly is a real date in SQL Server, and plain text in SQLite.
- Case sensitivity and sorting of text comparisons can differ.
- Locking and concurrency: the "two requests at the same moment" limitation can't be reproduced.
- Your migrations: the in-memory database is built from your model with EnsureCreated, which skips the migration files completely. A mistake in a migration wouldn't show up in any of the tests.


## Notes

- Finished Day 10 for LeaveRequestApi by adding `database/seed.sql` and wiring `docs/images/create-201.png` and `docs/images/conflict-409.png` into `README.md`.
- Verified the setup steps and confirmed the README clearly covers prerequisites, connection-string shape, migrations, seeding, and `/scalar`.
- Kept error/test documentation honest: `ProblemDetails` responses, 75 xUnit tests (including SQLite repository tests), and SQL Server vs. SQLite limitations.
- Cropped screenshots to the request/response panes without machine names or private details.
- Ready to commit and push with `appsettings.Development.json` still ignored and `git status` clean.