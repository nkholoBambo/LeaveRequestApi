# Day 5 Notes

1. A request for 1 Dec to 3 Dec already exists for an employee. Which of these overlap with it, and why: 3 Dec to 5 Dec, 30 Nov to 30 Nov, 4 Dec to 6 Dec, 2 Dec to 2 Dec? (End dates are inclusive.)

2. In one sentence, what does a 409 status code mean, and how is it different from a 400?


# Answers

1. 3 Dec to 5 Dec overlap with it because both include 3 Dec and 2 Dec to 2 Dec overlap because 2 Dec is in between 1 to 3 Dec

2. A 409 Conflict means the request clashes with existing server state (such as overlapping an already-booked leave request), whereas a 400 Bad Request means the request itself is invalid or violates input rules (such as an end date before the start date)

# Claude's Response

1. Overlaps: You named the two overlapping ones and gave the right reason. You didn't say anything about the other two, and that's the half that matters on Day 5: 30 Nov to 30 Nov ends the day before the existing request starts, and 4 Dec to 6 Dec starts the day after it ends. Neither one overlaps. Most overlap bugs come from getting those two wrong, so be ready to say why in your tests.

2. 409 vs 400: Correct. One more detail: with a 409, the request is well formed, and it would succeed if the database were in a different state. With a 400, the request is wrong whatever the state.


# Q&A

# 1st Request
1. Overlap: Yes, 3 Dec is included in the existing request and in the one for 3 Dec to 5 Dec
2. Overlap: No, the existing 1 to 3 Dec request isn't touched in this request
3. Overlap: Yes, 1st of Dec is included in both requests
4. Overlap: No, this request doesn't touch the existing request
5. Overlap: Yes, in this request, the dates interfere with the existing request
6. Overlap: Yes, the request is identical with the existing request
7. Overlap: Yes, 2 Dec is included in both requests

# 2nd Request
8. Overlap: Yes, pending counts as an active status
9. Overlap: Yes, 2 and 3 Dec are already included in the first request
10. Overlap: No, even though dates overlap on paper, HasOverlap ignores rejected requests
11. Overlap: No, there's already nothing to overlap, so false is returned

# 3rd Controller
12. Status: 409 Conflict, Saved: No, the new request overlaps an active Pending request
13. Status: 201 Created, Saved: Yes, the existing rejected request is ignored by the overlap check, so there is no active conflict blocking the new request
14. Status: 400 Bad Request, Saved: No, the employee only has 2 days of balance for a 3 day request



- Date overlap checks use inclusive bounds so shared start/end days count as conflicts, while requests starting the day after or ending the day before pass.
- HasOverlap ignores Rejected requests so declined dates don't block new ones, and the real repository query filters by EmployeeId so one employee doesn't block another.
- A 409 Conflict means the request is valid on its own but clashes with existing server state, whereas a 400 Bad Request means the request itself is invalid or unaffordable.
- The balance-beats-overlap test exists to lock in check order: if someone swaps overlap before balance, an unaffordable overlapping request returns 409 instead of 400.
- Overlap validation in app code still has a concurrency gap when two requests arrive together, which is documented as a README limitation for a DB constraint or transaction.