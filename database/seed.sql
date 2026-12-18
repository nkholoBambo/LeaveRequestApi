IF NOT EXISTS (SELECT 1 FROM Employees WHERE Email = 'nkholoboy@example.com')
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Department)
    VALUES ('Nkholo', 'Bambo', 'nkholoboy@example.com', 'Engineering');
END;

IF NOT EXISTS (SELECT 1 FROM Employees WHERE Email = 'tkmatlala@example.com')
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Department)
    VALUES ('Toka', 'Matlala', 'tkmatlala@example.com', 'Finance');
END;

INSERT INTO LeaveBalances (EmployeeId, RemainingLeaveDays)
SELECT e.EmployeeId, 5
FROM Employees e
WHERE e.Email IN ('nkholoboy@example.com', 'tkmatlala@example.com')
  AND NOT EXISTS (
      SELECT 1
      FROM LeaveBalances lb
      WHERE lb.EmployeeId = e.EmployeeId
  );