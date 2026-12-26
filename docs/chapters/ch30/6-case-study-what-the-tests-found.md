---
chapter: 30
lesson: 6
---

# Case study: what the tests found

### Case study: the acceptance criteria, as code

{{picture 30-118-0 | Case study: the acceptance criteria, as code. Seven integration tests: one or more for each acceptance criterion. They found three real problems in code that had compiled, run and looked fine in the browser.}}

Now the case study. The pages worked when I clicked through them, and the API answered correctly. Time for step six: integration tests. Seven of them, at least one for each acceptance criterion, using the whole app in memory, with real HTTP requests, exactly as in Chapter 28. And here’s the honest part. They found three real problems, in code that compiled, ran, and looked fine in the browser. None of them were planted. Let’s see the tests, then the failures, one at a time, the way you’d investigate them yourself.

### A helper: a user, with one task

{{code 30/TaskFlow.Tests/Integration/StepsTests.cs 20-34}}

First, a helper, because every test needs the same start: a new user, signed in, with one task. `UserWithTaskAsync` registers through the real form, reads the anti-forgery token from the quick list page, and creates a task through the API. Each user gets a unique email, with a `NewGuid` inside, so tests never collide, even when they share one app and one database. And it returns three things at once, in a tuple: the browser, its token, and the new task’s id. A tuple, written in round brackets, is a quick way to return several values without writing a class.

### Criterion 6, as a test

{{code 30/TaskFlow.Tests/Integration/StepsTests.cs 102-117}}

Here’s criterion six as code: nobody else can see, tick or remove my steps. Ana gets a task with one step. Ben gets his own task. Through the API, Ben reading Ana’s steps, and ticking her step, must both get 404. Through the pages, Ben uses a valid token, from his own task’s page, with Ana’s ids in the address: 404. And a sneakier attempt: his own task’s id, with Ana’s step id. Also 404 because the step must belong to the task in the address.

{{code 30/TaskFlow.Tests/Integration/StepsTests.cs 107-122}}

And finally, the most important check: Ana’s step is still not done. A 404 that still changed the data would be the worst bug of all.

### Criterion 1: invalid text shows the message

{{code 30/TaskFlow.Tests/Integration/StepsTests.cs 74-84}}

And one more, for criterion one: an empty step, posted through the form, must show the task’s page again, 200, not a redirect, with the message: please write what the step is. Its last line checks that the page’s own Edit link still works. That line wasn’t in my first version. You’ll see in a moment why I added it.

### The first run

{{picture 30-123-0 | The first run. Real output - .NET SDK 10.0.114 - dotnet test, commit 'Integration tests for the checklist’ $ dotnet test Failed StepsTests.AddStep_EmptyText_ShowsTheMessage [255 ms] Assert.Equal() Failure: Values differ Failed StepsTests.Ben_CannotSeeTickOrRemove_AnasSteps [112 ms] System.Net.Http.HttpRequestException : Response status code does not indicate success: 302 (Found). Failed StepsTests.TaskList_ShowsStepP…}}

Here’s the first run of the full suite, with the new tests. Three failed, 37 passed. All 30 old tests still pass: good, the feature broke nothing that was already there. The failures look different from each other. Add step, empty text: expected 200, got something else. And two tests that never reached their checks: response status code does not indicate success, 302 found. The rule for investigating: one problem at a time, starting with the strangest. And a 302 in a test that only reads a page is strange.

### One problem at a time

{{picture 30-124-0 | One problem at a time. Three failures don't mean three bugs — or one. Investigate one, fix it, run everything again. Fixing several things at once makes it impossible to know which change fixed what.}}

Before investigating, a rule that saves hours. Three failures don’t mean three bugs. They might be one bug with three symptoms, or three different bugs. You can’t tell yet. So: pick one, find its cause, fix it, commit, and run everything again. Then look at what’s left. Fixing several things at once makes it impossible to know which change fixed what, or which one broke something else. As you’ll see, two of the failures shared one cause, and fixing the third revealed another problem underneath it.

### Problem 1: why a 302?

{{picture 30-125-0 | Problem 1: why a 302?. clue: the 302 comes from TokenFromAsync clue: other tests passed GET /tasks/quick answered 302: a redirect Most other tests in the class registered to the sign-in page. So the user wasn't users without trouble. So registering works signed in. — but not every time. Cause: Chapter 27's rate limit So: the limit works! 'signin': 5 per minute per IP address. All The app was right. The tests behaved …}}

Problem one: why a 302? First clue: the stack trace shows the 302 came from `TokenFromAsync`, reading the quick list page. A 302 there is a redirect to the sign-in page. So the user wasn’t signed in, even though the helper had just registered them. Second clue: most of the other tests in the same class registered their users without any trouble. So registering works, just not every time. What changes from one registration to the next?

And that’s the cause: Chapter 27’s rate limit. Registering is limited to five per minute, per IP address. Every test user comes from the same address, and the new test class registers eight users in a few seconds. The sixth registration was refused with 429 too many requests, so that user never signed in. So the app was right! The limit works exactly as designed. The tests behaved like an attacker: many registrations, from one address, in seconds. Chapter 28’s 30 tests only registered a handful of users per class, so they never hit it.

### Checking the theory

{{picture 30-126-0 | Checking the theory. Real output - .NET SDK 10.0.114 - a temporary probe test, Chapter 29's TaskFlow, one test factory $ # register 8 users through the real form, one after another: the status of each POST registration 1: 302 registration 2: 302 registration 3: 302 registration 4: 302 registration 5: 302 registration 6: 429 registration 7: 429 registration 8: 429}}

{{picture 30-126-1 | CHECKPOINT - PAUSE AND THINK. The tests hit the sign-in rate limit. Which fix keeps the tests honest? A) Remove the rate limiter rB Turn rate limiting off when testing Make the limit a setting, and raise it in the oe test factory D ) Run fewer tests}}

A theory is only a theory until you check it. So I wrote a small, temporary test, against Chapter 29’s TaskFlow: register eight users through the real form, one after another, and record each answer. Registrations one to five: 302 the redirect after success. Six, seven and eight: 429. Theory confirmed, with evidence. Then I deleted the probe: its job was done.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-127-0 | CHECKPOINT - PAUSE AND THINK. The tests hit the sign-in rate limit. Which fix keeps the tests honest? A) Remove the rate limiter rB Turn rate limiting off when testing Make the limit a setting, and raise it in the °o D Run fewer tests test factory The app keeps its real behaviour; the test setup says what it changes, and why.}}

A checkpoint. The tests hit the sign-in rate limit. Which fix keeps the tests honest?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. Make the limit a setting, and raise it in the test factory, with a comment. The rate limiter still runs in every test, with the same code as production. Only one number differs, on purpose, and in writing.

{{code 30/TaskFlow/Program.cs 66-74}}

How to fix it? Not by removing the limit, and not by switching rate limiting off in tests, which would mean the tests no longer test the real app. Instead, the number becomes a setting. `Configuration.GetValue`, with the key `RateLimits:SignInPerMinute`, and a default of five. Production, with no setting, keeps exactly the same limit as before. And the policy uses that number.

</details>

### ...and the tests raise it

{{code 30/TaskFlow.Tests/Integration/TaskFlowFactory.cs 12-19}}

In the test factory, one more `UseSetting`: a thousand per minute, with a comment that explains why. A future reader, maybe you in a year, needs that reason, or they’ll think the limit was switched off by mistake. And Chapter 28’s practice exercise, a test that checks the limit really answers 429 still makes sense: it would set its own, smaller number.

### Run 2: one failure left

{{picture 30-130-0 | Run 2: one failure left. Real output - .NET SDK 10.0.114 - dotnet test, commit 'Sign-in limit from settings; the tests raise it’ $ dotnet test Failed StepsTests.AddStep_EmptyText_ShowsTheMessage [596 ms] Assert.Equal() Failure: Values differ Failed! - Failed: 1, Passed: 39, Skipped: 0, Total: 40, Duration: 13 s - TaskFlow.Tests.dll (net10.0)}}

Committed, and run again. 39 pass. One failure left: add step, empty text. Expected 200, and the actual value was internal server error: 500. The page crashed. A 500 in a test is often easier to understand than in a browser, if you look at the server’s log. The test output hides it by default; asking for detailed output shows it.

### Problem 2: the server’s own words

{{picture 30-131-0 | Problem 2: the server’s own words. Real output - .NET SDK 10.0.114 - dotnet test --filter AddStep_EmptyText --logger 'console;verbosity=detailed' $ # the exception, from the app's log inside the test System. InvaLidOperationException: The partial view '_Steps' was not found. The following locations were searched: /Views/Steps/_Steps.cshtml /Views/Shared/_Steps.cshtml at Microsoft.AspNetCore.Mvc.TagHelpers.PartialTagH…}}

Here’s the exception: the partial `view_Steps` was not found. And the list of places that were searched: `Views/Steps`, and `Views/Shared`. `Views/Steps`? The partial lives in `Views/Tasks`. Here’s what happened. When a view asks for a partial by its short name, ASP.NET Core looks in the folder of the current controller, then in Shared. Normally, the Details view is shown by Tasks Controller, so the current folder is Tasks, and it’s found. But the add action, in Steps Controller, shows the same view when the input is invalid.

Now the current controller is Steps, and the search starts in the wrong folder. In the browser, I’d only ever tried valid steps, so I never saw it. The test tried the empty one. That’s the value of writing a test for every criterion, including the unhappy paths.

### How to read a failing test

{{picture 30-132-0 | How to read a failing test. The name: which behaviour broke Expected and Actual: the gap The stack trace: where in the test The server's log: why}}

This is a good moment for a general skill: reading a failing test. There are four parts, and beginners often read only the first. The test’s name: which behaviour broke. Good names, like add step, empty text, shows the message, tell you before you read any code. Expected and actual: the gap between what should happen and what did. 200 expected, 500 actual: the server crashed. The stack trace, read from the top: which line of the test failed. Not where the bug is, just where it was noticed.

And the server’s log, the most useful part, which the test output hides by default. Dash dash logger, console, verbosity detailed, shows it.

### The fix: full paths

{{picture 30-133-0 | The fix: full paths. TaskFlow/Views/Tasks/Details.cshtml <partial name='~/Views/Tasks/_Steps.cshtml' model='Model' />}}

The fix: give the partial’s full path, starting with tilde slash, the root of the project. A full path is found the same way, whichever controller is running. The same change went `into_Steps`, `for_Add` Step. And a comment explains why, so nobody shortens it back.

### Problem 3: a page that looked fine

{{picture 30-134-0 | Problem 3: a page that looked fine. Real output - .NET SDK 10.0.114 - dotnet test, commit ‘Details view: full paths for its partial views' $ dotnet test Failed StepsTests.AddStep_EmptyText_ShowsTheMessage [380 ms] Assert.Contains() Failure: Sub-string not found Failed! - Failed: 1, Passed: 39, Skipped: 0, Total: 40, Duration: 13 s - TaskFlow.Tests.dll (net10.0) $ # the page's three Links, when StepsController shows i…}}

The page now appeared, with the message. But before committing, I looked at the page the test received, and noticed something wrong: its links. So I added that last assertion, the one about the Edit link, and ran the tests again. Failure: sub-string not found. The test proves the problem exists. Here are the three links on that page: Edit pointed to `/Steps/Edit/5`. Delete, to `/Steps/Delete/5`. Back to my tasks, to `/Steps`. All three broken.

The same cause as problem two: `asp-action`, without `asp-controller`, means an action of the current controller. When `StepsController` shows the page, that’s Steps. There’s no Edit action there, so the link helper fell back to the conventional route, and produced an address that leads nowhere. I recorded these links with a small temporary test that saved the page, and then deleted it. The permanent proof is the assertion in the real test.

### The fix: links that name their controller

{{picture 30-135-0 | The fix: links that name their controller. TaskFlow/Views/Tasks/Details.cshtml <p> <a asp-controller='Tasks' asp-action='Edit' asp-route- '@Model.Id' class='btn btn-outline-primary .. <a asp-controller='Tasks' asp-action='Delete' asp-route-i @Model.Id' class='btn btn-outLine-danger.. <a_asp-controller='Tasks' asp-action='Index' class='btn_btn-Link btn-sm'>Back to _m tasks</a>}}

The fix: `asp-controller` equals Tasks, on each link. Now the links are correct whichever controller shows the view. The general lesson: a view shown by two controllers must not depend on which one is running. Full paths for partials, and a controller on every link.

### Green: all 40

{{picture 30-136-0 | Green: all 40. Real output - .NET SDK 10.0.114 - dotnet test, commit ‘Details view: links name their controller’ $ dotnet test Passed! - Failed: 0, Passed: 40, Skipped: 0, Total: 40, Duration: 13 s - TaskFlow.Tests.dll (net10.0)}}

And the final run: 40 passed, none failed. 30 old tests, three new unit tests, seven new integration tests. Three problems found, three fixed, and each fix has a test that would fail if the problem ever came back.

### Problem 4: found later, by the practice exercises

{{picture 30-137-0 | Problem 4: found later, by the practice exercises. Testing this chapter's exercise solutions: a 429 — Too Many Requests — for a user who'd made a handful of requests. Every practice test user was called 'Pat'. The API limit was shared by everyone with the same name.}}

{{code 30/TaskFlow.Tests/Integration/RateLimitTests.cs 17-31}}

There’s a fourth problem, and it was found later. After the feature seemed finished, I wrote and tested the solutions for this chapter’s exercises. Their tests failed with 429 `TooManyRequests`, for users who’d only made a handful of requests. The clue: every user in those tests had the same display name, Pat. And Chapter 27’s API rate limit used `User.Identity.Name` as its partition key: the bucket each request is counted in. In TaskFlow, the name claim holds the display name.

So every user called Pat shared one bucket of 20 requests. On a real site, two people called Maria could block each other. This bug had been there since Chapter 27, and no test had noticed.

### Red, the fix, green

{{picture 30-138-0 | Red, the fix, green. Real output - .NET SDK 10.0.114 - in the repository $ dotnet test # with the new test, before the fix Failed RateLimitTests.TwoUsersWithTheSameName_HaveSeparateApiLimits [8 s] Assert.Equal() Failure: Values differ Failed! - Failed: 1, Passed: 40, Skipped: 0, Total: 41, Duration: 14 s - TaskFlow.Tests.dll (net10.0) Expected: OK Actual: TooManyRequests}}

Before fixing a bug, write a test that shows it. Two users, both called Sam, with different emails. The first Sam makes 25 requests, and must get at least 1429: his limit works. And the other Sam, a different person, must still get 200.

{{picture 30-139-0 | Red, the fix, green. Real output - .NET SDK 10.0.114 - in the repository $ dotnet test Passed! - Failed: 0, Passed: 41, Skipped: 0, Total: 41, Duration: 15 s - TaskFlow.Tests.dll (net10.0)}}

Red: the new test fails. The second Sam got `TooManyRequests`, without making a single request before.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-140-0 | CHECKPOINT - PAUSE AND THINK. Why write the 'two Sams' test before fixing the partition key? To see it fail: proof that it really detects A) Tests must come first by law cs ] the bug, and a guard against its return rc) Fixing first is impossible D To make the build slower}}

The fix, as a diff: the partition key becomes the user’s id, from the name identifier claim. Every user has a different id, by definition. A comment says why, so nobody changes it back to the name.

{{picture 30-141-0 | CHECKPOINT - PAUSE AND THINK. Why write the 'two Sams' test before fixing the partition key? To see it fail: proof that it really detects A) Tests must come first by law Oo the bug, and a guard against its return rc) Fixing first is impossible D To make the build slower A regression test you've seen fail is one you can trust.}}

And green: 41 tests. I added that fix to the branch as a tenth commit, before merging, as you’ll see in the history. The lesson: choose identifiers that are really unique. A display name is for people to read, not for code to tell people apart.

A checkpoint. Why write the two Sams test before fixing the bug?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. To see it fail. A failing test proves it really detects the bug. After the fix, it turns green, and stays in the suite as a regression test: if anyone ever partitions by name again, it fails at once.

</details>

### Every criterion has a test

{{picture 30-143-0 | Every criterion has a test. 1 -add a step, 1to 120 characters AddStep_ThroughTheForm..., AddStep_EmptyText..., ApiAddStep_EmptyText_Returns400 2 tick and untick TaskList_ShowsStepProgress (ticks one step) remove a step the API delete, by hand (an exercise: write its test!) progress on the list TaskList_ShowsStepProgress, StepProgressTests (3) the API every test above uses it only my steps Ben_CannotSeeTickOrRemove_An…}}

Let’s check our work against the plan: every acceptance criterion, and the tests that prove it. Criterion one: three tests, for the form, the empty form, and the API. Two: the task list test ticks a step, and checks the count. Three, removing a step: honestly, only checked by hand, through the API. There’s no automated test for it. That’s a gap, and it’s one of your exercises. Four: the integration test and the three unit tests. Five: the API is used by almost every test. Six: the Ben test. Seven: the cascade test, which looks in the database itself. A table like this is how you find gaps before your users do.

### What the tests don’t cover

{{picture 30-144-0 | What the tests don’t cover. How it looks: the tests read HTML, not pixels Real browsers: no JavaScript or CSS runs in the tests Production settings: the tests use Development Many users at once: no load testing Removing a step: criterion 3 has no test yet}}

41 passing tests can create false confidence. Here’s what they don’t cover. How it looks. The tests read HTML, not pixels. A broken style sheet would pass every test. Screenshots, and a person, check that. Real browsers. No CSS or JavaScript runs in these tests. End-to-end tests with Playwright would. Production settings. The factory runs in Development; the deployment checks covered Production. Many users at once. No load testing here. And criterion three, as we just saw. Knowing what isn’t tested is as important as knowing what is.

### A debugging toolkit: symptom > first check

{{picture 30-145-0 | A debugging toolkit: symptom > first check. 302 to /account/signin where you expected a is the user signed in? (here: registration was refused with 429) page 500 Internal Server Error the server's log: the exception's message names the problem 400 with no body on a POST the anti-forgery token: missing, or from another user 404 for something that exists the ownership rule, or the route constraints 429 Too Many Request…}}

Every symptom in this chapter pointed somewhere specific. Here they are as a toolkit you can keep. A 302 to the sign-in page, where you expected a page: is the user really signed in? In the case study, they weren’t, because their registration had been refused. A 500: go straight to the server’s log. The exception’s message usually names the problem. A 400 with no body on a post: the anti-forgery token. A 404 for something that exists: the ownership rule, or a route constraint.

A 429: the rate limit, and, as we learned, what it’s partitioned by. A page without data, and no error at all: a missing Include, or a filter that’s too strict. And a link to a strange address: a shared view that doesn’t name its controller.

### What the case study teaches

{{picture 30-146-0 | What the case study teaches. Problem Found by Lesson 8 registrations in one a new feature can reveal old Rate limit hit by test users class assumptions in tests Partial view not found the unhappy path: an test the error paths, not just the happy empty step one reading the page, then an a view shown by two controllers: say Links to /Steps/... assertion which controller}}

{{picture 30-146-1 | CHECKPOINT - PAUSE AND THINK. A view is shown by two controllers. Which link is safe in it? <a asp-controller='Tasks' A) <a asp-action='Edit'> bs ] asp-action='Edit'> rc) <a href='Edit'> © Allof them}}

Let’s collect the lessons. The rate limit: a new feature can reveal old assumptions, here in the tests themselves. The fix kept the app’s real behaviour, and made the test setup explicit. The missing partial: found only by the unhappy path. Most bugs hide in error paths, because developers click through the happy path. And the broken links: no test failed at first. I found them by reading what the test received. Then I turned that observation into an assertion, so it can never quietly come back.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-147-0 | CHECKPOINT - PAUSE AND THINK. A view is shown by two controllers. Which link is safe in it? <a asp-controller='Tasks' A) <a asp-action='Edit'> 0 asp-action='Edit'> rc) <a href='Edit'> © Allof them Name the controller: asp-action alone means 'an action of the current controller’.}}

A checkpoint. A view is shown by two different controllers. Which link is safe in it?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The one that names the controller. `asp-action` alone means: an action of whichever controller is running. And a hand-written relative link, like C, depends on the current address, which is just as fragile.

</details>

## Would the tests catch it? {: data-t="5781" }

### Testing the tests

{{picture 30-148-0 | Testing the tests. A test you've never seen fail might not test anything. So, on copies of the finished code, I made two classic mistakes on purpose — and ran the tests.}}

One more question before we trust these tests: would they really catch the mistakes that matter most? A test you’ve never seen fail might not test anything at all. It might pass whatever the code does. So, on copies of the finished code, I made two classic mistakes, on purpose this time, and ran the checklist tests against each copy. These two were deliberate. I’m saying so clearly, because everything else in this case study happened by accident.

### Mistake 1: forgetting “mine” in one method

{{picture 30-149-0 | Mistake 1: forgetting “mine” in one method. Real output - .NET SDK 10.0.114 - a copy where ToggleAsync uses _db.Steps instead of MySteps() $ # EfStepRepository.ToggleAsync: _db.Steps.FirstOrDefaultAsync(..) (instead of MySteps()) dotnet test --filter StepsTests Failed StepsTests.Ben_CannotSeeTickOrRemove_AnasSteps [412 ms] Assert.Equal() Failure: Values differ Failed! - Failed: 1, Passed: 6, Skipped: 0, Total: 7, Dur…}}

Mistake one: in `ToggleAsync`, use `_db.Steps`, instead of `MySteps`. One word different. Everything still compiles, every page still works for Ana. It’s exactly the kind of slip Chapter 25’s case study was about. The tests: one failed, Ben cannot see, tick or remove Ana’s steps. Expected not found, actual: OK. Ben’s toggle request succeeded: he really ticked Ana’s step. Without this test, that hole would have gone to production silently.

### Mistake 2: forgetting an Include

{{picture 30-150-0 | Mistake 2: forgetting an Include. Real output - .NET SDK 10.0.114 - a copy without .Include(t > t.Steps) in GetAllAsync $ # EfTaskRepository.GetAllAsync: no .Include(t => t.Steps) dotnet test --filter StepsTests Failed StepsTests.TaskList_ShowsStepProgress [288 ms] Assert.Contains() Failure: Sub-string not found Failed! - Failed: 1, Passed: 6, Skipped: 0, Total: 7, Duration: 10 s - TaskFlow.Tests.dll (net10.0)}}

Mistake two: remove the Include of the steps from `GetAllAsync`. What would you expect? An error? There’s none. Entity Framework doesn’t load related data unless you ask. Each task’s Steps list is simply empty, so Step Progress returns null, and the list shows no progress at all. No exception, no warning, no log message. The feature just quietly doesn’t work. The test, task list shows step progress, caught it: sub-string not found. Silent failures like this one are the best argument for automated tests. You’d only notice by looking very carefully at the right page, with the right data.
