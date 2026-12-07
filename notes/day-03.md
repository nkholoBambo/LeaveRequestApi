## Notes


# Warm-up questions

1. In one sentence, what does a migration do, and why is it reviewed like code?

2. What happens to an employee's requests and balance when the employee row is deleted, and why is that a risk in a real HR system?

# Refined answers
1. A migration is a blueprint for creating or changing tables, columns, indexes, and foreign keys in SQL Server, and it is reviewed like code because it changes real database structure and can silently cause data loss or schema bugs if wrong
2. When an employee row is deleted, their linked LeaveBalance and LeaveRequest rows are automatically deleted too due to cascade delete, which is a risk in a real HR system because companies often need leave history for audits, payroll, or compliance—or prefer to mark employees inactive rather than wiping records



## Close Off Notes
1. A test that passes on the first try isn't real proof until you've seen it fail when the rule is broken.

2. Stubbing LeaveRules to throw NotImplementedException first proved all 9 test cases could actually fail.

3. Passing ISO date strings into [InlineData] and parsing with DateOnly.Parse kept test data clean and readable.

4. Removing + 1 in CountDays left 3 tests passing by accident while 6 failed—showing why boundary values matter.

5. Having HasEnoughBalance call CountDays and use <= keeps day-counting in one place and allows exact-balance requests.