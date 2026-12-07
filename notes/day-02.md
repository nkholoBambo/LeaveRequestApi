## Notes



### Answers are from Claude, but I answered beforehand and got my answers reviewed

1. What stops two LeaveBalance rows from being saved for the same EmployeeId? 

Unique constraint: Right, and you also said where it goes: on EmployeeId in LeaveBalance. One thing to add is that this protects you at the database level, not only in your C# code. At work that matters because two requests can hit the API at the same moment and both pass a check in code. The database is the last line of defense, and it rejects the second insert no matter what the code did. Today you'll write it in OnModelCreating, and the migration turns it into a real unique index in SQL Server.



2. In your Day 1 notes, why does the foreign key sit on the "many" side?

Foreign key on the "many" side: Right. Here's the part that makes it click. One cell can only hold one value. A request row can hold the single EmployeeId it belongs to, but an employee row couldn't hold "all my request ids" in one column. So the many side stores the pointer to its one parent.



# Day 2 Notes

1. A migration is EF Core's generated blueprint for creating or changing tables, columns, indexes, and foreign keys in SQL Server.
2. Reading the `_InitialCreate.cs` file before running `database update` lets me verify that my C# models and `OnModelCreating` rules translated into the exact database schema I intended.
3. Checking the migration beforehand catches silent mismatches, like whether an enum is stored as text (`nvarchar`) instead of numbers or whether a unique index is actually created.
4. It also shows the `onDelete` behavior (`Cascade`), which warns me when deleting a parent row will automatically wipe related child records.
5. Reviewing migrations like normal code prevents accidental data loss or broken table changes before they ever touch a real database.