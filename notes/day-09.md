## Notes

# Questions
1. Why does a 500 response say almost nothing, while the server log says everything, and who is each one for?

2. In your own words, why did required work for the date properties when [Required] wouldn't have?

# Answers

1. The log stays on the server, and only the team can read it, so it's the safe place for the details. The two have different audiences. The response goes to the caller, who might be anyone, so it says almost nothing. The log is for you, so it says everything. That's why the handler logs the exception and also hides it. (The logs are sensitive, so access to them has to be protected, and that's likely what you meant.)

2. required vs [Required]: You're right that [Required] is for values that can be null. The missing part is what happens to a DateOnly. It can never be null, so a missing date quietly becomes 0001-01-01, and [Required] passes because the value isn't null. required works because the JSON reader refuses a body where the property isn't present at all.


##

1. An in-memory SQLite database only lives while its connection stays open, so TestDatabase keeps one SqliteConnection open and creates fresh contexts to verify real persistence.
2. Testing LeaveRepository against SQLite caught things fakes miss, including foreign key enforcement, generated IDs, unique constraints, and query filters.
3. The same != mutation in GetRequestsAsync that passed all 51 fake-backed tests on Day 7 caused failures here once real SQL ran.
4. Using SQLite in memory still doesn't prove SQL Server-specific behavior or cover GlobalExceptionHandler with automated tests.
5. Day 9 gave me real confidence in the repository layer while keeping what's untested honest.
6. When a test fails, I decide whether the code or the test is wrong by going back to my hand-calculated list, and I write the comment after I understand the row.