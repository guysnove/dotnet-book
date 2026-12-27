---
chapter: 28
lesson: 1
---

# Why test, and how to start

## A motivating example {: data-t="166" }

### A motivating example: “Simplify FindAsync”

> **One line changed. Every page still works. Ben can read Ana’s tasks again.**
>
> Nobody would notice by clicking around. A test would notice in seconds.

Here’s the kind of situation this chapter is about. Weeks after Chapter 25, a colleague tidies up the code. In `FindAsync`, they see `MyTasks`, and think: “That’s a bit complicated. `_db.Tasks` would be simpler.” They change one line, with the commit message “Simplify FindAsync”. Everything still works. Every page loads. Signed in as yourself, you see your own tasks. And Ben can read Ana’s tasks again: the IDOR bug from Chapter 25 is back. Nobody would notice by clicking around, because the bug only shows with two accounts. An automatic test, written once, notices in seconds, every time anyone changes anything. You’ll see exactly that happen in the case study.

### The plan for this chapter

1. **Why test, and how:** kinds of tests, xUnit.
2. **Unit tests:** small pieces, database, clock.
3. **Test first:** red, green, refactor.
4. **Integration tests:** the whole app, in memory.
5. **Debugging, and Git:** reading failures; history.
6. **Case study + CI:** `git bisect` finds the bug.

Here’s the plan. Why we test, the kinds of tests, and the xUnit framework. Unit tests, for small pieces of TaskFlow, including code that uses the database and the clock. Writing a test first, for a new feature: red, green, refactor. Integration tests: the whole app, with real requests, running in memory. Debugging, then Git. And the case study, where Git and a test find a bug together, plus continuous integration: tests that run on every push.

## Why test? {: data-t="264" }

### Testing by hand, and automatic tests

| What to compare | By hand | Automatic |
| --- | --- | --- |
| How | click, type, look | code that checks code, written once |
| Time | minutes per check | 30 checks in about 20 seconds |
| When | easy to skip “just this once” | runs on every change |
| Depends on | remembering every case | nothing: a failure says exactly what broke |

Manual testing finds bugs today. Automatic tests stop them coming back.

First, why automatic tests? Let’s compare them with what we’ve done so far. Testing by hand: click, type, look. Each check takes minutes. It’s easy to skip, just this once, when you’re in a hurry. And it depends on remembering every case, including Ben, the expired token, and the stale version. An automatic test is code that checks code. Written once, it runs forever. You’ll see 30 checks run in about 20 seconds, every time anything changes.

And when one fails, it tells you exactly what broke, and where. Manual testing is still useful: it finds new bugs. Automatic tests stop old bugs from coming back. Those returning bugs have a name: regressions.

### What tests give you

- Confidence to change code
- A safety net against regressions
- Documentation that can’t go out of date
- Faster debugging
- Better design

Why do professional teams spend time writing tests? Five reasons. Confidence to change code. Without tests, every change is a small gamble, so people stop improving code they’re afraid of. A safety net against regressions: bugs that were fixed once, and quietly come back. Documentation that can’t go out of date. A test whose name ends in `DueToday_IsFalse` explains a rule, and if the rule changes without the test, the test fails. Faster debugging: a failing test points at the broken rule, often at the exact line.

And, surprisingly, better design. Code that’s hard to test usually depends on too many things at once. Making it testable, like passing in `today`, or a `TimeProvider`, makes it simpler.

### Quick check

{{ask ch28-q11}}

### Every manual check from earlier chapters, now a test

| Manual check (chapter) | Automatic test |
| --- | --- |
| Ben opens /tasks/1 (25) | `Ben_CannotReadOrDelete_AnasTask` |
| API without sign-in: 401 (26) | `Api_WhenSignedOut_Returns401` |
| POST without token: 400 (26) | `ApiPost_WithoutToken_Returns400` |
| Security headers with curl (27) | `EveryPage_HasTheSecurityHeaders` |
| Lockout after 5 tries, wait 5 min (25) | `FiveWrongPasswords_LockTheAccount…` |
| Rate limit: 429 (27) | `SignIn_SixQuickPosts…` (exercise B) |

Here’s what this chapter really does: it turns careful manual experiments from earlier chapters into tests that run forever. Ben opening Ana’s task, from Chapter 25. The API’s 401 from Chapter 26. The missing token, from Chapter 26. The security headers, checked with curl in Chapter 27. The lockout, which took five real minutes to test by hand, now takes a fraction of a second, thanks to the fake clock. And the rate limit, which you’ll automate yourself in exercise B. Each one took minutes by hand. Together, they now run in about 20 seconds.

### Three kinds of tests

| Kind | Tests… | Speed | TaskFlow example |
| --- | --- | --- | --- |
| Unit | one small piece, alone | milliseconds | `TaskItem.IsOverdue` |
| Integration | pieces working together: HTTP, database | seconds | Ben gets 404 for Ana’s task |
| End-to-end | the real app, through a real browser | slowest | Playwright, as in this book’s captures |

There are three main kinds of tests. Unit tests check one small piece of code, on its own: one method, one class. No web server, often no database. They run in milliseconds. `IsOverdue` is a perfect example. Integration tests check pieces working together: routing, middleware, controllers, the database. They take longer, but they find problems unit tests can’t, like a missing filter in a query. Ben getting 404 is an integration test. End-to-end tests drive the real app through a real browser, clicking and typing. Every screenshot in this book was made that way, with a tool called Playwright. They’re the slowest, and the most fragile. Most teams write many unit tests, fewer integration tests, and only a handful of end-to-end tests. People draw that as a pyramid.

### Quick check

{{ask ch28-q12}}

## Setting up {: data-t="554" }

### Creating the test project

```text
$ dotnet new xunit -n TaskFlow.Tests -o TaskFlow.Tests
$ dotnet new sln -n TaskFlow
$ dotnet sln add TaskFlow/TaskFlow.csproj TaskFlow.Tests/TaskFlow.Tests.csproj
Project `TaskFlow/TaskFlow.csproj` added to the solution.
Project `TaskFlow.Tests/TaskFlow.Tests.csproj` added to the solution.
$ cd TaskFlow.Tests
$ dotnet add reference ../TaskFlow/TaskFlow.csproj
$ dotnet add package Microsoft.AspNetCore.Mvc.Testing --version 10.0.14
$ dotnet add package Microsoft.Extensions.TimeProvider.Testing
Reference `..\TaskFlow\TaskFlow.csproj` added to the project.
```

Setting up takes four commands. `dotnet new xunit` creates a test project, using xUnit, a popular test framework for .NET. `dotnet new sln` creates a solution: in .NET 10, it’s a short XML file with the extension `.slnx`. And `dotnet sln add` puts both projects in it. Then, in the test project: a reference to TaskFlow, so tests can use its classes. The package `Microsoft.AspNetCore.Mvc.Testing`, for integration tests. And `Microsoft.Extensions.TimeProvider.Testing`, which gives us a fake clock. You’ll see both in use.

### How the tests are organised

| Folder / file | Contains | Kind |
| --- | --- | --- |
| TaskFlow.Tests/Unit/TaskItemTests.cs | IsOverdue | unit |
| Unit/TaskInputTests.cs | validation rules | unit |
| Unit/AccountServiceTests.cs | registration, lockout | unit (in-memory DB) |
| Unit/IsDueSoonTests.cs, OverdueSummaryTests.cs | a new rule; the menu summary | unit |
| Integration/… | the app over HTTP | integration |

Here’s how the test project is organised. Mirroring the app’s structure, or at least grouping by kind, makes tests easy to find. `TaskItemTests`: `IsOverdue`. `TaskInputTests`: the validation rules. `AccountServiceTests`: registration and lockout, with an in-memory database. `IsDueSoonTests`, written test-first, and `OverdueSummaryTests`, with a fake repository. And the `Integration` folder: the whole app over HTTP. One test class per thing being tested, and one test method per rule, is a good default.

### xUnit, NUnit, MSTest

| Framework | A test is… | Notes |
| --- | --- | --- |
| xUnit (this book) | `[Fact]`, `[Theory]` | used by the ASP.NET Core team; new class instance per test |
| NUnit | `[Test]`, `[TestCase]` | older, very popular |
| MSTest | `[TestMethod]`, `[DataRow]` | Microsoft’s own; built into Visual Studio |

There are three main test frameworks for .NET. They’re more alike than different. xUnit, which this book uses: `Fact` and `Theory`. A new instance of the test class for every test, which keeps tests independent. NUnit: `Test` and `TestCase`. Older, and very widely used. MSTest: `TestMethod` and `DataRow`, Microsoft’s own. All three work with `dotnet test`, Visual Studio and VS Code. If you join a team, you’ll use whichever it already uses; the ideas transfer directly.

### TaskFlow.Tests.csproj

{{code 28/TaskFlow.Tests/TaskFlow.Tests.csproj 11-21}}

Here’s the resulting project file. `Microsoft.NET.Test.Sdk`, and `xunit.runner.visualstudio`, connect the tests to `dotnet test`, and to the test windows in Visual Studio and VS Code. xUnit itself. Coverlet, which can measure which lines the tests ran. The two packages we added. And the project reference to TaskFlow. One line near the top, `<Using Include="Xunit" />`, means every test file can use xUnit’s attributes and `Assert` without a `using` line.

## Unit tests {: data-t="736" }

### Unit/TaskItemTests.cs: a first test

{{code 28/TaskFlow.Tests/Unit/TaskItemTests.cs 6-21}}

Our first tests, for something you wrote long ago: `IsOverdue`, on `TaskItem`. A test class is an ordinary public class. Each test is a public method, with the `[Fact]` attribute: this is a fact that should always be true. The name describes the case and the expected result: `IsOverdue`, due yesterday and not done, is true. When a test fails, its name is the first thing you read, so make it a sentence. Notice the fixed today: the eighth of November, 2026, written in the test. `IsOverdue` takes `today` as a parameter, a design decision that pays off now: the test never depends on the real date, so it gives the same result tomorrow, and next year.

The body has three parts, called arrange, act, assert. Arrange: build what the test needs, a task due yesterday. Act: do the one thing being tested. Assert: check the result, with `Assert.True`. If it’s false, the test fails, with a message.

{{code 28/TaskFlow.Tests/Unit/TaskItemTests.cs 24-39}}

Then three more facts, each one line: due today is not overdue yet; a done task is never overdue; and a task with no due date is never overdue. Small, separate tests, so a failure points to exactly one rule.

[Write it here and check it](practice.md#first-tests){ .btn }

### Assert: the most useful methods

| Method | Passes when… | Used for |
| --- | --- | --- |
| `Assert.True(x)` / `False(x)` | x is true / false | IsOverdue |
| `Assert.Equal(expected, actual)` | the two are equal | status codes, counts |
| `Assert.Null` / `NotNull` | the value is (not) null | duplicate email → null |
| `Assert.Contains` / `DoesNotContain` | a list or text contains it | error messages |
| `Assert.Empty` / `All` | a list is empty / every item passes | valid input; 5 × 400 |

`Assert` has many methods. These are the ones you’ll use most, all used in this chapter. `True` and `False`, for conditions. `Equal`: expected first, then actual. The order matters, because the failure message says: expected this, actual that. Swap them, and the message lies. `Null` and `NotNull`. `Contains`, and `DoesNotContain`, for lists and text. And `Empty`, and `All`, which checks every item in a list.

### Quick check

{{ask ch28-q13}}

### Unit/TaskInputTests.cs: [Theory] and validation

{{code 28/TaskFlow.Tests/Unit/TaskInputTests.cs 8-23}}

Next, `TaskInput`’s validation rules. A small helper, `Errors`, runs the same validation ASP.NET Core runs, with `Validator.TryValidateObject`, and returns the error messages. And a new attribute: `[Theory]`. A theory is one test, run several times, with different data. Each `[InlineData]` line is one run: the title, and whether it should be valid. “ab”: not valid. “abc”: valid, the shortest allowed. A long sentence: valid. Three cases, one method.

{{code 28/TaskFlow.Tests/Unit/TaskInputTests.cs 31-47}}

81 characters: rejected, and `Assert.Contains` checks for the exact friendly message, so nobody can accidentally lose it. And priorities: High, Medium and Low accepted, Urgent rejected with its message. These tests protect the rules the form, the API, and the OpenAPI document all depend on.

### Quick check

{{ask ch28-q14}}

### Naming tests: method, situation, expected result

| Name | Reads as |
| --- | --- |
| `IsOverdue_DueToday_IsFalse` | IsOverdue, when due today, is false |
| `Title_81Characters_IsRejectedWithTheFriendlyMessage` | a title of 81 characters is rejected, with the message |
| `FirstUser_IsAdmin_SecondIsNot` | the first user is admin, the second is not |
| `Test1`, `TestTitle` | nothing at all |

Test names matter more than most names, because you read them when something is broken. A popular pattern has three parts. What’s being tested, the situation, and the expected result, separated by underscores. In `IsOverdue_DueToday_IsFalse`, for example, you can read all three. Long names are fine. This one tells you the rule, without opening the file. And names like `Test1` tell you nothing when they fail. If you can’t name a test, you probably don’t know what it checks yet.
