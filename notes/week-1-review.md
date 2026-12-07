# Week 1 Review (Day 2 Checkpoint)

## What Worked Well
- **C# Entity Modeling (Step 3):** Writing `Employee`, `LeaveBalance`, `LeaveRequest`, and `LeaveStatus` felt familiar and straightforward, especially using `DateOnly` for calendar dates and `LeaveBalance?` to represent an optional balance.
- **Database Verification in SSMS (Step 6):** Testing real `INSERT` and `DELETE` queries in SQL Server confirmed that the `IX_LeaveBalances_EmployeeId` unique index blocks duplicate balances and that cascade delete cleans up child rows automatically.

## What Felt Hard & Took the Most Time
- **EF Core Wiring & Configuration (Step 4):** Moving from plain C# classes into `LeaveDbContext`, Fluent API configuration (`HasConversion<string>()` and `HasIndex().IsUnique()`), and registering `AddDbContext` in `Program.cs` took the most effort because there are several moving parts that must match by exact name.
- **Git Tracking & SSMS Query Batches:** Untracking `appsettings.Development.json` with `git rm --cached` so my local SQL Server instance name wouldn't be pushed to GitHub—and remembering that SSMS variables like `@EmployeeId` only live inside a single highlighted execution batch—cost extra debugging time, though both are clear now.