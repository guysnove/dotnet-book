---
chapter: 28
lesson: 1
---

# Why test, and how to start

## A motivating example {: data-t="166" }

### A motivating example: “Simplify FindAsync”

{{picture 28-003-0 | A motivating example: “Simplify FindAsync”. One line changed. Every page still works. Ben can read Ana's tasks again. Nobody would notice by clicking around. A test would notice in seconds.}}

Here’s the kind of situation this chapter is about. Weeks after Chapter 25, a colleague tidies up the code. In `FindAsync`, they see My Tasks, and think: that’s a bit complicated, `_db.Tasks` would be simpler. They change one line, with a commit message: simplify `FindAsync`. Everything still works. Every page loads. Signed in as yourself, you see your own tasks. And Ben can read Ana’s tasks again: the IDOR bug from Chapter 25 is back. Nobody would notice by clicking around, because the bug only shows with two accounts. An automatic test, written once, notices in seconds, every time anyone changes anything. You’ll see exactly that happen in the case study.

### The plan for this chapter

{{picture 28-004-0 | The plan for this chapter. 1. Why test, and how 3. Test first kinds of tests, xUnit red, green, refactor; 6. Case study + CI 5. Debugging, and Git 4. Integration tests git bisect finds the bug reading failures; history the whole app, in memory}}

Here’s the plan. Why we test, the kinds of tests, and the xUnit framework. Unit tests, for small pieces of TaskFlow, including code that uses the database and the clock. Writing a test first, for a new feature: red, green, refactor. Integration tests: the whole app, with real requests, running in memory. Debugging, then Git. And the case study, where Git and a test find a bug together, plus continuous integration: tests that run on every push.

## Why test? {: data-t="264" }

### Testing by hand, and automatic tests

{{picture 28-005-0 | Testing by hand, and automatic tests. By hand Automatic; what we did until now code that checks code; click, type, look written once, run forever; minutes per check 30 checks in about 20 seconds; easy to skip "just this once" runs on every change; depends on remembering every case failure says exactly what broke; Manual testing finds bugs today. Automatic tests stop them coming back.}}

First, why automatic tests? Let’s compare them with what we’ve done so far. Testing by hand: click, type, look. Each check takes minutes. It’s easy to skip, just this once, when you’re in a hurry. And it depends on remembering every case, including Ben, the expired token, and the stale version. An automatic test is code that checks code. Written once, it runs forever. You’ll see 30 checks run in about 20 seconds, every time anything changes.

And when one fails, it tells you exactly what broke, and where. Manual testing is still useful: it finds new bugs. Automatic tests stop old bugs from coming back. Those returning bugs have a name: regressions.

### What tests give you

{{picture 28-006-0 | What tests give you. Confidence to change code; A safety net against regressions; Faster debugging; Documentation that can't go out of date Better design}}

Why do professional teams spend time writing tests? Five reasons. Confidence to change code. Without tests, every change is a small gamble, so people stop improving code they’re afraid of. A safety net against regressions: bugs that were fixed once, and quietly come back. Documentation that can’t go out of date. A test named Due Today Is False explains a rule, and if the rule changes without the test, the test fails. Faster debugging: a failing test points at the broken rule, often at the exact line.

And, surprisingly, better design. Code that’s hard to test usually depends on too many things at once. Making it testable, like passing in today, or a Time Provider, makes it simpler.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-007-0 | Question: A bug that was fixed last month comes back after an unrelated change. What Is it called? A) A feature. B) A regression. C) A merge conflict. D) A race condition.}}

A checkpoint. A bug that was fixed last month comes back after an unrelated change. What’s it called?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-007-2 | Question: A bug that was fixed last month comes back after an unrelated change. What is it called? A) A feature. B) A regression. C) A merge conflict. D) A race condition. Note: Regression tests exist to catch exactly this.}}

B. A regression: the software went backwards. Automatic tests that cover old bugs are called regression tests, and the case study shows one at work.

</details>

### Every manual check from earlier chapters, now a test

{{picture 28-008-0 | Every manual check from earlier chapters, now a test. Manual check (chapter); Ben opens /tasks/1 (25); API without sign-in: 401 (26); POST without token: 400 (26) Security headers with curl (27) Lockout after 5 tries, wait 5 min (25); Rate limit: 429 (27); Automatic test; Ben_CannotReadOrDelete_AnasTask Api_WhenSignedOut_Returns401 ApiPost_WithoutToken_Returns400 EveryPage_HasTheSecurityHeaders FiveWrongPasswords_LockTheAccount... (exercise B)}}

Here’s what this chapter really does: it turns careful manual experiments from earlier chapters into tests that run forever. Ben opening Ana’s task, from Chapter 25. The API’s 401 from Chapter 26. The missing token, from Chapter 26. The security headers, checked with curl in Chapter 27. The lockout, which took five real minutes to test by hand, now takes a fraction of a second, thanks to the fake clock. And the rate limit, which you’ll automate yourself in exercise B. Each one took minutes by hand. Together, they now run in about 20 seconds.

### Three kinds of tests

{{picture 28-009-0 | Three kinds of tests. Kind Tests... Speed TaskFlow example; Unit one small piece, alone milliseconds; pieces working together: Integration HTTP, database; seconds Ben gets 404 for Ana's task; the real app, through a real Playwright, as in this course's; End-to-end browser captures}}

There are three main kinds of tests. Unit tests check one small piece of code, on its own: one method, one class. No web server, often no database. They run in milliseconds. Is Overdue is a perfect example. Integration tests check pieces working together: routing, middleware, controllers, the database. They take longer, but they find problems unit tests can’t, like a missing filter in a query. Ben getting 404 is an integration test. End-to-end tests drive the real app through a real browser, clicking and typing. Every screenshot in this course was made that way, with a tool called Playwright. They’re the slowest, and the most fragile. Most teams write many unit tests, fewer integration tests, and only a handful of end-to-end tests. People draw that as a pyramid.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-010-0 | Question: Which kind of test could catch "Ben can read Ana's task"? A) A unit test of Taskitem. B) An integration test that sends requests as two users. C) A test of the CSS. D) None: it can only be found by hand.}}

A checkpoint. Which kind of test could catch: Ben can read Ana’s task?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-010-2 | Question: Which kind of test could catch "Ben can read Ana's task"? A) A unit test of Taskitem. B) An integration test that sends requests as two users. C) A test of the CSS. D) None: it can only be found by hand. Note: The bug lives in how routing, sign-in, controller and query work together.}}

B. An integration test, sending requests as two users. The bug isn’t in one small piece: it’s in how sign-in, the controller and the query work together. You’ll write exactly that test.

</details>

## Setting up {: data-t="554" }

### Creating the test project

{{picture 28-011-0 | Creating the test project. The commands used for this chapter (run in ch28/code); dotnet new xunit -n TaskFlow.Tests -o TaskFlow.Tests; dotnet new -n TaskFlow; dotnet sln add TaskFlow/TaskFlow.csproj TaskFlow.Tests/TaskFlow.Tests.csproj; Project added to the solution. Project added to the solution. $ cd TaskFlow.Tests; dotnet add reference ../TaskFlow/TaskFlow.csproj; dotnet add package Microsoft.AspNetCore.Mvc.Testing --version 10.0.14; dotnet add package Microsoft.Extensions.TimeProvider.Testing; Reference added to the project.}}

Setting up takes four commands. Dotnet new xunit creates a test project, using xUnit, a popular test framework for .NET. Dotnet new sln creates a solution: in .NET 10 it’s a short XML file with the extension slnx. And dotnet sln add puts both projects in it. Then, in the test project: a reference to TaskFlow, so tests can use its classes. The package `Microsoft.ASP`.NET Core dot `Mvc.Testing`, for integration tests. And `TimeProvider.Testing`, which gives us a fake clock. You’ll see both in use.

### How the tests are organised

{{picture 28-012-0 | How the tests are organised. Folder file Contains; Unit/TaskInputTests.cs validation rules; Unit/AccountServiceTests.cs registration, lockout; a new rule; the menu summar; Integration/... the app over HTTP; Kind; unit; unit; unit (in-memory DB); unit; integration}}

Here’s how the test project is organised. Mirroring the app’s structure, or at least grouping by kind, makes tests easy to find. Task Item Tests: `IsOverdue`. Task Input Tests: the validation rules. Account Service Tests: registration and lockout, with an in-memory database. Is Due Soon Tests, written test-first, and `OverdueSummaryTests`, with a fake repository. And the Integration folder: the whole app over HTTP. One test class per thing being tested, and one test method per rule, is a good default.

### xUnit, NUnit, MSTest

{{picture 28-013-0 | xUnit, NUnit, MSTest. Framework Notes; used by the ASP.NET Core team; new; xUnit (this course) [Theory] class instance per test; NUnit [Test], [TestCase] older, very popular; MSTest [TestMethod], [DataRow] Microsoft's own; built into Visual Studio}}

There are three main test frameworks for .NET. They’re more alike than different. xUnit, which this course uses: Fact and Theory. A new instance of the test class for every test, which keeps tests independent. NUnit: Test and `TestCase`. Older, and very widely used. MSTest: `TestMethod` and `DataRow`, Microsoft’s own. All three work with dotnet test, Visual Studio and VS Code. If you join a team, you’ll use whichever it already uses; the ideas transfer directly.

### TaskFlow.Tests.csproj

{{code 28/TaskFlow.Tests/TaskFlow.Tests.csproj 11-21}}

Here’s the resulting project file. `Microsoft.NET.Test.Sdk`, and `xunit.runner.visualstudio`, connect the tests to dotnet test, and to the test windows in Visual Studio and VS Code. Xunit itself. Coverlet, which can measure which lines the tests ran. The two packages we added. And the project reference to TaskFlow. One line near the top, Using Include Xunit, means every test file can use xUnit’s attributes and Assert without a using line.

## Unit tests {: data-t="736" }

### Unit/TaskItemTests.cs: a first test

{{code 28/TaskFlow.Tests/Unit/TaskItemTests.cs 6-21}}

Our first tests, for something you wrote long ago: `IsOverdue`, on `TaskItem`. A test class is an ordinary public class. Each test is a public method, with the Fact attribute: this is a fact that should always be true. The name describes the case and the expected result: `IsOverdue`, due yesterday and not done, is true. When a test fails, its name is the first thing you read, so make it a sentence. Notice the fixed today: the eighth of November, 2026, written in the test. `IsOverdue` takes today as a parameter, a design decision that pays off now: the test never depends on the real date, so it gives the same result tomorrow, and next year.

The body has three parts, called arrange, act, assert. Arrange: build what the test needs, a task due yesterday. Act: do the one thing being tested. Assert: check the result, with `Assert.True`. If it’s false, the test fails, with a message.

{{code 28/TaskFlow.Tests/Unit/TaskItemTests.cs 24-39}}

Then three more facts, each one line: due today is not overdue yet; a done task is never overdue; and a task with `NoDueDate` is never overdue. Small, separate tests, so a failure points to exactly one rule.

### Assert: the most useful methods

{{picture 28-017-0 | Assert: the most useful methods. Method Passes when... Assert. True(x) False(x) x is true false; Assert.Equal(expected, the two are equal actual) Assert.Null NotNull the value is (not) null; Assert.Contains; a list or text contains it; Assert.Empty All a list is empty every item passes; Used for; status codes, counts; duplicate email > null; error messages; valid input; 5 x 400}}

{{picture 28-017-1 | Question: Why does TaskItemTests use a fixed date instead of DateOnly.FromDateTime(DateTime. Today)? A) It's shorter. B) So the result never depends on when the test runs. C) xUnit can't read the clock. D) Dates are slow.}}

Assert has many methods. These are the ones you’ll use most, all used in this chapter. True and False, for conditions. Equal: expected first, then actual. The order matters, because the failure message says: expected this, actual that. Swap them, and the message lies. Null and `NotNull`. Contains, and `DoesNotContain`, for lists and text. And Empty, and All, which checks every item in a list.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-018-0 | Question: Why does TaskitemTests use a fixed date instead of DateOnly.FromDateTime(DateTime. Today)? A) It's shorter. B) So the result never depends on when the test runs. C) xUnit can't read the clock. D) Dates are slow. Note: A test must give the same answer every time it runs.}}

A checkpoint. Why do the tests use a fixed date instead of the real today?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. So the result never depends on when the test runs. A test that passes on Monday and fails on Saturday is worse than no test: people learn to ignore it.

</details>

### Unit/TaskInputTests.cs: [Theory] and validation

{{code 28/TaskFlow.Tests/Unit/TaskInputTests.cs 8-23}}

Next, `TaskInput`’s validation rules. A small helper, Errors, runs the same validation ASP.NET Core runs, with `Validator.TryValidateObject`, and returns the error messages. And a new attribute: Theory. A theory is one test, run several times, with different data. Each `InlineData` line is one run: the title, and whether it should be valid. Ab: not valid. Abc: valid, the shortest allowed. A long sentence: valid. Three cases, one method.

{{code 28/TaskFlow.Tests/Unit/TaskInputTests.cs 31-47}}

81 characters: rejected, and `Assert.Contains` checks for the exact friendly message, so nobody can accidentally lose it. And priorities: High, Medium and Low accepted, Urgent rejected with its message. These tests protect the rules the form, the API, and the OpenAPI document all depend on.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-021-0 | Question: A [Theory] has 3 [InlineData] lines. How many test results does dotnet test report for it? A) 1. B) 3. C) 0. D) It depends on the assertions. Note: Each InlineData line is a separate run, listed separately.}}

A checkpoint. A theory has three inline data lines. How many test results does dotnet test report for it?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Three. Each line is a separate run, with its values shown in the name, so a failure tells you exactly which case broke.

</details>

### Naming tests: method, situation, expected result

{{picture 28-022-0 | Naming tests: method, situation, expected result. Title_81Characters_IsRejectedWithTheFriendlyMessage; when due today, is false; a title of 81 characters is rejected, with the message; the first user is admin, the second is not; nothing at all}}

Test names matter more than most names, because you read them when something is broken. A popular pattern has three parts. What’s being tested, the situation, and the expected result, separated by underscores. `IsOverdue`, due today, is false. Long names are fine. This one tells you the rule, without opening the file. First user is admin, second is not: a sentence. And names like Test One tell you nothing when they fail. If you can’t name a test, you probably don’t know what it checks yet.
