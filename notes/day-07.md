# Notes

1. Why does the approve endpoint save the request's status and the balance with one SaveChangesAsync call, and what could go wrong if there were two?

2. Why is an empty list from a GET a 200 and not a 404?

# Answers

1. In Approve, both the request's Status (Approved) and the employee's RemainingLeaveDays are saved together in one SaveChangesAsync() call so they commit as a single unit. If there were two separate saves and the second one failed, you could end up with an approved request whose leave days weren't deducted.

2. An empty list from a GET returns 200 OK rather than 404 Not Found because the collection itself exists—having zero items match the filter is a valid empty result, whereas 404 means a specific requested resource wasn't found.


