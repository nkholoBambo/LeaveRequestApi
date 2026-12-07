# Leave Request API

## Project Goal
- A REST API for managing employee leave requests and leave balances
- The API is used by employees who apply for leave days
- It is also used by managers to either approve or reject the requests
- It solves the problem of manually approaching managers to ask for leave

## Tech Stack
- C#
- .NET 10
- SQL Server
- EF Core
- ASP.NET Core
- Scalar
- xUnit

## Business Rules
- A leave request cannot ask for more days than the employee's remaining balance allows, where requested days are calculated inclusively (EndDate - StartDate + 1) and a request for the exact remaining balance is allowed
- Only a Pending leave request can be approved or rejected, and once it is Approved or Rejected it cannot be decided a second time
- A new leave request cannot overlap in dates with an existing Pending or Approved request for the same employee, while Rejected requests do not block a new request
- Requests where EndDate is before StartDate are rejected with a 400 response as input validation

## Known Limitations
- There is no manager table or login, so any caller can currently reject or approve a request
- Weekends and public holidays count as leave days
- The number of leave days left is checked when the request is submitted, not when it's approved
- Only annual leave is supported for now
- Deleting an employee also deletes their leave requests and balance; there is no delete-employee endpoint.

## Status
- Day 1: design and repo setup