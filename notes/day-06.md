# Notes

1. A request has already been Approved, and someone tries to approve it again. Which status code should the API return, and why isn't it a 400?

2. Employee 1 has 5 days, and two Pending requests of 3 days each. A manager approves the first, and the balance drops to 2. Now the manager approves the second. What do you think the API should do, and why?

# Answers

1. 409 Conflict, because the request is valid on its own, but it clashes with the current server state since the request is already Approved and can't be approved again

2. It shouldn't approve/deduct when the remaining balance (2 days) is less than the request (3 days), because that would push the balance below zero



# Close Off

1. Implemented Approve and Reject endpoints with guards for missing requests (404), already-decided requests (409), and balance coverage (409).
2. Approval mutates status and deducts days in memory, then calls SaveChangesAsync once so both changes commit together or neither does.
3. Reject updates status to Rejected without touching leave balance, using a single SaveChangesAsync call.
4. Verified all 43 tests pass—including a break drill on balance checks—and checked live behavior in Scalar and SSMS.
5. Extracted shared response mapping, updated README limitations for balance and concurrency, and committed each step cleanly.