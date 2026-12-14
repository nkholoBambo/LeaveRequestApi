# Notes

1. In your own words, what is ProblemDetails, and why would a team want every error from an API to have the same shape?

2. In the SQL you read yesterday, why was 'Pending' passed as a parameter instead of being written into the query text?

# Answers

1. ProblemDetails is a standard JSON format for errors, with fields like status (the number), title (a short summary), detail (the explanation) and type. A client that knows the format can handle every error in the API with the same code. Without it, each endpoint might invent its own shape, and every client has to guess

2. Pending was passed as a parameter (@status_Value) instead of being written directly into the SQL text to prevent SQL injection—keeping user-supplied input separate from the SQL command so it can't be treated as SQL code—and to let the database safely bind the value and reuse execution plans




# Day 8 Notes — Global Error Handling, Validation & ProblemDetails

1. Returning raw exceptions or stack traces on a 500 response can leak server paths, database names, or internal implementation details to callers.
2. Returning a safe `ProblemDetails` payload with status 500 protects internals while giving callers a predictable error shape.
3. Logging the full exception along with the request path on the server keeps the diagnostic details needed to investigate failures.
4. Using `ProblemDetails` across framework validation and controller errors gives clients one consistent error format to handle.
5. Always stop running API processes, start fresh, and check new startup logs before trusting live endpoint results.