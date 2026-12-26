---
chapter: 30
lesson: 7
---

# Review, merge and deploy

## Security review {: data-t="5905" }

### A security review of the feature

{{picture 30-151-0 | A security review of the feature. Risk (Chapters 25-27) Where it's handled Checked by Someone else's data (IDOR) MySteps(), TaskIsMineAsync() Ben_CannotSeeTickOrRemove_AnasSteps Forged requests (CSRF) [ValidateAntiForgeryToken], [AutoValidate...] the API answers 400 without a token Script in a step (XSS) Razor encodes @step.Text StepText_IsShownAsText_NotHtml Over-posting StepInput has only Text the class itself: not…}}

Before merging, a security review, using the list of risks from Chapters 25 to 27. For each one: where is it handled, and how do we know? Someone else’s data, the insecure direct object reference: handled by `MySteps` and Task Is Mine, and checked by the Ben test, which we’ve just seen fail when the rule is missing. Forged requests: the anti-forgery attributes on every post and delete. Checked: the API answered 400 without a token.

A script hidden in a step: Razor encodes the text. Checked by a test, which adds a step with a bold tag inside, and expects to find it encoded. Over-posting: `StepInput` has only the text. There’s simply nothing else to bind. Huge or empty input: required, `StringLength`, and the column’s own maximum. Floods of requests: the API’s rate limit, inherited by copying an attribute. And signed-out visitors: Chapter 25’s fallback policy requires a signed-in user for every new endpoint automatically. Secure by default means new code is protected even if you forget. That’s why it was worth setting up.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-152-0 | CHECKPOINT - PAUSE AND THINK. A colleague suggests: 'Skip the anti-forgery check on the toggle form, it's only a tick.' Why not? Another site could make a signed-in A) Ticks are slow bs user's browser tick or untick steps rc) The token makes the page prettier D It's required by SQLite}}

A checkpoint. A colleague says: skip the anti-forgery check on the toggle, it’s only a tick. Why not?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-152-2 | CHECKPOINT - PAUSE AND THINK. A colleague suggests: 'Skip the anti-forgery check on the toggle form, it's only a tick.' Why not? Another site could make a signed-in A) Ticks are slow Cs ) user's browser tick or untick steps rc) The token makes the page prettier D It's required by SQLite Any request that changes data needs CSRF protection — however small the change.}}

B. Without it, any web page Ana visits could make her browser send that post, with her cookie, and change her data. Small changes are still changes. The rule from Chapter 24: every request that changes data is a post, and every post is protected.

</details>

## Git: review and merge {: data-t="6036" }

### The branch’s history

{{picture 30-153-0 | The branch’s history. Real output - .NET SDK 10.0.114 - git log on feature/checklist $ git Log --oneline main. .feature/checklist b8a5bc1 API rate Limit: per user id, not per display name 9c9f42e Details view: Links name their controller 2b04129 Details view: full paths for its partial views 9d51acd Sign-in Limit from settings; the tests raise it b80291b Integration tests for the checklist 1cfd975 Checklist API 9b414…}}

Step seven: Git. Here’s the branch’s history: 10 commits, newest first. Main dot `.feature/checklist` means: commits on the branch that aren’t on main yet. Read them from the bottom: the data and migration, the progress method, test first, the repository, the pages, the API, the tests, the three fixes the tests forced, and, at the top, the rate limit fix from problem four. Each message says what changed, in a few words. Anyone reviewing can follow the story, and if a problem appears later, git bisect, from Chapter 28, can find the exact commit.

### The size of the change

{{picture 30-154-0 | The size of the change. Real output - .NET SDK 10.0.114 - git diff --stat main $ git diff --stat main TaskFlow. Tests/Integration/RateLimitTests.cs | 32 +++ TaskF low. Tests/Integration/StepsTests.cs | 167 +++++4+4+4+4+4+4+4444 TaskF low. Tests/Integration/TaskFlowFactory.cs | 3 + TaskF low. Tests/Unit/StepProgressTests.cs | 33 +++ TaskFlow/Api/StepDto.cs | 9+ TaskFLow/Api/StepsApiController.cs | 81 +4+++4+4+4+4+ Tas…}}

And the size of the whole change, compared with main: 24 files, 946 lines added, 7 removed. About a quarter of those lines are the migration’s designer file, which EF Core generated, and about 200 are tests.

{{picture 30-155-0 | The size of the change. Real output - .NET SDK 10.0.114 - git diff --stat main $ # ..continued TaskFlow/Models/TaskItem.cs | 14 ++ TaskFlow/Models/TaskStep.cs | 14 ++ TaskFlow/Program.cs | 10 +- TaskFlow/Services/EfStepRepository.cs | 85 ++++4++4++ TaskFlow/Services/EfTaskRepository.cs | 3 + TaskFlow/Services/IStepRepository.cs | 15 ++ TaskFlow/Views/Shared/_Layout.cshtml | 2 +- TaskFlow/Views/Tasks/Details.cshtml | …}}

The second half of the list, with the total at the bottom. This list is the starting point of a code review. On a team, you’d push the branch and open a pull request, and a colleague would read every file here, with questions like the ones in our security review. One thing reviewers love: only 7 lines removed. The feature added code; it barely touched what was already working.

### A review, in four comments

{{picture 30-156-0 | A review, in four comments. 'Positions get gaps after a delete' 'Toggle loads the step; delete doesn't' 1, 2, 3, 4, 6. Fine: only the order matters. Documented in a comment? Not yet — On purpose: the API returns the toggled step. Delete only needs a row count. worth adding. 'Two attributes copied from 'The list loads all step texts' TasksApiController' Consistent, but repeated. A shared base True. Fine for now; the t…}}

What would a reviewer say? Here are four comments a careful colleague could make on this branch, with honest answers. Positions get gaps after a delete: one, two, three, four, six. That’s fine, because only the order matters. But it isn’t written down anywhere. A one-line comment would save the next developer a worried afternoon. Toggle loads the step, delete doesn’t. That’s on purpose, and the answer explains why. The list loads all step texts. True, and fine for now, as we discussed.

And the API attributes are copied from the tasks API. Consistent, but repeated. A shared base class could hold them. That’s a refactoring, a change in structure without a change in behaviour, for another branch. A good review produces answers, small fixes, and notes for later; not a rewrite.

### A pull request description

{{picture 30-157-0 | A pull request description. What: 'Task checklists: steps, progress, API' Why: Ana's story, and the seven criteria How to check: the tests, and one manual path Risks: one additive migration; the rate-limit fix Not included: reordering, editing, sharing}}

On a team, the branch arrives with a pull request: a description written for the reviewer. Here’s what it would say for this branch. What: one line. Task checklists: steps, progress on the list, and the API. Why: the user story, and the seven acceptance criteria, so the reviewer can check each one. How to check it: the tests to run, and one path to click through by hand. Risks: one migration, additive only; and the change to the API’s rate-limit key, which affects every user. And what’s not included: reordering, editing, sharing. That stops reviewers asking for them in this change.

### Merging

{{picture 30-158-0 | Merging. Real output - .NET SDK 10.0.114 - on main $ git switch main git merge --no-ff feature/checklist -m 'Merge feature/checklist: task checklists' git log --oneline --graph -12 * cfedd1a Merge feature/checklist: task checklists I\ | * b8a5bc1 API rate Limit: per user id, not per display name | * 9c9#42e Details view: Links name their controller | * 2b04129 Details view: full paths for its partial views | * 9d51ac…}}

The review is done; time to merge. Switch to main, and merge the branch. Dash dash no ff, no fast-forward, always creates a merge commit, even when Git could simply move main forward. The graph shows why that’s nice: the feature’s 10 commits sit on their own line, joined to main by one merge commit that names the feature. Undoing the whole feature later would mean reverting one commit.

{{picture 30-159-0 | Merging. Real output - .NET SDK 10.0.114 - on main $ dotnet test Passed! - Failed: 0, Passed: 41, Skipped: 0, Total: 41, Duration: 13 s - TaskFlow.Tests.dll (net10.0)}}

And the tests, once more, on main: 41 passed. Never assume a merge works; check it.

### Commit messages that help

{{picture 30-160-0 | Commit messages that help. Say what changed, in the imperative 'Add TaskStep and the AddTaskSteps migration' One idea per commit the API in its own commit, separate from the pages Say why, when it isn't obvious 'API rate limit: per user id, not per display name' Commit working code each commit builds; the tests that existed then pass}}

{{picture 30-160-1 | CHECKPOINT - PAUSE AND THINK. Why work on feature/checklist instead of committing straight to main? Main stays working and deployable while A) Branches are faster Oo the feature is unfinished & Git requires it D To hide the work from colleagues}}

A few habits for commit messages, all visible in this branch. Say what changed, like an instruction: add, fix, move. As if completing the sentence: this commit will… One idea per commit, so each can be reviewed, or undone, on its own. Say why, when it isn’t obvious. Per user id, not per display name, tells the reader what was wrong before. And commit working code. A history where every commit builds is what makes git bisect useful.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-161-0 | CHECKPOINT - PAUSE AND THINK. Why work on feature/checklist instead of committing straight to main? Main stays working and deployable while A) Branches are faster Cs ] the feature is unfinished rc) Git requires it D To hide the work from colleagues Unfinished work lives on the branch until it's tested and reviewed.}}

A checkpoint. Why work on a branch, instead of committing straight to main?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. So main always works, and could be deployed at any moment, even while the feature is half done. Remember the three broken commits in the case study: they never reached main.

{{picture 30-162-0 | CHECKPOINT - PAUSE AND THINK. Two weeks later, checklists cause a serious problem. With the --no-ff merge, how do you remove the whole feature quickly? A) Delete the repository rc) Edit every file by hand D ) It's impossible One merge commit = one thing to revert (git revert -m 1 <merge>).}}

A checkpoint. Two weeks later, checklists cause a serious problem in production. How can you remove the whole feature quickly? B. Revert the merge commit, with git revert `-m` one, and the merge commit’s id. Because the merge was a single commit, undoing the feature is a single commit too. Remember that the database migration isn’t undone by Git, though: the Steps table stays, which, as we saw, the old code ignores.

</details>

### What continuous integration would run

{{picture 30-163-0 | What continuous integration would run. Real output - .NET SDK 10.0.114 - the commands of .github/workflows/ci.yml, run here $ dotnet build --no-restore Build succeeded. ® Warning(s) ® Error(s) Time Elapsed 00:00:08.10 $ dotnet test --no-build Passed! - Failed: 0, Passed: 41, Skipped: 0, Total: 41, Duration: 13 s - TaskFlow.Tests.dll (net10.0) $ dotnet List package --vulnerable --include-transitive The given project “…}}

In Chapter 28, you wrote a continuous integration workflow for GitHub. I didn’t push this repository to GitHub, so I can’t show you GitHub’s run. But a workflow is just commands, so here are the same commands, run here. Build: no warnings, no errors. Test: 41 passed. And the vulnerable packages check: no vulnerable packages, in either project. On GitHub, a red result in any of these would block the pull request before a human even looked at it.

### What this chapter did not run

{{picture 30-164-0 | What this chapter did not run. Not run here: GitHub's own CI, an internet-facing server, a container build. The same commands ran locally; the 'server' was a folder on this machine, behind Chapter 29's proxy; images can't be pulled here.}}

In the spirit of honesty that runs through this course, here’s what this chapter did not run. GitHub’s own continuous integration: the same commands ran here instead. A real internet-facing server: the server was a folder on this machine, running the published app in Production, behind Chapter 29’s small proxy. And a container build, which, as Chapter 29 explained, my recording environment can’t do, because it can’t download Microsoft’s base images. Everything else you’ve seen in this chapter was really run, and the outputs are the real ones.

When you do these steps for real, expect small differences: different paths, different timings, and, I hope, no surprises you weren’t prepared for.

## Deploying the upgrade {: data-t="6494" }

### Deploying an upgrade: the safe order

{{picture 30-165-0 | Deploying an upgrade: the safe order}}

Step eight: deploying. This isn’t a first deployment, like Chapter 29’s. It’s an upgrade: a server already runs the old version, with real users and their data. Here’s the safe order. One: back up the data, before anything changes. Two: publish the new version into its own folder, next to the old one, not on top of it. Three: stop the old version, and start the new one, with the same database and the same data protection keys. Four: the migration runs, because TaskFlow calls Migrate Async when it starts. Five: check.

The health endpoint, a real user’s pages, and the database itself. Six: be ready to go back, with the old version’s folder and the backup, both still there.

### When should the migration run?

{{picture 30-166-0 | When should the migration run?. At startup: MigrateAsync() A separate step what TaskFlow does an EF bundle or a SQL script (Chapter 29) @ nothing to remember: it just happens @ runs once, before the new version e fine for one server @ can be reviewed and timed @ several servers starting at once can race e the app needs fewer permissions @ the app needs permission to change tables @ one more step in the checklist}}

A design question for deployments: when should the migration run? At startup, with `MigrateAsync`, which is what TaskFlow does. Nothing to remember. Fine for one server. But if several copies start at the same time, they can try to migrate at once, and the app needs permission to change the database’s structure. Or as a separate step, before the new version starts: an EF Core bundle, or a SQL script, as you saw in Chapter 29.

It runs once, can be reviewed, and the app itself needs fewer permissions. TaskFlow runs on one server, so startup is fine. When you grow to several servers, switch to a separate step.

### The “live” server, before the upgrade

{{picture 30-167-0 | The “live” server, before the upgrade. @ @ @Real output - NET SDK 10.0.114 - EF Core 10.0.14 - variants/server, shown as /srv/taskflow - Chapter 29's TaskFlow, Production $ # Ana registered and added three tasks; Ben registered and added one sqlite3 data/taskflow.db '.tables' Projects Users __EFMigrationsLock Tasks __EFMigrationsHistory $ sqlite3 data/taskflow.db 'SELECT MigrationId FROM __EFMigrationsHistory;' 20261…}}

Here’s the server: a folder, shown as `/srv/taskflow`, with data, keys, backups, logs and releases. It ran Chapter 29’s published TaskFlow, in Production, as in that chapter. Two real accounts were created through it: Ana, with three tasks, and Ben, with one. Its tables: no Steps. And the migrations history table: six migrations, from Initial Create to Add Users. EF Core reads this table to know what’s already been applied.

### Backup, and what will change

{{picture 30-168-0 | Backup, and what will change. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - on the server $ sqlite3 data/taskflow.db '.backup 'backups/taskflow-before-checklist.db'' sqlite3 backups/taskflow-before-checklist.db 'PRAGMA integrity_check; ls -l backups ok total 60 -pw-rp--r-- 1 root root 61440 Nov 8 15:22 taskflow-before-checklist.db $ dotnet ef migrations list --connection 'Data Source=../data/taskflow.db' # (las…}}

First, the backup, with sqlite three’s `.backup` command, from Chapter 29: a consistent copy, even while the app runs. Then integrity check on the copy: ok. A backup you’ve never checked is only a hope. And a check of what the upgrade will do: dotnet ef migrations list, pointed at the server’s database. Everything is applied, except the last one: `AddTaskSteps`, pending. Exactly one migration, the one we read earlier, which only adds a table.

### The new version starts

{{picture 30-169-0 | The new version starts. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - releases/v30, Production, same data and keys $ dotnet publish -c Release -o /srv/taskflow/releases/v30 TaskFlow -> /srv/taskflow/releases/v30/ $ # start releases/v30 (Production) — its log: info: Lifetime: Now listening on: http://127.0.0.1:5000 info: Lifetime: Application started. Press Ctrl+C to shut down. info: Lifetime: Hosting environmen…}}

The new version, published into `releases/v30`, next to v29. Then the old app is stopped, and the new one started, with the same environment variables: the same connection string, and the same data protection keys folder. Its log, in JSON, shortened here to the level, the category and the message. Now listening, application started, Production, from the v30 folder. And the HTTPS port warning you know from Chapter 29. Notice what’s missing: any mention of the migration. Production logs Entity Framework only at warning level, as we chose in Chapter 29, and applying a migration is information. So the log can’t tell us whether it ran. The database can.

### Downtime: how long was TaskFlow away?

{{picture 30-170-0 | Downtime: how long was TaskFlow away?. Stop, then start (this chapter) Side by side (bigger sites) one copy of the app two or more copies e@ afew seconds without service e start the new copy, then switch traffic e the migration runs during that gap e no visible gap for users e simple: fine for a small app ®@ needs migrations both versions can live with e schedule it when few people use it @ more moving parts Additive…}}

One more question about the upgrade: how long was TaskFlow unavailable? This chapter stopped the old version, then started the new one. That leaves a gap of a few seconds, during which the migration runs. For a small app, that’s fine, especially at a quiet time of day. Bigger sites run two or more copies. They start the new version next to the old one, then switch traffic over, so users see no gap. But for a while, both versions use the same database, so every migration must work with both. And that’s one more reason additive migrations matter: they’re what make that zero-downtime style possible.

### Check: the database

{{picture 30-171-0 | Check: the database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - after the first start of v30 $ sqlite3 data/taskflow.db '.tables' Projects Tasks __EFMigrationsHistory Steps Users __EFMigrationsLock $ sqlite3 data/taskflow.db 'SELECT MigrationId FROM __EFMigrationsHistory;' 20261108045217_InitialCreate 20261108045440_AddCreated0n 20261108052810_AddProjects 20261108052841_ProjectNamesIgnoreCase 20261108052901_…}}

The tables: Steps is there now. And the history: seven migrations, the last one Add Task Steps. The migration ran at startup, inside its transaction, before the first request was served.

### Check: the new rows, and whose they are

{{picture 30-172-0 | Check: the new rows, and whose they are. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - on the server, after Ana's two steps $ sqlite3 -header -table data/taskflow.db 'SELECT .. FROM Steps s JOIN Tasks t .. JOIN Users u ..' a a es | Id | Text | Done | Task | Owner I a es | 1 | Buy boxes | 0 | Pack the old office I ana@example.com | | 2 | Pack books | 0 | Pack the old office I ana@example.com I a}}

And after Ana added her steps, a look at the rows themselves, joined with Tasks and Users, the same path My Steps follows: step, to task, to owner. Two steps, on pack the old office, owned by `ana@example.com`. Checking the data directly, once, after an upgrade, is a habit worth having.

### Check: a real user

{{picture 30-173-0 | Check: a real user. Cx x) Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - requests to v30 with Ana's cookie from before the upgrade $ GET /health 200 Healthy $ GET /tasks # Ana, still signed in from before the upgrade 200: Pack the old office, Order new desks, Send moving notice $ POST /api/tasks/1/steps ('text': 'Buy boxes') 201 Created ('id':1,'text':'Buy boxes', 'done':false, 'position' :1) $ GET /tasks # afte…}}

{{picture 30-173-1 | CHECKPOINT - PAUSE AND THINK. Why was Ana still signed in after the upgrade? The new version used the same data A) Cookies never expire protection keys folder rc) The database stores her session D She signed in again}}

Now, the checks a real user would make. Health: 200 healthy. Ana’s task list, using the sign-in cookie her browser got from the old version. 200 and her three tasks. She wasn’t signed out by the upgrade, because the keys folder was kept: Chapter 29’s lesson, paying off. Ana adds a step to her first task: 201. After a second step, her task list shows: zero of two steps done. And Ben, asking for Ana’s steps: 404. The feature works on the server, with real, existing data.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-174-0 | CHECKPOINT - PAUSE AND THINK. Why was Ana still signed in after the upgrade? A) Cookies never expire rc) The database stores her session D She signed in again Same keys ~> the old cookie can still be decrypted.}}

A checkpoint. Why was Ana still signed in after the upgrade, with a cookie from the old version?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The new version used the same data protection keys folder, so it could still decrypt her sign-in cookie. If the keys had been lost, everyone would have been signed out, as Chapter 29 showed.

</details>

### Rollback rehearsal 1: the old version, on the new database

{{picture 30-175-0 | Rollback rehearsal 1: the old version, on the new database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - releases/v29 started on the upgraded database $ GET /health 200 Healthy $ GET /tasks # Ana 200: Pack the old office, Order new desks, Send moving notice}}

What if something had gone wrong, and we had to go back? Don’t wait for an emergency to find out: rehearse. Rehearsal one: start the old version, v29 on the upgraded database. It works: healthy, and Ana’s tasks. The old version simply doesn’t know the Steps table exists, and never touches it. Because the migration only added a table, the old code is still compatible with the new database. That’s why adding is the safest kind of change.

A migration that renamed or removed a column would have broken the old version, and the only way back would be the backup.

### Rollback rehearsal 2: restoring the backup

{{picture 30-176-0 | Rollback rehearsal 2: restoring the backup. Cx x) Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - on the server $ cp data/taskflow.db backups/taskflow-after-checklist.db cp backups/taskflow-before-checklist.db data/taskflow. db sqlite3 data/taskflow.db '.tables' Projects Users __EFMigrationsLock Tasks __EFMigrationsHistory $ # start releases/v29 - GET /tasks as Ana 200: Pack the old office, Order new desks, Send …}}

Rehearsal two: the full rollback. Keep a copy of the current database, just in case, then put the backup in its place. The tables: no Steps, exactly as before the upgrade. The old version, on the restored database: Ana’s three tasks are there. But her two steps are gone. They were added after the backup. That’s the price of restoring a backup: everything since is lost. So a rollback plan needs a decision, made in advance: is going back worth losing the newest data? Here, I rolled forward again: the new version, with the after-checklist copy, 2 steps.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-177-0 | CHECKPOINT - PAUSE AND THINK. The new version has a bug, and users have added steps since the upgrade. What's the least destructive way back? A) Restore the backup at once rc) Delete the Steps table D Do nothing Additive migration > old code works on the new database, and no data is lost.}}

A checkpoint. The new version has a bug, and users have added steps since the upgrade. What’s the least destructive way back?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Start the old version on the current database. Rehearsal one proved it works, and nothing is lost: the steps simply wait in their table until the fixed version returns. Restoring the backup would lose every change since the upgrade.

</details>

### The server, at the end

{{picture 30-178-0 | The server, at the end. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - /srv/taskflow $ find . -maxdepth 2 I sort # (releases and home folders not expanded) ./backups ./backups/taskflow-after-checklist.db ./backups/taskflow-before-checklist.db ./data ./data/taskflow.db ./keys ./keys/key-f206cf05-0617-42F4-af99-4946a0aa9944. xml ./logs ./Logs/proxy.log ./Logs/v29-first.log ./Logs/v29-on-new-db.log ./logs/v29-resto…}}

Here’s the server folder at the end. Two backups, before and after the checklist. One database. One key file, the same one since the very first start. Logs for every start. And both releases, side by side, so going back is a matter of starting a different folder.

{{picture 30-179-0 | The server, at the end. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - /srv/taskflow $ curl -i http://127.0.0.1:8080/health # through Chapter 29's proxy HTTP/1.1 200 OK Healthy}}

And through Chapter 29’s reverse proxy, the health check: 200 healthy. The upgrade is done.

### An upgrade checklist

{{picture 30-180-0 | An upgrade checklist. Tests green on main, including the new ones Read the migration, and its SQL Back up the database, and check the backup Publish into a new folder; keep the old one Same connection string, same keys folder Check: health, the history table, a real user Decide in advance: when would you roll back?}}

Here’s the checklist this deployment followed. Copy it, and use it for every upgrade. Tests green on main, including the new ones. Never deploy what you haven’t tested after the merge. Read the migration, and its SQL. Know exactly what will change in the database. Back up the database, and check the backup with integrity check. Publish into a new folder, and keep the old one, for a quick way back. Same connection string, same keys folder, so users stay signed in. Check: the health endpoint, the migrations history table, and a real user’s pages.

And decide in advance: what would make you roll back, and is losing the newest data acceptable? Deciding in a calm moment is much easier than at three in the morning.

### Two releases, one key

{{picture 30-181-0 | Two releases, one key. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - on the server $ du -sh releases/v29 releases/v30 53M releases/v29 53M releases/v30 $ ls Keys key-#206cf05 -0617-42F4-af99-4946a0aa9944. xmL}}

{{picture 30-181-1 | CHECKPOINT - PAUSE AND THINK. After an upgrade, the log says nothing about the migration. How do you check it ran? A) Restart the app BY Look in the _EFMigrationsHistory table rc) Delete the database D Read the source code}}

Two details. Both releases are about 53 megabytes: keeping the previous one costs little disk space, and buys a quick way back. Many teams keep the last three. And one key file in the keys folder, created at the very first start, and used by every version since. That single file is why nobody was signed out. It belongs in your backups too.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-182-0 | CHECKPOINT - PAUSE AND THINK. After an upgrade, the log says nothing about the migration. How do you check it ran? A) Restart the app rc) Delete the database D Read the source code The history table records every applied migration.}}

A checkpoint. After the upgrade, the log says nothing about the migration. How do you check that it ran?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Look in the EF migrations history table, or run dotnet ef migrations list against the database. Production logs Entity Framework only at warning level, so applying a migration doesn’t appear. The database is the source of truth.

</details>

## Common mistakes {: data-t="7194" }

### Common mistakes (1): building the feature

{{picture 30-183-0 | Common mistakes (1): building the feature. Mistake What happens Instead Changing the model, no the app refuses to start (EF Core migrations add, and commit 9+) all three files migration Forgetting Include() no error: the list is just empty Include what the page shows; test it one starting point for every A query that skips MySteps() anyone can tick anyone's steps query A partial by short name, from 500: partial view …}}

Let’s collect the common mistakes. First, while building the feature. You saw every one of these in this chapter. Changing the model without a migration: the app refuses to start. Add the migration, and commit all three of its files. Forgetting an Include: no error at all, just missing data. Include what the page shows, and test that it shows. A query that skips `MySteps`: a security hole. Start every query from one method that applies the rule.

A partial view by its short name, in a view shown by another controller: a 500. Use full paths. And links without a controller, in a shared view: links that lead nowhere.

### Common mistakes (2): testing and deploying

{{picture 30-184-0 | Common mistakes (2): testing and deploying. Mistake What happens Instead Only testing the happy path error paths crash in production a test for every invalid input Switching off a limit in tests the tests no longer test the real make it a setting; raise it on app purpose people with the same name share Telling users apart by name use the user's id limits a bad migration loses data for backup + integrity check, Deploy…}}

And while testing and deploying. Only testing the happy path. Bugs hide in error paths. Switching off a limit in tests: then the tests don’t test the real app. Make it a setting, and raise it deliberately. Telling users apart by their display name: two Marias share one rate limit. Use the id. Deploying without a backup. And overwriting the old release, so going back means publishing again, in a hurry.

## Guided practice {: data-t="7283" }

{{picture 30-185-0 | Guided practice. Three guided exercises, each extending the checklist — each with tests. The solutions are in ch30/code/Solutions/Practice, and its 47 tests pass. Try each one before you look.}}

Now it’s your turn. Three guided exercises, each one extending the checklist, and each one with tests. The solutions are in the `Solutions/Practice` folder: a copy of TaskFlow with all five exercises done, guided and independent. I ran its tests: 47 passed. Try each exercise yourself before you look.

### Guided 1: “1 of 1 step done” — test first

{{code 30/Solutions/Practice/TaskFlow.Tests/Unit/StepProgressTests.cs 26-32}}

Guided exercise one: fix the grammar. With one step, the text should say step, not steps. Test first. Step one: write this test, one step, done, expecting one of one step done. Run it: red. Step two: change the existing test that expects zero of one steps done, because that expectation is now wrong too. And the integration test that looks for zero of one steps done. A change in behaviour means changing the tests that describe the old behaviour. That’s normal, and it’s why each test should check one clear thing.

### Guided 1: the change

{{picture 30-187-0 | Guided 1: the change. Solutions/Practice/TaskFlow/Models/TaskItem.cs = = int done Steps.Count(s => s.Done); string word = = Steps.Count == == 1? tep 'steps'; return $'(done) of (Steps.Count) (word) done';}}

Step three: the smallest change that passes. A variable, word: step when there’s exactly one, otherwise steps, with the conditional operator. Run the tests: green. Commit.

### A tip for every exercise

{{picture 30-188-0 | A tip for every exercise. Start each exercise on its own branch, and commit after every green run. If you get lost, git diff shows what you've changed; git switch main takes you back to safety.}}

A tip for all of these exercises: practise the workflow too, not just the code. Start each exercise on its own branch, like practice `/singular` step, and commit after every green run. If you get lost, git diff shows exactly what you’ve changed. And git switch main takes you back to a version that works. Mistakes stop being scary when you can always get back.

### Guided 2: “clear ticked steps” — the repository

{{code 30/Solutions/Practice/TaskFlow/Services/EfStepRepository.cs 86-94}}

Guided exercise two: a button that removes all ticked steps at once. Start in the repository: add `ClearDoneAsync` to the interface, then implement it. Check the task first, so someone else’s task gives null. Then one execute delete, through `MySteps`, for this task’s done steps. It returns the number of rows deleted. Notice the return type: int with a question mark. Null means no such task; zero means your task, with nothing to clear. Two different answers.

### Guided 2: the action, the button, the test

{{code 30/Solutions/Practice/TaskFlow/Controllers/StepsController.cs 65-71}}

The action: post to `/tasks/3/steps` `/clear` done, protected, like the others. Null becomes 404. `In_Steps`, a form with one button, clear ticked steps, shown only when at least one step is done: `Model.Steps.Any`, with a condition. And the test, G two, clear done removes only ticked steps: three steps, tick the first and the last, post, then check through the API that only pack books is left. Write the test before the view, and use it to drive the work.

### Guided 3: progress in the API

{{code 30/Solutions/Practice/TaskFlow/Api/TaskDto.cs 9-24}}

Guided exercise three: programs want the progress too. Add two numbers to task DTO: `StepsDone` and steps total. Two new properties at the end of the record, and two values in From, counted from `task.Steps`. Because both Get All and Find Async include the steps, the numbers are right everywhere. Adding properties to an API’s answer is a safe change: existing programs ignore fields they don’t know. Removing or renaming one would break them, the same idea as safe and risky migrations. The test, G three: two steps, tick one, then get the task: `StepsDone` one, steps total two.

### The solution’s tests

{{picture 30-192-0 | The solution’s tests. Real output - .NET SDK 10.0.114 - in Solutions/Practice $ dotnet test Passed! - Failed: 0, Passed: 47, Skipped: 0, Total: 47, Duration: 16 s - TaskFlow.Tests.dll (net10.0) $ # the tests for the exercises PracticeTests .G2_ClearDone_RemovesOnlyTickedSteps PracticeTests .63_TaskDto_IncludesStepCounts PracticeTests.IA_MoveUp_FirstStep_StaysFirst PracticeTests .IA_MoveUp_SwapsWithTheStepAbove Practi…}}

Here are the solution’s tests, really run. 47 passed: the 41 from the chapter, one more unit test for the singular step, and five integration tests for the exercises. And their names. Each one says what it proves, so that when one fails, a year from now, the name alone tells you which behaviour broke.

## Independent practice {: data-t="7560" }

### Independent practice (in your practice materials)

{{picture 30-193-0 | Independent practice (in your practice materials). A— Move a step up B— 'All steps are done' An *% button on every step but the first: When every step is ticked and the task isn't POST /tasks/3/steps/7/up swaps its done, suggest it, with a 'Mark task done' Position with the step above. button.}}

Two independent exercises, with less help. Both are in the same solution, and both have tests. Practice A: move a step up. An arrow button on every step except the first. It posts to `/up`, and the repository swaps the step’s position with the step just above it. Hint: find the step with the highest position that’s lower than this one’s. And a tuple swap, from earlier, swaps two values in one line. Practice B: when every step is ticked, and the task itself isn’t done, show a message: all steps are done, mark the whole task as done? With a button that posts to the existing done action of Tasks Controller. Hint: `Model.Steps.All`.

### Solution A: swapping two positions

{{code 30/Solutions/Practice/TaskFlow/Services/EfStepRepository.cs 97-112}}

Here’s the solution to practice A, in the repository. First, find the step, through `MySteps`, as always. Then the step just above it: this task’s steps with a lower position, sorted from highest to lowest, and the first one. Gaps in the positions don’t matter: this finds the nearest one above. If there is one, swap the two positions, with a tuple: one line, no temporary variable. Save changes sends both updates in one transaction: either both change, or neither does. And if the step is already first, nothing happens, and that’s not an error.

### Solution B: the suggestion

{{code 30/Solutions/Practice/TaskFlow/Views/Tasks/_Steps.cshtml 45-53}}

And practice B, in the checklist partial. The condition: the task isn’t done, and all steps are done. All returns true when every item matches. This code sits inside the if that checks there are steps, because All of an empty list is also true. That’s a classic trap: every step of nothing is done. The message has role status, so screen readers announce it when the page loads. And the form posts to Tasks Controller’s existing done action, naming the controller, of course.

### The solutions, running

{{picture 30-196-0 | The solutions, running. Priory Meawum Pack the old office Due No due date Status Todo Priority Project - Due No due date = Status Todo Notes Added Sun 8 Nov 2026 Project = _ Notes Checklist Added Sun 8 Nov 2026 3 of 3 steps done Checklist ee Remove of 3 steps done EB booitnevon Remov Remove Bh eer bees Remove Ed Prceboote ©) Book the van 5 Remove (clear ticked steps Remove © | Pack books (clear ticked st s e.g. Buy b…}}

Here are the solutions, running. On the left: three steps, where book the van was moved up above pack books, with its arrow button, and buy boxes ticked. The clear ticked steps button appeared, and the text says one of three steps done. On the right, after ticking the other two: three of three steps done, and the suggestion, all steps are done, mark the whole task as done, with its button.

### Challenges, if you want more

{{picture 30-197-0 | Challenges, if you want more. Write the missing test: removing a step (criterion 3) Edit a step's text: a form, an action, the API's PUT Reorder by drag and drop, with JavaScript and the API (keep the buttons!) Share a task's checklist with another user, read-only Deploy TaskFlow for real: a small cloud server, or a platform's free tier}}

And if you want more, five challenges, from small to big. No solutions for these: you’re ready to work without them. Write the missing test, for removing a step: criterion three’s gap. Edit a step’s text: a form, an action, validation, and a put in the API. Reorder steps by drag and drop, with JavaScript calling the API. Keep the buttons too, for keyboards and screen readers. Share a task’s checklist with another user, read-only. Think hard about the ownership rule first: it’s a security change.

And the big one: deploy TaskFlow for real, on a small cloud server or a platform’s free tier, with Chapter 29’s checklist and this chapter’s upgrade checklist.
