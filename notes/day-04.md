## Notes

# Warm up questions

1. What do Arrange, Act and Assert mean, in your own words?

2. Why does HasEnoughBalance call CountDays and not do its own subtraction?

# Answers

1. Arrange: Setting up the inputs, variables, or initial state needed for the test, Act: Calling the method or operation under test, Assert: Comparing actual output with expected output

2. Because CountDays already handles inclusive day counting and date validation, calling it avoids repeating that logic in two places and keeps the balance check focused on comparing requested days to remaining days

