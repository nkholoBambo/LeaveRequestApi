USE LeaveRequestDb;
GO

IF NOT EXISTS (SELECT 1 FROM Employees WHERE Email = 'alex.example@example.com')
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Department)
    VALUES ('Alex', 'Example', 'alex.example@example.com', 'Engineering');
END;

IF NOT EXISTS (SELECT 1 FROM Employees WHERE Email = 'sam.sample@example.com')
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Department)
    VALUES ('Sam', 'Sample', 'sam.sample@example.com', 'Operations');
END;

INSERT INTO LeaveBalances (EmployeeId, RemainingLeaveDays)
SELECT e.EmployeeId, 5
FROM Employees e
WHERE e.Email IN ('alex.example@example.com', 'sam.sample@example.com')
  AND NOT EXISTS (
      SELECT 1
      FROM LeaveBalances lb
      WHERE lb.EmployeeId = e.EmployeeId
  );