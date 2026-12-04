# Notes

1. One employee can have many leave requests, and one employee can only have one leave balance
2. Leave Request holds the employee id as a foreign key rather than a employee holding multiple request Ids, to enforce uniqueness
3. Putting the foreign key on the child side means you don't have to add or alter columns on Employee every time an employee submits another request
4. SQL Server enforces the foreign key constraint so a leave request cannot reference an EmployeeId that doesn't exist
5. For LeaveBalance, keeping EmployeeId as the foreign key (and enforcing uniqueness on it) connects the balance to one employee without duplicating employee columns