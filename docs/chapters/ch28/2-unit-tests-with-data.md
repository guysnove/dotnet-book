---
chapter: 28
lesson: 2
---

# Unit tests with data

## Unit tests that need a database {: data-t="1031" }

### Unit/AccountServiceTests.cs: a real database, in memory

{{code 28/TaskFlow.Tests/Unit/AccountServiceTests.cs 15-30}}

`AccountService` is harder to test: it needs a database. Here’s a neat solution. SQLite can create a database in memory: a real database, with real SQL, that exists only while its connection is open. Each test class instance opens one, so every test starts with an empty database. The context uses that open connection. Then `Database.Migrate`: the same migrations as the real app, so the tables and rules, like the NOCASE email, are exactly the same.

The clock is a `FakeTimeProvider`, from the testing package, starting at nine o’clock on the eighth of November. Remember when TaskFlow started asking for a Time Provider, instead of reading the real clock directly? This is the reward: tests control time. Then the real `AccountService`, with a real `PasswordHasher`, the fake clock, and `NullLogger`, which throws log messages away. Finally, Dispose: xUnit calls it after each test, and it closes the connection, which deletes the in-memory database.

### Four tests for AccountService

{{code 28/TaskFlow.Tests/Unit/AccountServiceTests.cs 39-54}}

Four tests, for rules from Chapter 25. First user is admin, second is not: register two, and check `IsAdmin` on each. These tests are async, because the service is: an async Task method, with await, works in xUnit just like anywhere else. The password is never stored as typed: the hash isn’t equal to the password, and doesn’t even contain it.

{{code 28/TaskFlow.Tests/Unit/AccountServiceTests.cs 65-80}}

The same email in other capitals is refused: Register Async returns null.

{{code 28/TaskFlow.Tests/Unit/AccountServiceTests.cs 66-79}}

And the lockout. Five wrong passwords, then even the right one is refused: `LockedOut`. Then the best line in this file: `_clock.Advance`, by the lockout time plus one second. The test waits five minutes without waiting at all. And now the right password succeeds. Testing that by hand meant really waiting five minutes.

### In-memory SQLite, or a fake?

{{picture 28-027-0 | In-memory SQLite, or a fake? SQLite in memory A fake repository; AccountServiceTests OverdueSummaryTests; real SQL, real migrations no database at all; catches NOCASE, unique index... instant; slower tests only the logic above it; tests the database rules too needs an interface to stand in for; Both are useful. Use the database when its rules matter to the test; a fake when they don't.}}

{{picture 28-027-1 | Question: Why does each AccountServiceTests test start with an empty database? A) xUnit deletes the file. B) xUnit creates a new instance per test; each opens its own 'memory: database. C) Migrate() deletes data. D) SQLite resets every second.}}

There are two ways to deal with a database in tests, and this chapter uses both. SQLite in memory: real SQL, real migrations. It caught real rules, like the NOCASE email. A little slower, but it tests the database’s rules too. A fake: no database at all, instant, and it only tests the logic above it. It needs an interface, so the fake can stand in. You’ll see one in a moment. Use the real database when its rules matter to the test, and a fake when they don’t.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-028-0 | Question: Why does each AccountServiceTests test start with an empty database? A) xUnit deletes the file. B) xUnit creates a new instance per test; each opens its own :memory: database. C) Migrate() deletes data. D) SQLite resets every second. Note: New instance per test > new connection > new in-memory database; Dispose closes it.}}

A checkpoint. Why does each test start with an empty database?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. xUnit creates a new instance of the test class for every test. Each instance opens its own in-memory connection, which is a brand-new database, and Dispose closes it afterwards. Tests can’t affect each other.

</details>

### One idea per test

{{picture 28-029-0 | One idea per test. One giant test Small, focused tests; TestAccounts() four methods; register, sign in, lockout, admin... in one method each checks one rule; the first failure hides the rest each failure names its rule; result: "something in accounts" easy to read, easy to fix; Several asserts are fine — as long as they check one idea (like the lockout's before and after).}}

{{picture 28-029-1 | Question: SameEmail_InOtherCapitals_IsRefused passes. Which part of TaskFlow makes it pass? A) The C# string comparison. B) The NOCASE collation on Users.Email, created by the migrations. C) xUnit. D) The password hasher.}}

Why four small tests, instead of one big one? One giant test that registers, signs in, checks lockout and admin, all at once: the first failure stops it, hiding everything after. And a red result only says: something in accounts is broken. Small, focused tests: each checks one rule, and each failure names its rule. Several asserts in one test are fine, as long as they check one idea, like the lockout test checking before and after the five minutes.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-030-0 | Question: SameEmail_InOtherCapitals_IsRefused passes. Which part of TaskFlow makes It pass? A) The C# string comparison. B) The NOCASE collation on Users.Email, created by the migrations. C) xUnit. D) The password hasher. Note: The test runs the real migrations, so the database's own rule is tested too.}}

A checkpoint. The test for the same email in other capitals passes. What makes it pass?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The NOCASE collation on the email column, created by the migrations from Chapter 25. Because the test runs the real migrations, it tests the database’s own rule too. A fake repository couldn’t have caught a mistake there.

</details>

## Unit tests with a fake {: data-t="1326" }

### Unit/OverdueSummaryTests.cs: a fake repository

{{code 28/TaskFlow.Tests/Unit/OverdueSummaryTests.cs 12-26}}

One more unit test, with an important idea: a fake. The `OverdueSummaryViewComponent` needs a task repository. In tests, we don’t want the database at all. Remember the in-memory repository from Chapter 21, before EF Core? It’s still in the project, and it implements the same I Task Repository interface. So it can stand in for the database. The component also needs to know who is signed in. A tiny fake class, `SignedInUser`, implements `ICurrentUser` in four lines: always signed in, always user one. That’s the reward for depending on interfaces: tests can hand in simple replacements.

{{code 28/TaskFlow.Tests/Unit/OverdueSummaryTests.cs 20-35}}

Then: create the component with the fake repository, the fake clock, options with two days, and the fake user. Invoke it, take the model from the result, and check the counts. The in-memory repository’s sample tasks are relative to today: write report, due two days ago, is overdue; call supplier, due tomorrow, is due soon. One and one.

### Stand-ins for tests: the names you’ll hear

{{picture 28-033-0 | Stand-ins for tests: the names you’ll hear. Name What it is In this chapter; Fake a simple working version (in memory) InMemoryTaskRepository; Stub returns fixed answers SignedInUser: always user 1; (not used; libraries like Moq, Mock also checks how it was called NSubstitute); Fake clock time you control FakeTimeProvider}}

Stand-ins for real dependencies have names, and you’ll hear them in every team. A fake: a simple, working version, like the in-memory repository. A stub: returns fixed answers, like `SignedInUser`, always user one. A mock: also records how it was called, so the test can check, for example, that Save was called once. Libraries like Moq and NSubstitute create them. We didn’t need one. And the fake clock. All of them work because TaskFlow depends on interfaces and abstractions, not on concrete classes.

## Running the tests {: data-t="1449" }

### dotnet test --list-tests

{{picture 28-034-0 | dotnet test --list-tests. Text in a terminal window. The text of the lesson describes it.}}

Dotnet test, `--list` tests, shows every test it found, without running them. Here are the unit tests. Notice each theory appears once per Inline Data line, with its values in parentheses: priority High, priority Medium, and so on. 24 unit tests in all, including the Is `DueSoon` tests you’ll write test-first in a moment.

{{picture 28-035-0 | dotnet test --list-tests. Text in a terminal window. The text of the lesson describes it.}}

The rest of the list: the Task Input theories, and the Task Item facts. Every name is a sentence about one rule.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-036-0 | Question: Where does the exit code of dotnet test matter? A) Nowhere. B) In scripts and CI: 0 means all passed, anything else means failure. C) Only on Windows. D) It's the number of tests.}}

A checkpoint. Where does dotnet test’s exit code matter?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-036-2 | Question: Where does the exit code of dotnet test matter? A) Nowhere. B) In scripts and CI: O means all passed, anything else means failure. C) Only on Windows. D) It's the number of tests. Note: CI servers and git bisect run both rely on it.}}

B. In scripts and in CI: zero means everything passed, anything else means something failed. You’ll see two tools rely on it: GitHub Actions, and git bisect.

</details>

### dotnet test

{{picture 28-037-0 | dotnet test. Real output - SDK 10.0.114 in ch28/code (the solution); $ dotnet test; Failed! - Failed: 2, Passed: 5, Skipped: 0, Total: 7, Duration: 383 ms - TaskFlow.Tests.dll (net10.0)}}

And dotnet test, in the folder with the solution, builds both projects, and runs everything. One line of summary: Passed. Failed zero, passed 30, skipped zero, total 30, and the duration. Green. That’s the line you want to see, and it’s the line you’ll check after every change from now on. 30 includes the integration tests, which you’ll meet soon. In Visual Studio, the Test Explorer window shows the same tests in a tree, with green ticks and red crosses. In VS Code, the C# Dev Kit extension adds a Testing view. Both run the same tests as the command.

### What dotnet test does

{{picture 28-038-0 | What dotnet test does. Build Discover Run Report; TaskFlow + TaskFlow.Tests find [Fact] and [Theory] each test, in parallel by class summary + exit code}}

What happens when you type dotnet test? Four steps. Build: both projects, the app and the tests. Discover: find every method marked Fact or Theory. Run them. xUnit runs test classes in parallel by default, which is one more reason tests must not share state. And report: the summary line, and an exit code: zero if everything passed. That exit code will matter a lot in the case study.

### The unit tests, with their times

{{picture 28-039-0 | The unit tests, with their times. Text in a terminal window. The text of the lesson describes it.}}

With normal verbosity, every test is listed, with its time. Look at the numbers: most unit tests take under a millisecond, shown as less than one ms. The `AccountServiceTests` take longer, because each one creates a database and runs the migrations, and hashing passwords is slow on purpose, as you learned in Chapter 25.

{{picture 28-040-0 | The unit tests, with their times. Real output - .NET SDK 10.0.114 - dotnet test --logger "console;verbosity=normal" (unit tests); $ # (2/2); Passed TaskFlow. "Medium") [2 ms]; Passed TaskFlow.Tests.Unit.TaskInputTests.Priority_KnownValues_AreAccepted(priority: "Low") [< 1 ms]; Passed TaskFlow. Tests.Unit.TaskInputTests.Priority_KnownValues_AreAccepted(priority: "High") [< 1 ms]; Passed Tests.Unit.TaskInputTests.Title_81Characters_IsRejectedWithTheFriendlyMessage [1 ms]; Passed Tests.Unit.TaskInputTests.Priority_Urgent_IsRejected [< 1 ms] … The picture shows more.}}

The second half of the list: the same pattern. Milliseconds for pure logic, longer wherever a database is created. 24 unit tests and 6 integration tests: a small version of the testing pyramid. Many fast tests at the bottom, fewer slow ones above them.

### Useful dotnet test options (all used in this chapter)

{{picture 28-041-0 | Useful dotnet test options (all used in this chapter). Option Does; --list-tests; --filter; --logger "console;verbosity=normal"; --no-build --no-restore; --collect:"XPlat Code Coverage"; list tests without running them; run only matching tests; show every test, and the app's log; skip steps already done; measure which lines ran}}

A few options for dotnet test, all of which you’ll see in this chapter. List tests: see what exists, without running anything. Filter: run only tests whose full name contains some text. Perfect while working on one feature, and for git bisect. Logger with normal verbosity: every test’s name and time, plus the app’s own log for integration tests. No build and no restore: skip steps already done, as CI does. And collect code coverage, to see which lines the tests ran.
