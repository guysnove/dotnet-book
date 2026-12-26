---
chapter: 28
lesson: 3
---

# Writing the test first

## Test first {: data-t="1691" }

### Red, green, refactor

{{picture 28-042-0 | Red, green, refactor. Red Green Refactor write a test for what you want; it fails write just enough code to pass improve the code; tests stay green}}

So far, we tested code that already existed. Many developers like to work the other way round, at least sometimes: write the test first. It’s called test-driven development. The rhythm has three steps. Red: write a test that describes what you want. Run it. It fails, because the code doesn’t exist yet, or doesn’t work yet. A failing test shows red. Green: write just enough code to make it pass. Refactor: improve the code, its names, its structure, while the tests stay green. Then repeat. Let’s do one real cycle, for a small new method.

### The feature: Taskitem.IsDueSoon

{{picture 28-043-0 | The feature: Taskitem.IsDueSoon. task.IsDueSoon(today, days) True when the task isn't done, and is due between today and today + days, inclusive. Today, this rule is hidden inside a view component.}}

The feature. The menu shows how many tasks are due soon, using a rule hidden inside the `OverdueSummaryViewComponent`, written as a lambda. Rules hidden in a view component are hard to test, and easy to break. So we’ll give Task Item a method, Is `DueSoon`, with today and a number of days. True when the task isn’t done, and its due date is between today and today plus days, both included. Due today counts as soon. Due yesterday doesn’t: that’s overdue. Let’s write that down as tests, before writing the method.

### Red: Unit/IsDueSoonTests.cs

{{code 28/TaskFlow.Tests/Unit/IsDueSoonTests.cs 8-23}}

Here are the tests, written first. A theory with five cases, for a two-day window. Due in zero days, today: true. In one day: true. In two days, the last day of the window: true. In three days: false, just outside. And minus one, yesterday: false. Notice what those cases are: the edges. Today, the last day, the first day outside, the day before. Bugs live at the edges, as you’ll see in about a minute. The test builds a task due in that many days, and asserts that `IsDueSoon`, with `days: 2`, returns the expected value.

{{code 28/TaskFlow.Tests/Unit/IsDueSoonTests.cs 19-34}}

And two facts: a done task is never due soon, and a task with `NoDueDate` is never due soon.

### Boundary values: where bugs live

{{picture 28-046-0 | Boundary values: where bugs live. Title: 3 to 80 characters 2, 3, 80, 81 Due soon: today ... today + 2 -1, 0, 2, 3 days Lockout after 5 failures 4 failures (still open), 5 (locked) Rate limit: 5 per minute the 5th request (allowed), the 6th (429)}}

The tests you just saw follow a technique called boundary value testing: test just inside and just outside each limit. A title from 3 to 80 characters: test two, three, 80 and 81. Due soon, from today to two days ahead: minus one, zero, two and three. Lockout after five failures: four should still be open, five locked. And a rate limit of five: the fifth allowed, the sixth refused. Off-by-one mistakes are among the most common bugs, and they always sit at a boundary.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-047-1 | CHECKPOINT - PAUSE AND THINK. Which pair of test values best checks the rule 'title: 3 to 80 characters'? @ 10and50 © 0 and 1000 © only 40 Just outside and just inside each boundary.}}

A checkpoint. Which values best check the rule: titles from 3 to 80 characters?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-047-0 | CHECKPOINT - PAUSE AND THINK. Which pair of test values best checks the rule 'title: 3 to 80 characters'? @ 10 and50 © 2 and 81 (plus 3 and 80) © 0 and 1000 © only 40}}

{{picture 28-047-2 | CHECKPOINT - PAUSE AND THINK. Which pair of test values best checks the rule 'title: 3 to 80 characters'? © 10and50 © 0 and 1000 © only 40 Just outside and just inside each boundary.}}

B. Two and 81 just outside, plus three and 80 just inside. Values in the middle, like 50 would pass even with an off-by-one mistake.

</details>

### Red, step 1: it doesn’t even compile

{{picture 28-048-0 | Red, step 1: it doesn’t even compile. Real output - .NET SDK 10.0.114 - the tests exist; IsDueSoon doesn't yet $ dotnet build TaskFlow. Tests/Unit/IsDueSoonTests.cs(19,37): error CS1061: 'TaskItem' does not contain a definition for 'IsDueSoon' and no accessible extension method 'IsDueSoon' accepting a first argument of type 'TaskItem' could be found (are you missing a using directive or an assembly reference?) » (3 e…}}

Running it. The first red isn’t even a test failure: the build fails. Error CS1061: `TaskItem` does not contain a definition for `IsDueSoon`. One error for each place the tests call it. That’s expected, and it’s useful: the compiler is now telling us exactly what to write.

### A first version, with a mistake

{{code 28/TaskFlow/Models/TaskItem.cs 32-35}}

So I wrote a first version, the way many people would. Not done, and due after today, and before today plus days. It compiles. It looks reasonable. Look carefully at the two comparison signs, and see if you can spot the problem before we run it.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-050-0 | CHECKPOINT - PAUSE AND THINK. Before running the tests: which of the five InlineData cases will the version with > and < get wrong? A) None rc) 1only @ -1and3 Strict comparisons exclude both ends of the window.}}

A checkpoint, before we run it. Which of the five cases, minus one, zero, one, two and three, will this version get wrong?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Zero and two: both ends of the window. Greater than leaves out today, and less than leaves out the last day. Let’s see if the tests agree.

</details>

### Red, step 2: two failures

{{picture 28-051-0 | Red, step 2: two failures. Real output - .NET SDK 10.0.114 - dotnet test --filter IsDueSoon $ dotnet test --filter 'FullyQualifiedName~IsDueSoon' Failed TaskFlow.Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: 0, expected: True) [215 ms] Error Message: Assert.Equal() Failure: Values differ Expected: True Actual: False Failed TaskFlow.Tests.Unit.IsDueSoonTests. IsDueSoon_TwoDayWindow(dueInDays: 2, expected…}}

Running only these tests, with `--filter`, and part of their full name. Two failures. The first: `IsDueSoon` Two Day Window, `dueInDays` zero, expected true. The error message: `Assert.Equal` failure, values differ. Expected true, actual false. Then the stack trace, ending at the file and line of the assertion. The second: `dueInDays` two, expected true, actual false. And the summary: failed two, passed five. Now read the cases, not the code: today fails, and the last day fails. Both edges. Greater than should have been greater than or equal, and less than should have been less than or equal. Both ends of the window were left out. A classic off-by-one mistake, and the tests caught it before any user did.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-052-0 | CHECKPOINT - PAUSE AND THINK. The buggy version used > and <. Which cases failed? Due today and due on the last day of the A) Only the done task ce window rc) All seven D ) Only due in 3 days}}

A checkpoint, before we fix it. With greater than and less than, which cases failed, and why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-052-2 | CHECKPOINT - PAUSE AND THINK. The buggy version used > and <. Which cases failed? A) Only the done task Cs ) Due today and due on the last day of the window rc) All seven D Only due in 3 days Both edges were excluded: today (>) and today+days (<).}}

B. Due today, and due on the last day. Greater than excluded today, and less than excluded the last day. The middle case, tomorrow, passed, which is why a quick manual test might have said: works for me.

</details>

### Green: the corrected method

{{picture 28-053-0 | Green: the corrected method. TaskFlow/Models/TaskItem.cs public bool IsDueSoon(DateOnly today, int days) return !Done_ && Due toda && Due toda -AddDays(days}}

The fix: greater than or equal to today, and less than or equal to today plus days. And the comment says it plainly: inclusive. Notice the null case needs no special code: if Due is null, comparisons with a nullable date are simply false, which is what the test expects.

### Green

{{picture 28-054-0 | Green. Real output - NET SDK 10.0.114 - dotnet test --filter IsDueSoon $ dotnet test --filter 'FullyQualifiedName~IsDueSoon' Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7, Duration: 1 s - TaskFlow.Tests.d1l (net10.0)}}

And again: passed, seven of seven. Green.

### Tests as a specification

{{picture 28-055-0 | Tests as a specification. Real output - .NET SDK 10.0.114 - dotnet test --list-tests (IsDueSoon) $ dotnet test --list-tests I grep IsDueSoon TaskFlow. Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: ©, expected: True) TaskFlow. Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: 1, expected: True) TaskFlow. Tests.Unit.IsDueSoonTests.IsDueSoon_TwoDayWindow(dueInDays: 2, expected: True) TaskFlow. Te…}}

Here’s a side effect of test-first work: the list of tests reads like a specification. `IsDueSoon`, two-day window: due in zero days, true. One, true. Two, true. Three, false. Minus one, false. A done task: false. No due date: false. Someone who has never seen the code can read exactly what the method promises. And unlike a written specification, this one is checked every time the tests run. If the rule changes, the tests must change with it, and the list stays true.

### Faster feedback: dotnet watch test

{{picture 28-056-0 | Faster feedback: dotnet watch test. dotnet watch test Runs the tests again every time you save a file — useful during red-green-refactor.}}

A small tip for test-first work: dotnet watch test runs the tests again every time you save a file. You write a line, save, and see red or green a few seconds later. One honest note from Chapter 16: in the container I record in, dotnet watch didn’t detect file changes, so I haven’t shown it here. On a normal computer, it works well, and Visual Studio’s Test Explorer has a similar option, to run tests after every build.

### Refactor: the view component uses the tested rule

{{picture 28-057-0 | Refactor: the view component uses the tested rule. TaskFLow/ViewComponents/OverdueSummaryViewComponent.cs S = var today _time.Today(); var open (await _repository.GetAllAsync()) .Where(t !t.Done) .ToList( t_overdue ope ount(t t.IsOverdue(today))}}

Now the refactor. The view component used to calculate the last day, and compare dates in a lambda. Now it calls `IsDueSoon`, with the setting for the number of days. One rule, in one place, with seven tests protecting it. And after the refactor, the whole test suite ran again: 30 passed. That’s the point of refactoring with tests: you can change the shape of the code, confident that the behaviour didn’t change, because something checks it.

### When to write the test first

{{picture 28-058-0 | When to write the test first. A clear rule with clear cases (like IsDueSoon) Fixing a bug: first a test that shows it Less useful: exploring, layouts, quick experiments Either way: every test must be seen failing once}}

Test-first isn’t a religion. Here’s when it helps most. When the rule is clear, and you can list its cases, like `IsDueSoon`. Writing the cases first makes you think about the edges before you code. When fixing a bug: first write a test that fails because of the bug. Then fix it. The test proves the fix, and stops the bug coming back. Less useful when you’re still exploring, or working on layouts and styles, where seeing the page is the real test. Either way, the rule that matters most: see every test fail at least once. Otherwise you don’t know it can.
