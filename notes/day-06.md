# Notes

1. A request has already been Approved, and someone tries to approve it again. Which status code should the API return, and why isn't it a 400?

2. Employee 1 has 5 days, and two Pending requests of 3 days each. A manager approves the first, and the balance drops to 2. Now the manager approves the second. What do you think the API should do, and why?

# Answers

1. 409 Conflict, because the request is valid on its own, but it clashes with the current server state since the request is already Approved and can't be approved again

2. It shouldn't approve/deduct when the remaining balance (2 days) is less than the request (3 days), because that would push the balance below zero


