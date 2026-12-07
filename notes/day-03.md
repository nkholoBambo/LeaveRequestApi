## Notes


# Warm-up questions

1. In one sentence, what does a migration do, and why is it reviewed like code?

2. What happens to an employee's requests and balance when the employee row is deleted, and why is that a risk in a real HR system?

# Refined answers
1. A migration is a blueprint for creating or changing tables, columns, indexes, and foreign keys in SQL Server, and it is reviewed like code because it changes real database structure and can silently cause data loss or schema bugs if wrong
2. When an employee row is deleted, their linked LeaveBalance and LeaveRequest rows are automatically deleted too due to cascade delete, which is a risk in a real HR system because companies often need leave history for audits, payroll, or compliance—or prefer to mark employees inactive rather than wiping records

