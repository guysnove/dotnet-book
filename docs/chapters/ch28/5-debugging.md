---
chapter: 28
lesson: 5
---

# Debugging

### Debugging: from “it’s broken” to “here’s why”

> **A failing test is the best bug report there is.**
>
> It says what was expected, what happened, and where. And it can be run again in seconds.

Now, debugging: finding out why something doesn’t work. The hardest part of most bugs isn’t fixing them. It’s finding them. And a failing test is the best possible bug report. It says what was expected, what really happened, and where. And unlike a user’s email, it can be run again in seconds, as often as you like, while you investigate. Here’s a real one, from the case study, before we know its cause.

### Reading a failing test

```text
$ dotnet test
  Failed TaskFlow.Tests.Integration.SiteTests.Ben_CannotReadOrDelete_AnasTask [1 s]
  Error Message:
   Assert.Equal() Failure: Values differ
Expected: NotFound
Actual:   OK
  Stack Trace:
     at TaskFlow.Tests.Integration.SiteTests.Ben_CannotReadOrDelete_AnasTask() in TaskFlow.Tests/Integration/SiteTests.cs:line 70

Failed!  - Failed:     1, Passed:    29, Skipped:     0, Total:    30, Duration: 24 s - TaskFlow.Tests.dll (net10.0)
```

Read it from the top. Which test failed: Ben Cannot Read Or Delete Anas Task. Its name is already a sentence about what’s wrong: Ben could do something he shouldn’t. The error message: `Assert.Equal` failure, values differ. Expected: `NotFound`. Actual: OK. So a request that should have been refused, was answered. The stack trace: the list of methods that were running, innermost first. Its first line is in our own code: `SiteTests.cs`, line 70. And the summary: one failed, 29 passed. Every other rule still holds. Only this one broke.

### Reading a stack trace

| Part | In our failure | Meaning |
| --- | --- | --- |
| Exception / message | Assert.Equal() Failure: Values differ | what went wrong |
| First line | at …SiteTests.Ben_CannotRead…() | where it happened (innermost) |
| in … :line N | SiteTests.cs:line 70 | the file and line |
| --- End of stack trace from previous location --- | async code | an await happened here |

Stack traces look intimidating. Here’s how to read one. The exception type and message: what went wrong. The lines starting with at: the methods that were running. The first one is where it happened. Scan down until you reach your own code; that’s usually where to look. In a file, at a line: available when the program was built in Debug, as tests are. And End of stack trace from previous location: a sign that an await happened. Async code is split into pieces, and the trace stitches them together.

### Quick check

{{ask ch28-q51}}

### Exceptions you’ll meet, and what they usually mean

| Exception | Usually means |
| --- | --- |
| NullReferenceException | you used something that was null: check where it came from |
| InvalidOperationException | the object isn’t in the right state (e.g. a service not registered) |
| DbUpdateException | the database refused a save: a constraint, like UNIQUE |
| FormatException | text that isn’t a valid number or date |
| KeyNotFoundException | a dictionary key that isn’t there |
| Assert…Exception (tests) | a test’s expectation wasn’t met |

Some exceptions appear again and again. Recognising them saves time. Null reference: something was null when you used it. Find where the value came from. Invalid operation: the object isn’t in the right state, like asking for a service that was never registered. `DbUpdateException`: the database refused a save, often a constraint like UNIQUE, as you saw with duplicate emails. Format exception: text that isn’t a valid number or date. Key not found: a dictionary key that isn’t there. And in tests, Assert exceptions: an expectation wasn’t met, with expected and actual in the message.

### Line 70: which request?

{{code 28/TaskFlow.Tests/Integration/SiteTests.cs 68-70}}

Line 70 of the test file: Ben’s GET of Ana’s task. Ana could read it, on the line before, which passed. Ben’s read should have been 404, and was 200. So now we know precisely: reading someone else’s task by id is allowed again. Deleting wasn’t reached, because the test stopped at the first failed assertion. From here, an experienced developer already suspects the query behind Get By Id, which is Find Async. But let’s be methodical, because suspicions are often wrong.

### A method for any bug

1. **Reproduce:** a test that fails, reliably.
2. **Narrow it down:** which request, which line?
3. **Form a hypothesis:** “the query has no owner filter”.
4. **Check it:** logs, debugger, history.
5. **Fix:** the cause, not the symptom.
6. **Keep the test:** the bug can’t come back silently.

Here’s a method that works for almost any bug. One: reproduce it, reliably. A failing test is ideal. If a bug happens only sometimes, finding a way to make it happen every time is half the work. Two: narrow it down. Which request? Which line? We did that with the stack trace. Three: form a hypothesis, a specific guess. Here: Find Async no longer filters by owner. Four: check it, with evidence, not by staring `@code`.

The log, the debugger, or the history of changes. Five: fix the cause, not the symptom. A check in the controller that hides the 404 would be fixing the symptom. And six: keep the test, so this bug can never come back silently. Here, the test already exists; that’s how we found the bug.

### Debugging tips that save hours

- Read the whole error message, slowly.
- Change one thing at a time.
- Explain it out loud (“rubber duck”).
- Check your assumptions with evidence.
- Take a break.

Five habits that save hours. Read the whole error message, slowly. Most messages say exactly what’s wrong; we just skim them. Change one thing at a time, and test after each change. Two changes at once, and you won’t know which one mattered. Explain the problem out loud, even to a rubber duck on your desk. Saying each step often reveals the wrong assumption. Programmers really do this; it’s called rubber duck debugging. Check assumptions with evidence: a log line, a breakpoint, a test. It’s surprising how often the thing you’re sure of is the bug. And take a break. A bug that resists for an hour often becomes obvious after ten minutes away.

### Log lines or the debugger?

| What to compare | Logging (“print debugging”) | The debugger |
| --- | --- | --- |
| How | add a log line, run again | pause and look |
| Where | anywhere, even on a server | only on your own computer, usually |
| What you get | a record that stays | every variable at once, step by step |
| Speed | slow to repeat: edit, run, read | quick, once it’s paused |

Professionals use both. Structured logs are your debugger in production.

Two main ways to look inside running code. Logging: add a log line, run again, read it. It works anywhere, even on a server where no debugger can attach, and it leaves a record. But each question needs an edit and a rerun. The debugger: pause the program, and look at every variable at once, then follow the code step by step. Faster for exploring, but usually only on your own computer. Professionals use both. And in production, after the next chapter, the structured logs from [Chapter 21](../ch21/7-logging-and-background-work.md) will be your only debugger.

### Quick check

{{ask ch28-q52}}

### From “it doesn’t work” to a test

> **“It doesn’t work” → steps, expected, actual, time, trace id.**
>
> A good bug report is half a failing test. Ask for exactly what a test needs.

Not every bug arrives as a failing test. Often it’s an email: it doesn’t work. Turn it into something you can reproduce, by asking for exactly what a test would need: the steps, what they expected, what actually happened, when, and, if the error page shows one, the trace id, which you can find in the logs. Then write a test that fails the same way. Now you’re back in the method: reproduce, narrow, hypothesise, check, fix, and keep the test.

### Evidence: the SQL in the log

```text
# what FindAsync should send (from the passing run)
Executed DbCommand (0ms) [Parameters=[@userId='?' (DbType = Int32), @id='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority",
  "t"."ProjectId", "t"."Title", "t"."UserId", "t"."Version", "p"."Id", "p"."Description",
  "p"."Name", "p"."UserId"
FROM "Tasks" AS "t"
LEFT JOIN "Projects" AS "p" ON "t"."ProjectId" = "p"."Id"
WHERE "t"."UserId" = @userId AND "t"."Id" = @id
LIMIT 1
```

One kind of evidence you already know: the log. When the tests run with normal verbosity, TaskFlow’s log includes every SQL command. Here’s what Find Async sends when it’s correct, from the passing run: `WHERE t.UserId = @userId AND t.Id = @id`. The owner is in the query. If the log from the failing run showed only `WHERE t.Id = @id`, the hypothesis would be confirmed: the owner filter is gone. Logs are often the fastest debugger. And for this particular bug, the case study will use an even better tool: the history of changes.

### The debugger, in five words

| Word | What it does | Key (VS / VS Code) |
| --- | --- | --- |
| Breakpoint | pause the program when it reaches this line | F9 |
| Continue | run until the next breakpoint | F5 |
| Step over | run the current line, stop on the next | F10 |
| Step into | go inside the method called on this line | F11 |
| Locals / Watch / Call stack | see variables’ values, and how you got here | (windows) |

The other great tool is the debugger, built into Visual Studio and VS Code. I haven’t recorded it here, because it’s an interactive window; the materials have a short walk-through you can follow. Here are the five words you need. A breakpoint: click in the margin next to a line, or press F nine. When the program reaches it, it pauses. Continue, F five: run until the next breakpoint. Step over, F ten: run the current line, and stop on the next one. Step into, F 11: go inside the method this line calls.

And the windows: locals and watch show variables’ values; the call stack shows how the program got here. You can debug a test directly: in Test Explorer, right-click a test, and choose Debug. Put a breakpoint in Find Async, debug the failing test, and you’d see Ben’s request arrive, and the query being built without My Tasks.

### A debugger walk-through you can follow (in the materials)

| Step | Do this | Look at |
| --- | --- | --- |
| 1 | Break FindAsync (use `_db.Tasks`) and run the tests | Ben_CannotRead… fails |
| 2 | Set a breakpoint on the first line of GetById in TasksApiController | a red dot in the margin |
| 3 | Test Explorer → right-click the test → Debug | execution pauses at the breakpoint |
| 4 | Step over (F10); look at Locals: id, task | task is not null, for Ben |
| 5 | Step into (F11) FindAsync | the query without MyTasks() |

Since I couldn’t record the debugger, here’s a walk-through to try on your own computer. It’s also in the exercises file. Break `FindAsync` on purpose, the way the case study does, and run the tests: the Ben test fails. Set a breakpoint on the first line of Get By Id, in the API controller. In Test Explorer, right-click the Ben test, and choose Debug. The test runs, and pauses at your breakpoint, in the middle of a real request. Step over the `FindAsync` line, and look at Locals: for Ben’s request, task is not null. That’s the bug, caught in the act. Then debug again, and step into `FindAsync`: you’ll see the query, built without `MyTasks`. Undo the change afterwards.

### When you’re stuck: a checklist

- Can you make it fail every time?
- What changed since it last worked?
- Is it really the code you think is running?
- What does the evidence say: logs, values, SQL?
- Can you make the example smaller?

And when you’re truly stuck, go through this checklist. It’s surprising how often one of these questions is the answer. Can you make it fail every time? If not, look for time, order, or shared data. What changed since it last worked? Git log and git diff answer that, as the case study shows. Is it really the code you think is running? A forgotten rebuild, the wrong project, or the wrong environment, like the Production surprise in the last chapter.

What does the evidence say? Logs, variable values, and the SQL. Not what you expect them to say. Can you make the example smaller? Remove parts until the bug disappears; the last thing you removed is involved.
