---
chapter: 28
---

# Practice for chapter 28

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

In this chapter you write tests, and the page checks your tests. It runs them with the right code, and with copies that have a mistake. Good tests accept the first, and refuse the others. Each box has a tiny copy of xUnit. `Tests.Run()` works like `dotnet test`. Git, the debugger and the integration tests still need your own computer.

All results were produced on Sunday 08 November 2026 with .NET SDK 10.0.114 and git version 2.43.0.

## Guided exercise 1 — run the tests, break one on purpose
1. In `code/28`: `dotnet test` → `Passed!  - Failed:     0, Passed:    30, Skipped:     0, Total:    30, Duration: 15 s - TaskFlow.Tests.dll (net10.0)`
2. In `TaskFlow.Tests`: `dotnet test --list-tests` — each [Theory] case is listed separately.
3. In `TaskItem.IsOverdue`, change `Due < today` to `Due <= today`; run `dotnet test`. Predict first: `IsOverdue_DueToday_IsFalse` should fail.
4. Read the failure (name, Expected/Actual, file:line), undo the change, run again: green.

{{exercise first-tests}}

{{exercise boundary-tests}}

{{exercise red-to-green}}

## Guided exercise 2 — Git from zero
1. Copy `code/28` to a new folder; `dotnet build`; `git init -b main` (set `git config user.name` / `user.email` if asked).
2. `dotnet new gitignore`, then add these lines at the end (the template does NOT ignore SQLite files — we checked):
```
*.db
*.db-shm
*.db-wal
```
3. `git add .` → `git commit -m "First commit"` → `git log --oneline`.
4. Change a file; `git diff`; `git commit -am "…why…"`.

## Guided exercise 3 — bisect a bug yourself
1. Make 3 harmless commits. 2. Commit the bug: in `EfTaskRepository.FindAsync`, `MyTasks()` → `_db.Tasks`. 3. Two more harmless commits; `dotnet test` fails.
4. `git bisect start HEAD <first-id>` then `git bisect run dotnet test --filter "FullyQualifiedName~Ben_CannotReadOrDelete_AnasTask"`.
5. `git bisect reset`; `git revert --no-edit <bad-id>`; `dotnet test` → green.

## Debugger walk-through (Visual Studio or VS Code with C# Dev Kit)
1. Break `FindAsync` as above; run the tests: `Ben_CannotReadOrDelete_AnasTask` fails.
2. Set a breakpoint (F9) on the first line of `GetById` in `Api/TasksApiController.cs`.
3. Test Explorer / Testing view → right-click the Ben test → **Debug**. Execution pauses at the breakpoint.
4. Step over (F10) the `FindAsync` line; in **Locals**, `task` is not null for Ben's request.
5. Debug again and step into (F11) `FindAsync`: the query is built without `MyTasks()`. Undo the change.
(The lessons don’t show this part, because the debugger is an interactive window.)

## Independent exercises
- **A.** Unit tests for `TaskDto.From`: copies the project name; no project → null name; `TaskDto` has no `UserId` property.
- **B.** Integration test: six quick POSTs to `/account/signin` → the sixth is 429. Give it its own `TaskFlowFactory` (why?).

Solutions: `code/28/Solutions/TaskDtoTests.cs`, `code/28/Solutions/RateLimitTests.cs`, and the answers at the end of this page.

{{exercise dto-tests}}

## Answers

<details class="answer" markdown="1"><summary>A. TaskDtoTests.cs</summary>

```csharp
using TaskFlow.Api;
using TaskFlow.Models;

namespace TaskFlow.Tests.Unit;

// Independent exercise A (Chapter 28): TaskDto.From copies what clients need, and nothing else.
public class TaskDtoTests
{
    [Fact]
    public void From_CopiesTheProjectName()
    {
        var task = new TaskItem { Id = 7, Title = "Order chairs", Priority = "High", ProjectId = 1,
                                  Project = new Project { Id = 1, Name = "Office move" }, Version = 3 };

        var dto = TaskDto.From(task);

        Assert.Equal(7, dto.Id);
        Assert.Equal("Office move", dto.ProjectName);
        Assert.Equal(3, dto.Version);
    }

    [Fact]
    public void From_TaskWithoutProject_HasNullProjectName()
    {
        var dto = TaskDto.From(new TaskItem { Title = "Plan team lunch" });
        Assert.Null(dto.ProjectName);                       // no crash: task.Project?.Name
    }

    [Fact]
    public void TaskDto_HasNoUserId()
    {
        // A test about what must NOT be there: the owner never leaves the server.
        Assert.Null(typeof(TaskDto).GetProperty("UserId"));
    }
}

```

</details>

<details class="answer" markdown="1"><summary>B. RateLimitTests.cs</summary>

```csharp
using System.Net;

namespace TaskFlow.Tests.Integration;

// Independent exercise B (Chapter 28): the sign-in rate limit, as an automatic test.
// Its own factory (not IClassFixture), so no other test has used up the permits.
public class RateLimitTests
{
    [Fact]
    public async Task SignIn_SixQuickPosts_TheSixthGets429()
    {
        using var factory = new TaskFlowFactory();
        var client = factory.CreateClient();
        var codes = new List<HttpStatusCode>();

        for (int i = 0; i < 6; i++)
        {
            var response = await client.PostAsync("/account/signin",
                new FormUrlEncodedContent(new Dictionary<string, string> { ["Email"] = "x@example.com", ["Password"] = "guess" + i }));
            codes.Add(response.StatusCode);
        }

        // No anti-forgery token: the first five are refused with 400, then the limiter answers 429.
        Assert.All(codes.Take(5), code => Assert.Equal(HttpStatusCode.BadRequest, code));
        Assert.Equal(HttpStatusCode.TooManyRequests, codes[5]);
    }
}

```
Why its own factory: the sign-in limit counts per IP address, and all test requests share one; with the shared fixture, other tests' registrations use permits and the result depends on test order.

Tested (both files added to a copy of TaskFlow.Tests):
```
Passed TaskFlow.Tests.Unit.TaskDtoTests.TaskDto_HasNoUserId [25 ms]
Passed TaskFlow.Tests.Unit.TaskDtoTests.From_TaskWithoutProject_HasNullProjectName [18 ms]
Passed TaskFlow.Tests.Unit.TaskDtoTests.From_CopiesTheProjectName [24 ms]
Passed TaskFlow.Tests.Integration.RateLimitTests.SignIn_SixQuickPosts_TheSixthGets429 [14 s]
Total tests: 4
Passed: 4
```

Whole suite with the solutions: `Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 27 s - TaskFlow.Tests.dll (net10.0)`

</details>

<details class="answer" markdown="1"><summary>Reference: the chapter's real outputs</summary>

#### Test-first replay
```
Tests.IsDueSoon_TwoDayWindow(dueInDays: 0, expected: True) [215 ms]
  Error Message:
   Assert.Equal() Failure: Values differ
Expected: True
Actual:   False
  Stack Trace:
     at TaskFlow.Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(Int32 dueInDays, Boolean expected) in tdd/TaskFlow.Tests/Unit/IsDueSoonTests.cs:line 19
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFlags invokeAttr)
  Failed TaskFlow.Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: 2, expected: True) [< 1 ms]
  Error Message:
   Assert.Equal() Failure: Values differ
Expected: True
Actual:   False
  Stack Trace:
     at TaskFlow.Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(Int32 dueInDays, Boolean expected) in tdd/TaskFlow.Tests/Unit/IsDueSoonTests.cs:line 19
   at InvokeStub_IsDueSoonTests.IsDueSoon_TwoDayWindow(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)

Failed!  - Failed:     2, Passed:     5, Skipped:     0, Total:     7, Duration: 383 ms - TaskFlow.Tests.dll (net10.0)
[xUnit.net 00:00:03.40]     TaskFlow.Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: 0, expected: True) [FAIL]
[xUnit.net 00:00:03.50]     TaskFlow.Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: 2, expected: True) [FAIL]
```

#### git bisect
```
## bad: [a1df27baa9e2797ef02adf7e07bec993938ee5a3] Describe quick.js
## good: [68df373c235b54926af0d4334f15f9019a7a2e54] TaskFlow with tests
git bisect start 'HEAD' '68df373'
## good: [9e9aaf5c5df2c0be54918f2d0f8a5033c95d34f7] Clarify a comment in TasksController
git bisect good 9e9aaf5c5df2c0be54918f2d0f8a5033c95d34f7
## bad: [d9f1dace207cdcee0333c2a7d036a60de9f25a3c] Footer: add the year
git bisect bad d9f1dace207cdcee0333c2a7d036a60de9f25a3c
## bad: [239202288364dda76cfade067e7cd3b97217662e] Simplify FindAsync
git bisect bad 239202288364dda76cfade067e7cd3b97217662e
## first bad commit: [239202288364dda76cfade067e7cd3b97217662e] Simplify FindAsync
```

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/28).
