## Notes

# Warm up questions

1. What do Arrange, Act and Assert mean, in your own words?

2. Why does HasEnoughBalance call CountDays and not do its own subtraction?

# Answers

1. Arrange: Setting up the inputs, variables, or initial state needed for the test, Act: Calling the method or operation under test, Assert: Comparing actual output with expected output

2. Because CountDays already handles inclusive day counting and date validation, calling it avoids repeating that logic in two places and keeps the balance check focused on comparing requested days to remaining days



# Day 4 Notes

1. The controller depends on `ILeaveRepository` rather than `LeaveDbContext` or SQL Server directly so business rules and HTTP status decisions stay decoupled from database details and can be unit-tested in isolation.
2. Using a fake repository in xUnit let me quickly test controller branching and validation/error paths—including pinning check order with the break test—without needing a live SQL Server instance.
3. Testing with Scalar and `LeaveRepository` (`EF Core`) proved the full runtime chain: Data Injection wiring (`AddScoped`), connection string configuration (`LeaveDb`), a real non-zero `leaveRequestId`, and `"Pending"` saved in SQL Server.
4. Scalar also exposed what was missing—such as duplicate overlapping requests returning `201` because overlap validation isn't implemented yet—while `RemainingLeaveDays` stayed `5` on submission.
5. Keeping repository and configuration boundaries clear makes swapping or adding database queries (like Day 5's overlap check) straightforward without rewriting controller logic.