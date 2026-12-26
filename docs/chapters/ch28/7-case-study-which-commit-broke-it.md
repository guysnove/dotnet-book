---
chapter: 28
lesson: 7
---

# Case study: which commit broke it?

### Case study: six commits, one bug

{{picture 28-118-0 | Case study: six commits, one bug. "The test fails now. It passed last week. What changed?"; A repository with six commits. Somewhere among them, the IDOR bug came back.}}

Now the case study, the story from the start of the chapter, for real. I made a repository with six commits, as a small team might in a week: a README, a clarified comment, the footer, a description in `quick.js`. And, somewhere among them, the commit called simplify Find Async. At the end of the week, someone runs the tests. One fails. It passed last week. The question every developer has asked many times: what changed? In a real project, that week might have 50 commits, from five people. Let’s see how Git answers it.

### The history, and the failing test

{{picture 28-119-0 | The history, and the failing test. Text in a terminal window. The text of the lesson describes it.}}

The history: six commits, newest at the top. Reading the messages, nothing looks dangerous: simplify sounds like an improvement. And the tests: one failed, 29 passed. It’s the Ben test, the failure you read in the debugging section. We know the first commit was good: the tests passed there. And the newest is bad. One of the five changes in between broke it.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-120-0 | Question: You know commit 1 was good and commit 6 is bad. What does git bisect need from you? A) The bug's line number. B) A way to decide good or bad for any commit — here, a test. C) All commit messages rewritten. D) A new branch.}}

A checkpoint. You know the first commit was good, and the newest is bad. What does git bisect need from you?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-120-2 | Question: You know commit 1 was good and commit 6 is bad. What does git bisect need from you? A) The bug's line number. B) A way to decide good or bad for any commit — here, a test. C) All commit messages rewritten. D) A new branch. Note: That's all: a yes/no question it can ask about any commit.}}

B. A way to decide good or bad for any commit. You can answer by hand, with git bisect good and git bisect bad, or give it a test command, and let it answer by itself.

</details>

### git bisect: halving the search

{{picture 28-121-0 | git bisect: halving the search. Good: the first commit Test the middle one tests passed git checks it out; The first bad commit Good? Search the newer half 1,000 commits: about 10 steps bad? the older half}}

Git has a command for exactly this question: git bisect. Bisect means cut in two. Here’s how it works. You tell it one commit that was good. And one that’s bad. Git checks out the commit in the middle, so you can test it. If that one’s good, the bug came later, so the search continues in the newer half. If it’s bad, in the older half. And it repeats. Every step halves the commits left to search. Until only one is left: the first bad commit. With a thousand commits, that’s only about ten steps.

And the best part: if you give Git a command that answers good or bad, like dotnet test, it does all the steps by itself.

### git bisect run dotnet test

{{picture 28-122-0 | git bisect run dotnet test. Real output - git version 2.43.0 (test output shortened to its summary lines); git bisect start 'HEAD' '68df373'; Bisecting: 2 revisions left to test after this (roughly 1 step); # good: [9e9aaf5c5df2c0be54918f2d0f8a5033c95d34f7] Clarify a comment in TasksController}}

Git bisect start: HEAD, the newest commit, is bad, and 68df373 the first commit, is good. Git immediately checks out a commit in the middle, and says how many are left: roughly one more step.

{{picture 28-123-0 | git bisect run dotnet test. Real output - git version 2.43.0 (test output shortened to its summary lines); $ git bisect run dotnet test --filter "FullyQualifiedName~Ben_CannotReadOrDelete_AnasTask"; running 'test' ''--filter' 'FullyQualifiedName~Ben_CannotReadOrDelete_AnasTask; Failed! - Failed: 2, Passed: 5, Skipped: 0, Total: 7, Duration: 383 ms - TaskFlow.Tests.dll (net10.0); Bisecting: 0 revisions left to test after this (roughly 1 step); running 'dotnet' 'test' 'FullyQualifiedName~Ben_CannotReadOrDelete_AnasTask … The picture shows more.}}

Then git bisect run, with the test command. Dotnet test exits with zero when tests pass, and with another number when they fail, and git bisect uses exactly that: zero means good, and a number from 1 to 127 means bad. There is one special number: 125 means “I can’t test this version, skip it”. I filtered to just the Ben test, so each step is quick. Watch it work. It ran the test on the middle commit: passed, so that commit is good. It jumped to a newer one: failed, bad. Then the one in between: failed.

And the verdict: 2392022 is the first bad commit. Simplify Find Async. 3 test runs, no thinking required, and the answer is exact.

| The command ends with | What git bisect does |
|---|---|
| 0 | Marks the version as good |
| 1 to 127, but not 125 | Marks the version as bad |
| 125 | Skips the version, because it can’t be tested |
| Anything else | Stops the search |

A version that doesn’t compile is not the same as a version with the bug. `dotnet test` fails for both, so git bisect would call both bad. For a history with broken builds, write a small script that builds first, and ends with `exit 125` when the build fails. The exact rules are in [Git’s manual](https://git-scm.com/docs/git-bisect#_bisect_run).

### How many steps does bisect need?

{{picture 28-124-0 | How many steps does bisect need? 5 (this case study) 3 100 7 1,000 10; 1,000,000 20}}

Why is bisect so powerful? Because halving is fast. Five commits: about three steps, as you saw. A hundred commits: seven steps. A thousand: ten. A million: 20. Each step only needs a yes or no, and with git bisect run, a test answers it. That’s why a good test suite and small commits together make bugs so much cheaper to find.

### git show: the guilty change

{{picture 28-125-0 | git show: the guilty change. Real output git show 2392022; $ git bisect reset; git show 2392022; diff --git a/TaskFlow/Services/EfTaskRepository.cs b/TaskFlow/Services/EfTaskRepository.cs; index bd695b2..2364b26 100644; --- a/TaskFlow/Services/EfTaskRepository.cs; b/TaskFlow/Services/EfTaskRepository.cs; @@ -41,7 +41,7 @@ public class EfTaskRepository: ITaskRepository; public Task<TaskItem?> FindAsync(int id); return MyTasks().AsNoTracking(); return MyTasks().AsNoTracking(); .Include(t => t.Project); .FirstOrDefaultAsync(t => t.Id == id)}}

{{picture 28-125-1 | Question: Why didn't the person who made "Simplify FindAsync" notice the bug? A) They didn't run the app. B) The bug only appears with two accounts; testing as yourself, everything works. C) Git hid it. D) The compiler warned them.}}

Git bisect reset returns to where we were. Then git show, with the commit’s id, shows its change. One line in `EfTaskRepository.cs`, in `FindAsync`: minus, `MyTasks`. Plus, `_db.Tasks`. The owner filter, removed, in the name of simplicity. It’s exactly the IDOR bug from Chapter 25, coming back in a perfectly reasonable-looking commit. The person who made it probably tested the app by hand, signed in as themselves, and everything worked.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-126-0 | Question: Why didn't the person who made "Simplify FindAsync" notice the bug? A) They didn't run the app. B) The bug only appears with two accounts; testing as yourself, everything works. C) Git hid it. D) The compiler warned them. Note: Which is exactly why the two-account integration test exists.}}

A checkpoint. Why didn’t the person who made this commit notice the bug?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The bug only appears with two accounts. Testing as yourself, every page works, and every task you open is yours. That’s exactly why the two-account integration test exists: it tests what people forget.

</details>

### git revert, and green again

{{picture 28-127-0 | git revert, and green again. Real output - git version 2.43.0 - .NET SDK 10.0.114; git revert --no-edit 2392022; git log --oneline; [main 86455af] Revert "Simplify FindAsync"; Date: Sun Nov 8 08:59:16 2026 -0500; 1 file changed, 1 insertion(+), 1 deletion(-); 86455af Revert "Simplify FindAsync"; Describe quick.js; Footer: add the year; 2392022 Simplify FindAsync; Clarify a comment in TasksController; Add a README; 68df373 TaskFlow with tests}}

The fix: git revert, with the bad commit’s id. Revert doesn’t delete history. It creates a new commit that undoes that one change: Revert simplify `FindAsync`. The history keeps the full story: the mistake, and its correction. The later commits, the footer and the comment, are untouched.

{{picture 28-128-0 | git revert, and green again. Real output - git version 2.43.0 - .NET SDK 10.0.114; $ dotnet test; Failed! - Failed: 2, Passed: 5, Skipped: 0, Total: 7, Duration: 383 ms - TaskFlow.Tests.dll (net10.0)}}

And the tests: passed, 30 of 30. Green again. A test caught the bug, git bisect found its commit in 3 runs, and git revert removed it, all without anyone guessing.

### git blame: who last changed this line?

{{picture 28-129-0 | git blame: who last changed this line? Text in a terminal window. The text of the lesson describes it.}}

One more Git tool for investigations: git blame. Despite the name, it’s not about blaming people. It shows, for each line of a file, the last commit that changed it. Dash L chooses the lines: here, the three lines of Find Async’s query. At the bad commit: the first line was last changed by commit 2392022, simplify Find Async. The other two lines come from the very first commit; the caret marks the start of history.

And today, after the revert: the first line now comes from the revert commit, and says `MyTasks` again. Blame, log, show, and bisect, together, can answer almost any question about how code got the way it is.

### What the case study teaches

{{picture 28-130-0 | What the case study teaches. Tests turn "it works for me" into proof; The bug only showed with two accounts — the test always uses two; Revert, don't rewrite; new commit undoes the change; history stays honest; Small commits, clear messages; bisect pointed at a one-line change; a 500-line commit would hide it; Run tests before every push; or better: let CI run them automatically}}

Four lessons. Tests turn it works for me into proof. This bug only shows with two accounts. A person testing by hand rarely uses two. The test always does. Small commits, with clear messages. Bisect pointed at a one-line change. If that line had been buried in a 500-line commit, you’d still be searching. Revert, don’t rewrite. A new commit undoes the change, and the history stays honest. And run the tests before every push. Or better, let a server run them automatically, for everyone, every time. That’s next.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-131-0 | Question: Why use git revert instead of deleting the bad commit from history? A) revert is faster. B) It keeps history honest and doesn't rewrite commits others may already have. C) Git can't delete commits. D) It deletes the later commits too.}}

A checkpoint. Why use git revert, rather than deleting the bad commit from history?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-131-2 | Question: Why use git revert instead of deleting the bad commit from history? A) revert is faster. B) It keeps history honest and doesn't rewrite commits others may already have. C) Git can't delete commits. D) It deletes the later commits too. Note: Rewriting shared history causes trouble for everyone who already has it.}}

B. Revert adds a new commit that undoes the change, so the history stays honest, and nothing others already have is rewritten. Rewriting shared history causes real trouble for everyone who pulled it.

</details>

### What tests can’t tell you

{{picture 28-132-0 | What tests can’t tell you. Only what you thought to check; Passing correct, if the test is wrong; Not how it feels to use; Not what happens in production}}

Tests are powerful, but honest about their limits. Tests only check what someone thought to check. No test, no protection: the projects pages have none yet. A passing test with a wrong expectation proves the wrong thing. That’s why you read tests in code review too. They don’t tell you whether the app is pleasant, or clear, to use. People still need to try it. And they don’t tell you what happens on a real server, with real traffic. That’s what logs and monitoring are for, in the next chapter.

{{sim bisect}}

## Continuous integration {: data-t="5148" }

### .github/workflows/ci.yml

{{picture 28-133-0 | .github/workflows/ci.yml. .github/workflows/ci. on: push: branches: [ main ]; pull_request: jobs: test: steps: -_uses: actions/setup-dotnet@v4 # install the .NET SDK; with: dotnet-version: '10.0.x'; - pun: dotnet restore; - pun: dotnet build --no-restore}}

The last step: continuous integration, usually shortened to CI. A server builds and tests your code automatically, every time anyone pushes a commit. On GitHub, the feature is called GitHub Actions, and it’s configured with a YAML file, in a folder called dot `github/workflows`. On: when to run. Every push to main, and every pull request. So a change is tested before it’s merged, not after. Jobs: one job, called test, on a fresh Ubuntu Linux machine that GitHub provides. Steps: check out the code, install the .NET 10 SDK, then the same commands you’d type: restore, build, and test.

If any step fails, the whole run is marked red, and GitHub shows a red cross next to the commit, or on the pull request.

{{picture 28-134-0 | .github/workflows/ci.yml. .github/workflows/ci. push: branches: [ main ]; jobs: test: runs-on: ubuntu-Latest; steps: - uses: actions/checkout@v4 # get the code; - uses: actions/setup-dotnet@v4 # install the .NET SDK; with: dotnet-version: '10.0.x'; - dotnet restore; - pun: dotnet build --no-restore; - run: dotnet test --no-build}}

{{picture 28-134-1 | Question: The workflow says runs-on: ubuntu-latest, but you develop on Windows. Is that a problem? A) Yes, .NET only runs on Windows. B) No: .NET is cross-platform; it even catches OS-specific assumptions. C) Only for tests. D) CI can't run .NET.}}

And a last step from the previous chapter: the check for vulnerable packages, every time. One honest note: this course’s code isn’t hosted on GitHub, so I haven’t run this workflow there. What I could do is run its commands, in the same order, on a fresh copy. That’s next.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-135-0 | Question: The workflow says runs-on: ubuntu-latest, but you develop on Windows. Is that a problem? A) Yes, .NET only runs on Windows. B) No: .NET is cross-platform; it even catches OS-specific assumptions. C) Only for tests. D) CI can't run .NET. Note: Running elsewhere is a feature: it finds things like hard-coded backslashes in paths.}}

A checkpoint. The workflow runs on Ubuntu Linux, but you might develop on Windows. Is that a problem?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. No: .NET is cross-platform, and this whole course was recorded on Linux. Running tests on a different system is even useful: it catches assumptions, like backslashes hard-coded in file paths.

</details>

### The workflow’s commands, run on a fresh copy

{{picture 28-136-0 | The workflow’s commands, run on a fresh copy. Real output - .NET SDK 10.0.114 a fresh copy of ch28/code (no bin, no obj); $ dotnet restore; Determining projects to restore... Restored ci/TaskFlow/TaskFlow.csproj (in 3.52 sec). Restored ci/TaskFlow.Tests/TaskFlow.Tests.csproj (in 3.51 sec). $ dotnet build --no-restore; TaskFlow ->; TaskFlow.Tests -> ci/TaskFlow.Tests/bin/Debug/net10.0/TaskFlow.Tests.dll; Build succeeded. 0 Warning(s); 0 Error(s); Time Elapsed 00:00:27.24}}

Here are the workflow’s four commands, run on a fresh copy, without any bin or obj folders, as a new CI machine would have it. Restore: both projects’ packages. Build, with no restore: zero warnings, zero errors.

{{picture 28-137-0 | The workflow’s commands, run on a fresh copy. Real output - .NET SDK 10.0.114 a fresh copy of ch28/code (no bin, no obj); $ dotnet test --no-build; Failed! - Failed: 2, Passed: 5, Skipped: 0, Total: 7, Duration: 383 ms - TaskFlow.Tests.dll (net10.0); $ dotnet List package --vulnerable --include-transitive; The given project has no vulnerable packages given the current sources. The given project has no vulnerable packages given the current sources.}}

Test, with no build: 30 passed. And the vulnerability check, for both projects: none found. If the simplify Find Async commit had been pushed with this workflow in place, the test step would have failed, on GitHub, within minutes, and the pull request would have shown a red cross, before the change ever reached main.

### CHECKPOINT - PAUSE AND THINK

{{picture 28-138-0 | Question: The CI workflow runs on every pull request. What's the main benefit? A) Faster typing. B) Changes are tested before they reach main, for everyone, automatically. C) It writes the tests. D) It deploys the app.}}

A checkpoint. The workflow runs on every pull request. What’s the main benefit?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 28-138-2 | Question: The CI workflow runs on every pull request. What's the main benefit? A) Faster typing. B) Changes are tested before they reach main, for everyone, automatically. C) lt writes the tests. D) It deploys the app. Note: Nobody has to remember to run the tests.}}

B. Every change is tested before it reaches main, for everyone, automatically. Nobody has to remember to run the tests, and nobody can forget.

</details>

### What else teams put in CI

{{picture 28-139-0 | What else teams put in CI. Step Catches; dotnet build -warnaserror new warnings, like EF1003 from Chapter 27 dotnet test broken rules (this chapter); dotnet format --verify-no-changes inconsistent code style; dotnet list package --vulnerable Known vulnerable packages; code coverage report untested areas growing; deploy (on main) nothing to catch: it ships (Chapter 29)}}

Build and test are the start. Teams often add more steps. Build with warnings treated as errors, so a warning like EF 1003 from the last chapter, can’t be ignored. Tests, as here. A style check, with dotnet format, so code looks consistent. The vulnerability check. A coverage report, to see untested areas. And, for code merged into main, deployment: putting the new version online automatically. That’s the next chapter’s subject, and the reason tests come first: you only want to ship what passed.

### Making main safe: branch protection

{{picture 28-140-0 | Making main safe: branch protection. "Pull requests can only be merged when the checks are green."; GitHub's branch protection rules turn CI from advice into a rule.}}

One more GitHub feature worth knowing: branch protection. In a repository’s settings, you can protect main with rules like: changes only through pull requests, at least one approving review, and the CI checks must pass before merging. With that, CI isn’t advice anymore; it’s a rule. The simplify Find Async commit would have shown a red cross on its pull request, and the merge button would have stayed disabled. The bug would never have reached main at all.

## Guided exercises {: data-t="5426" }

### Guided exercise 1: run the tests yourself

{{picture 28-141-0 | Guided exercise 1: run the tests yourself. Step Do this You should see; 1 In ch28/code: dotnet test Passed! Total: 30; every test name, theories once per; 2 dotnet test --list-tests (in case; In change Due < today to Due; today: dotnet test IsOverdue_DueToday_IsFalse fails; Read the failure: test name, Expected/Actual, line; number. Undo the change green again}}

Guided exercise one: run the tests, and break one on purpose. In the chapter’s code folder, run dotnet test. 30 passed. In the test project, list the tests, and find each theory’s cases. Then break something on purpose: in Is Overdue, change less than to less than or equal. Run the tests. Which test fails? Predict it before you run: it should be Is Overdue, Due Today, Is False. Read the failure the way we did: the name, expected and actual, the line. Then undo your change, and see green again. Breaking code on purpose is the quickest way to trust your tests.

### Guided exercise 2: Git, from zero

{{picture 28-142-0 | Guided exercise 2: Git, from zero. Step Do this You should see; Copy ch28/code somewhere new; dotnet build; git; init -b main an empty repository; dotnet new gitignore; add *db, *.db-shm, *db-wal; 2 git status --short -uall no bin/, obj/ or .db files 3 git add git commit -m "First commit" git log one commit; --oneline Change git diff; git commit -am git log; --oneline}}

Guided exercise two: Git from zero, on your own copy. Copy the chapter’s code to a new folder, build it, and run git init. If Git asks who you are, set your name and email with git config, as its message explains. Create the gitignore, and add the three database lines. Check git status: no bin, no obj, no database files. Add everything, and make your first commit. Change any file, look at git diff, and commit again with a message that says why.

### Guided exercise 3: bisect a bug of your own

{{picture 28-143-0 | Guided exercise 3: bisect a bug of your own. Step Do this You should see; In your repository, make 3 small commits; (comments, README); 2 Commit a bug: in FindAsync, MyTasks() > _db.Tasks "Simplify FindAsync"; 3 Make 2 more harmless commits 7 commits; dotnet test fails git bisect start HEAD <first id>; git bisect run dotnet no: at; test --filter "FullyQualifiedName~Ben"; git bisect reset; git revert --no-edit <bad id>; dotnet 30 passed; test}}

Guided exercise three: recreate the case study yourself. In your repository from exercise two, make three small, harmless commits. Then commit the bug: in `FindAsync`, replace `MyTasks` with `_db.Tasks`. Two more harmless commits. Run the tests: one fails. Start bisect with HEAD and your first commit’s id, and run it with the Ben test as the filter. Watch it find the commit. Reset, revert the bad commit, and run the tests: all green.

## Independent practice {: data-t="5557" }

{{picture 28-144-0 | Independent practice. A. Unit tests for TaskDto.From: it copies the project's name; a task without a project gives null; and TaskDto has no property. B. An integration test for the sign-in rate limit: six quick POSTs to /account/signin; the sixth gets 429. (Use your own factory instance.); Solutions: ch28/code/Solutions (TaskDtoTests.cs, RateLimitTests.cs)}}

Two exercises on your own. A: unit tests for `TaskDto.From`, from Chapter 26. It copies the project’s name. A task without a project gives a null name, without crashing. And, a test about what must not exist: `TaskDto` has no User Id property. B: an integration test for the sign-in rate limit from the last chapter: six quick posts to the sign-in page, and the sixth gets 430. Hint: give this test its own factory, not the shared class fixture. Think about why, before you look. The solutions are in the Solutions folder.

## Independent practice: solutions {: data-t="5611" }

### Solution A: TaskDtoTests.cs

{{code 28/Solutions/TaskDtoTests.cs 7-22}}

Solution A. The first test builds a task with a project, Office move, calls From, and checks the id, the project name, and the version.

{{code 28/Solutions/TaskDtoTests.cs 20-35}}

The second: a task without a project. `ProjectName` is null, and nothing crashes, thanks to the question mark in `task.Project` `?.` Name. And the third tests something that must not exist. Type of `TaskDto`, `.GetProperty`, `UserId`, must be null. If someone, one day, adds `UserId` to the DTO, this test fails, and the reason is right there in its name.

### Solution B: RateLimitTests.cs

{{code 28/Solutions/RateLimitTests.cs 11-26}}

Solution B. Why its own factory? The limit counts requests per IP address, and in tests every request comes from the same place. With the shared fixture, other tests’ registrations would use up permits, and the result would depend on which tests ran first. A test that depends on order is a flaky test. A fresh factory means a fresh counter. Six posts, collecting the status codes. Then two assertions: `Assert.All` checks that the first five were 400, refused for having no anti-forgery token, and the sixth is `TooManyRequests`.

### Both solutions, tested

{{picture 28-148-0 | Both solutions, tested. Real output - .NET SDK 10.0.114 the solutions added to a copy of TaskFlow.Tests; $ dotnet test --filter "FullyQualifiedName~TaskDtoTestsFullyQualifiedName~RateLimitTests"; Passed TaskFlow.Tests.Unit.TaskDtoTests.TaskDto_HasNoUserId [25 ms]; Passed TaskFlow.Tests.Unit.TaskDtoTests.From_TaskWithoutProject_HasNullProjectName [18 ms]; Passed TaskFlow.Tests.Unit.TaskDtoTests.From_CopiesTheProjectName [24 ms]; Passed TaskFlow.Tests.Integration.RateLimitTests.SignIn_SixQuickPosts_TheSixthGets429 [14 s]; Total tests: 4 … The picture shows more.}}

Tested: the four new tests, all passed. Notice the rate limit test takes longer than the unit tests: it starts its own copy of the app. And the whole suite, with the solutions added: 34 passed.

## Common mistakes {: data-t="5720" }

### Common mistakes, and how to spot them

{{picture 28-149-0 | Common mistakes, and how to spot them. Mistake; Tests that use the real clock; Tests that share state; Integration tests on the real database; Never seeing a test fail; Committing bin/, obj/, Huge commits, vague messages; How it shows; fail on some days, pass on others; pass alone, fail together (or the reverse); your data changes, or vanishes; a test that can't fail proves nothing; huge repository; leaked data; bisect finds a 500-line change; Fix; a fixed date, TimeProvider, FakeTimeProvider; fresh data per test; own factory when needed … The picture shows more.}}

Common mistakes. Tests that use the real clock. They pass on some days, and fail on others. Use a fixed date, and `TimeProvider`. Tests that share state. They pass alone, and fail together, or the reverse. Give each test fresh data, and its own factory when needed. Integration tests on your real database. Use a separate database, as `TaskFlowFactory` does. Never seeing a test fail. A test that can’t fail proves nothing. Break the code once, on purpose, as in guided exercise one. Committing bin, obj, or database files. Create the gitignore first, and check it. And huge commits, with vague messages. Commit small steps, and say why.
