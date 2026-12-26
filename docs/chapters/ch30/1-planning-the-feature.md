---
chapter: 30
lesson: 1
---

# Planning the feature

## A motivating example {: data-t="201" }

### A motivating example: “Pack the old office”

{{picture 30-003-0 | A motivating example: “Pack the old office”. Ana's task is too big to finish in one go. She wants to break it into steps. Buy boxes - Pack books - Label every box - Book the van — and see '2 of 4 steps done'.}}

Here’s the request that starts this chapter. Ana uses TaskFlow every day. She has a task: pack the old office. It’s due in six days, and it’s far too big to do in one go. Today, all TaskFlow can tell her is: not done. That’s not very encouraging after a whole afternoon of packing. She asks for a checklist: break the task into steps, buy boxes, pack books, label every box, book the van. Tick each one off.

And on her task list, see her progress at a glance: two of four steps done. It sounds small. But to build it properly, you’ll touch the database, the pages, the API, the security rules, the tests, Git and the server. That’s why it’s the perfect capstone.

### The plan for this chapter

{{picture 30-004-0 | The plan for this chapter. 2. Planning 3. The data [sells story, criteria, design entity, migration ase )- EE )- 8. Deploying the upgrade [_wntmmsmane_ )* backup, migrate, roll back}}

Here’s the plan. First, a look back at TaskFlow: how it grew over the course, and how its parts fit together. Then planning: what exactly are we building, and how will we know it’s done? The data: a new table, and a migration. The logic, with a test written first, and a repository that only ever shows you your own data. The pages, for people, and the API, for programs. The case study: the integration tests, and the three real problems they found. Git: the branch, the commits, a review, and the merge. Deploying the upgrade to a server that already has users and data. And finally, where to go after this course.

### How to get the most from this chapter

{{picture 30-005-0 | How to get the most from this chapter. Build the feature yourself, ina copy of Chapter 29's TaskFlow, as you watch. Pause after each step. Compare your code with ch30/code. Your own mistakes will teach you more than mine.}}

A suggestion for this chapter. Don’t just watch it: build the feature yourself, in a copy of Chapter 29’s TaskFlow, step by step, As you read.

<details class="answer" markdown="1"><summary>Show the answer</summary>

When something doesn’t work, compare your code with the finished version in the chapter 30 code folder. And don’t be discouraged by mistakes. You’ll see that I made several. Your own mistakes, found and fixed, will teach you more than anything I can show you.

</details>

## Looking back {: data-t="346" }

### Where you started

{{picture 30-006-0 | Where you started. Chapter 1: what is a computer? Chapter 29: a secure web app, tested, deployed. Chapters 1-16 gave you the foundations: computers, the web, C#, HTML, CSS, JavaScript and .NET.}}

Before we build, let’s look back, because it’s worth seeing how far you’ve come. In Chapter 1, the question was: what is a computer? By Chapter 29, you were deploying a secure web application, with accounts, a database, an API and 30 automated tests, behind a reverse proxy. The first 16 chapters gave you the foundations: how computers and the internet work, the C# language, from variables to classes, HTML, CSS and JavaScript for the browser, and an introduction to .NET. Then, in Chapter 17, TaskFlow was born.

### How TaskFlow grew (1): Chapters 17-23

{{picture 30-007-0 | How TaskFlow grew (1): Chapters 17-23. 17 - First web app MVC: the task list, a task's page, the add form, the Done button 18 - Routing clean addresses like /tasks/3, route constraints, a friendly 404 page 19 - Forms and validation Taskinput, model binding, validation messages, the edit form 20- Reusable interfaces partial views, the priority tag helper, the overdue view component 21- Architecture ITaskRepository, de…}}

Here’s how TaskFlow grew, chapter by chapter. Chapter 17: the first version. A list of tasks, a page for each task, a form to add one, and a Done button, with the model view controller pattern. Chapter 18 routing: clean addresses like `/tasks/3`, constraints so that `/tasks/abc` never reaches your code, and a friendly not found page. Chapter 19: forms that bind to a model, task input, with validation messages, and the edit form. Chapter 20: pieces you can reuse. Partial views, a tag helper for priorities, and a view component that counts overdue tasks. Chapter 21 architecture: the repository interface, dependency injection, a clock you can replace, settings, middleware, and logging. Chapter 22: SQL, where you designed the Tasks table by hand. And Chapter 23: Entity Framework Core and SQLite. Tasks finally survived a restart.

### How TaskFlow grew (2): Chapters 24-29

{{picture 30-008-0 | How TaskFlow grew (2): Chapters 24-29. 24-CRUD projects, delete pages, a Version number that catches two people editing at once 25- Accounts registering, signing in, hashed passwords; everyone sees only their own tasks 26 Web API /api/tasks: JSON for programs; the Quick list, built with JavaScript 27 Security security headers, a Content Security Policy, rate limits 28 Testing and Git 30 automated tests, a Git history…}}

And the second half. Chapter 24: the full set of create, read, update and delete. Projects, delete pages, and a version number that notices when two people edit the same task. Chapter 25: accounts. Registering, signing in, passwords stored as hashes, and the rule that everyone sees only their own tasks. Chapter 26: the JSON API, and the quick list, a page built with JavaScript that talks to it. Chapter 27 security: headers, a content security policy, and rate limits. Chapter 28: 30 automated tests, a Git history, and continuous integration. Chapter 29: deploying, with production settings, forwarded headers, and data protection keys that survive a restart. And today: checklists. One feature, through every one of those layers.

### The foundations, inside this feature

{{picture 30-009-0 | The foundations, inside this feature. Chapters Foundation Where it appears in checklists C#: types, decisions, loops, StepProgress(): a list, Count(), a condition, a 5-9 methods, collections string 10 classes, objects, debugging TaskStep, StepInput, StepDto; reading a stack trace every tick is a <form method='post'> with one 11-12 HTML and forms <button> 13-14 CSS, accessibility a crossed-out step; aria-pressed; visu…}}

The first 16 chapters may feel far away, so here’s where their foundations appear inside this one feature. Chapters five to nine, C# itself: `StepProgress` is a list, a count with a condition, a decision and a string. Nothing more. Chapter 10 classes and objects: `TaskStep`, step input and step DTO are three small classes, each with one job. And debugging: you’ll read stack traces in the case study. Chapters 11 and 12 HTML and forms: every tick is a form, with the post method, and one button. Chapters 13 and 14 CSS and accessibility: a crossed-out step, and buttons whose names make sense to a screen reader.

And Chapter 15 JavaScript: this time, deliberately not needed. The checklist works without it, and the API is ready for anyone who wants to add it.

### One request, through every layer

{{picture 30-010-0 | One request, through every layer. Middleware pipeline headers, sign-in, limits}}

Here’s TaskFlow’s architecture, as the path of one request. Keep this picture in mind: the new feature will add something to almost every box. A request starts in a browser, from a form or a link, or in a program, with fetch. It passes through the middleware pipeline: forwarded headers, security headers, authentication, which reads the sign-in cookie, authorization and the rate limiter. Routing chooses a controller action: one for pages, or one for the API.

The controller asks a repository for data. The repository’s rule since Chapter 25: every query starts from the signed-in user’s own data. The repository uses Entity Framework Core, which writes the SQL and talks to SQLite. Migrations keep the database’s tables in step with the classes. And the answer goes back: a Razor view, built from partial views, for people, or JSON, built from a data transfer object, for programs.

### Where each layer lives

{{picture 30-011-0 | Where each layer lives. Layer Folder For checklists, we'll add... Data model Models, Data, Migrations TaskStep, its configuration, a migration Data access Services IStepRepository, EfStepRepository StepsController, Steps and _AddStep Pages Controllers, Views/Tasks partials API Api StepsApiController, StepDto Tests TaskFlow.Tests StepProgressTests, StepsTests Settings, startup Program.cs one registration line (and one…}}

And here’s where each layer lives in the project, with what we’ll add for checklists. Planning at this level, before typing, tells you how big the work is. The data model: a new class, `TaskStep`, its configuration in the DbContext, and a migration. Data access: a new repository, with its interface. Pages: a new controller for the checklist forms, and two partial views. The API: a second API controller, and a data transfer object. Tests: unit tests for the progress text, and integration tests for everything else.

And `Program.cs`: one line, to register the repository. Plus one surprise change that the tests forced on us, which you’ll meet in the case study.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-012-0 | CHECKPOINT - PAUSE AND THINK. A new page needs data from the database. Which layer should run the query? The controller, with the DbContext A) The Razor view bs ) directly & A repository, used by the controller D ) The middleware}}

A checkpoint. A new page needs data from the database. Which layer should run the query?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-012-2 | CHECKPOINT - PAUSE AND THINK. A new page needs data from the database. Which layer should run the query? The controller, with the DbContext A) The Razor view bs directly Since Chapter 21, data access lives behind a repository: one place for the rules, easy to test.}}

C. A repository, which the controller receives through dependency injection. The view only displays; the controller decides; the repository knows the database. And the ownership rule lives in the repository, in one place.

</details>

### The starting point: Chapter 29’s TaskFlow, in a new repository

{{picture 30-013-0 | The starting point: Chapter 29’s TaskFlow, in a new repository. Real output - .NET SDK 10.0.114 - in a copy of ch29/code $ git init -b main git add -A git commit -m 'TaskFlow at the end of Chapter 29' git log --oneline 574f1f5 TaskFlow at the end of Chapter 29 $ dotnet test Passed! - Failed: 0, Passed: 30, Skipped: 0, Total: 30, Duration: 10 s - TaskFlow.Tests.dll (net10.0)}}

Here’s the real starting point. I copied Chapter 29’s TaskFlow into a new folder, and made it a Git repository, with one commit: TaskFlow at the end of Chapter 29. Git init, `-b` main, names the first branch main. And before changing anything, I ran the tests. 30 passed. That’s the rule before starting any feature: make sure everything works now. Otherwise, when something breaks later, you can’t tell whether you broke it, or it was already broken.

## Planning the feature {: data-t="821" }

### Two ways to start

{{picture 30-014-0 | Two ways to start. Straight to the code Plan first, briefly 'I'll figure it out as I go' half an hour, on paper @ questions answered in a hurry, mid-code e@ auser story: who, what, why e 'done' means 'it runs on my machine' @ acceptance criteria: how we'll know it's done @ security remembered at the end, or never e@ adesign: data, addresses, rules @ big changes that are hard to review @ small steps, each one tested P…}}

There are two ways to start a feature. Straight to the code. It feels fast. But questions get answered in a hurry, in the middle of typing. Done means it runs on my machine. Security gets remembered at the end, or never. And the result arrives as one big change that nobody can review properly. Or: plan first, briefly. Half an hour, on paper. A user story that says who wants what, and why. Acceptance criteria that say how we’ll know it’s done.

A design for the data, the addresses and the rules. And a list of small steps, each one tested. Planning isn’t paperwork. It’s deciding the hard questions, like who may see a step, while changing your mind costs nothing but an eraser.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-015-0 | CHECKPOINT - PAUSE AND THINK. When is the cheapest moment to change your mind about who may see a step? A) After deploying rB During code review rc) While planning, on paper D When a user complains}}

A checkpoint. When is the cheapest moment to change your mind about who may see a step?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-015-2 | CHECKPOINT - PAUSE AND THINK. When is the cheapest moment to change your mind about who may see a step? A) After deploying rB During code review © When a user complains Changes cost more the later they happen.}}

C. While planning, on paper. In code review, it means rewriting code. After deploying, it may mean a migration, a security incident, and an apology.

</details>

### The user story

{{picture 30-016-0 | The user story. As a TaskFlow user, I want to break a task into checklist steps, so that I can see my progress on big tasks. Who: what: why. The 'why' decides what matters: progress must be visible at a glance.}}

Step one: a user story. It’s one sentence, with three parts. As a TaskFlow user: who. I want to break a task into checklist steps: what. So that I can see my progress on big tasks: why. The why is the most important part, because it decides what matters. Ana’s why is progress. So seeing progress at a glance, on the task list, isn’t a nice extra: it’s the point of the feature. Without the why, you might build steps and forget the progress entirely.

### Who else does this feature affect?

{{picture 30-017-0 | Who else does this feature affect?. Ana Every other user wants steps and visible progress must never see or change Ana's steps: privacy Programs using the API People using screen readers need the same feature, and answers that need to know which steps are done without don't change shape seeing a crossed-out line}}

A story names one person. But a feature affects more people than the one who asked. Listing them early turns into acceptance criteria. Ana, who asked: steps, and visible progress. Every other user, who must never see or change Ana’s steps. Nobody asked for privacy; everybody expects it. Programs that use the API, which need the same feature, and answers whose shape doesn’t change under them. And people who use screen readers, who need to know which steps are done without seeing a line through the text. Each card became at least one criterion.

### Acceptance criteria: how we’ll know it’s done

{{picture 30-018-0 | Acceptance criteria: how we’ll know it’s done. On a task's page, I can add a step: 1 to 120 characters I can tick and untick a step; a ticked step looks done, to everyone I can remove a step The task list shows '2 of 4 steps done' for tasks with steps Programs can do all of this through the API Nobody else can see, tick or remove my steps Deleting a task deletes its steps}}

Step two: acceptance criteria. Each one is a sentence you can check with a yes or a no. When all of them are yes, the feature is done. Not before, and, just as important, not after: no gold plating. One. On a task’s page, I can add a step, of one to 120 characters. Notice the numbers: a criterion without limits can’t be tested. Two. I can tick and untick a step, and a ticked step looks done, to everyone. To everyone includes people who use a screen reader. Three. I can remove a step. Four.

The task list shows two of four steps done, for tasks that have steps. That’s the why from the story. Five. Programs can do all of this through the API. Six. Nobody else can see, tick or remove my steps. Seven. Deleting a task deletes its steps. Nobody asked for that one. But someone had to think of it: otherwise, the database would fill up with steps that belong to nothing.

### Vague or testable?

{{picture 30-019-0 | Vague or testable?. Vague Testable can't be checked yes or no 'Steps should be easy to add' 'On a task's page, I can add a step' 'It should be secure' 'Nobody else can see, tick or remove my steps' 'Show progress somehow' 'The list shows '2 of 4 steps done'' 'Text shouldn't be too long' '1 to 120 characters' If you can't imagine the test, the criterion isn't finished yet.}}

{{picture 30-019-1 | CHECKPOINT - PAUSE AND THINK. Which of these is a testable acceptance criterion? A) 'The checklist should feel fast' BY 'Deleting a task deletes its steps' rc) 'Steps should look nice' D 'Users will like it'}}

What makes a good acceptance criterion? Compare these. On the left, vague wishes. Easy to add: easy for whom? Secure: against what? Show progress somehow. Not too long. None of these can be answered with a yes or a no. On the right, the same wishes, made testable. Each one could become an automated test, and in this chapter, each one does. A simple rule: if you can’t imagine the test, the criterion isn’t finished yet.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-020-0 | CHECKPOINT - PAUSE AND THINK. Which of these is a testable acceptance criterion? A) 'The checklist should feel fast' rc) 'Steps should look nice' D 'Users will like it' It has a clear yes/no answer, and a test can check the database.}}

A checkpoint. Which of these is a testable acceptance criterion?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Deleting a task deletes its steps. You can check it: delete a task, then count its steps in the database. Feel fast, look nice, users will like it: all good goals, but nobody can say yes or no to them without more detail.

</details>

### Design: the Steps table

{{picture 30-021-0 | Design: the Steps table. Column Type Rule Why Id INTEGER primary key to find one step Text TEXT required, at most 120 criterion 1 characters Done INTEGER (0/1) false at first criterion 2 Position INTEGER 1, 2, 3... in the order added steps stay in order foreign key > Tasks, ON TaskItemId INTEGER DELETE CASCADE criteria 6 and 7}}

Step three: the design. First, the data. A new table, Steps, with five columns. This is Chapter 22’s table design, done before writing any C#. Id, the primary key, to find one step. Text: required, at most 120 characters, from criterion one. Done: true or false. SQLite has no true or false type, so it stores zero or one. Position: one, two, three, in the order the steps were added, so they always come back in the same order.

A database table has no order of its own. Without an order by, rows can come back in any order. And Task Item Id: a foreign key, pointing at the task the step belongs to. It makes ownership possible: a step is mine if its task is mine. And on delete cascade means: when the task is deleted, the database deletes its steps too. Criterion seven, handled by the database itself.

### TaskFlow’s tables, after this feature

{{picture 30-022-0 | TaskFlow’s tables, after this feature. Users Tasks Id, Email, DisplayName, PasswordHash... ..., UserId > Users, Projectid > Projects Projects Steps (new) Name, UserId > Users Text, Done, Position, TaskItemId > Tasks}}

Here’s how the new table fits with the others. Four tables now. Users, from Chapter 25. Tasks, each with a user id, pointing at its owner, and an optional project id. And the new Steps table, each step pointing at its task. Notice what that gives us: to know who owns a step, follow the arrows. Step, to task, to user. That’s exactly what My Steps does, in one join. And Projects, which also belong to users, and group tasks.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-023-0 | CHECKPOINT - PAUSE AND THINK. Why not give Steps its own UserId column too? A) SQLite can't 0 The owner is already known through the task; storing it twice lets the two disagree rc) It would be slower to read D It's required}}

A checkpoint. Why not give each step its own user id column too?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-023-2 | CHECKPOINT - PAUSE AND THINK. Why not give Steps its own UserId column too? The owner is already known through the A) SQLite can't Oo task; storing it twice lets the two disagree rc) It would be slower to read D It's required One fact in one place: no chance of a step whose owner differs from its task's.}}

B. The owner is already known through the task. Storing it twice creates a chance for the two to disagree: a step owned by Ben, on Ana’s task. Keeping one fact in one place is a basic rule of database design, from Chapter 22.

</details>

### Why not just a text column on Tasks?

{{picture 30-024-0 | Why not just a text column on Tasks?. Steps inside Tasks.Notes A Steps table '[x] Buy boxes; [ ] Pack books' one row per step ®@ no migration needed @ one small migration e ticking = rewriting the whole text e ticking = changing one value e counting = parsing text, in C# @ counting = the database, or a list e the API can't address one step e /api/tasks/3/steps/7: one step}}

Was a new table really necessary? Here’s the alternative a hurried developer might choose. Put the steps inside the task’s notes, as text, with a mark for done. No migration needed. But ticking one step means rewriting the whole text. Counting means parsing text in C#. And the API can’t point at one step. A table: one small migration. Ticking changes one value in one row. Counting is easy. And every step has its own address.

A rule of thumb: if you’ll want to change, count, or address the parts one by one, they deserve their own rows.

### Design: the addresses

{{picture 30-025-0 | Design: the addresses. Request Does Answers POST /tasks/3/steps add a step (form) 302 > /tasks/3#steps POST /tasks/3/steps/7/toggle tick or untick (form) 302 > /tasks/3#steps POST /tasks/3/steps/7/delete remove (form) 302 > /tasks/3#steps GET /api/tasks/3/steps the list, as JSON 200 - 404 POST /api/tasks/3/steps add, as JSON 201-400 - 404 POST /api/tasks/3/steps/7/toggle tick or untick 200 - 404 remove 204 - 404 DELE…}}

Next, the addresses. Every one starts with the task: `/tasks/3/steps`. A step is always reached through its task. That makes the ownership rule simple: check the task. For the pages: post to `/tasks/3/steps` adds a step. The answer is a redirect back to the task’s page. The `#steps` at the end is a fragment: the browser scrolls to the element whose id is steps, the checklist. Post to `/steps/7/toggle` ticks or unticks step seven. Posts, never gets, because they change data, as you learned in Chapter 24.

And `/delete` removes it. For the API, the same feature, in Chapter 26’s style: get the list, 200 or 404 if there’s no such task. Post a new step: 201 created, 400 for invalid text, 404 for no such task. Toggle: 200 with the step’s new state. And delete: 204 no content. And for someone else’s task or step, always 404 never 403: we don’t even confirm that it exists.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-026-0 | CHECKPOINT - PAUSE AND THINK. Ben asks for a step on Ana's task. Why answer 404 rather than 403 Forbidden? A) 404 is faster © 403 isn't allowed in APIs D Browsers can't show 403 Don't reveal what exists to someone who may not see it.}}

A checkpoint. Ben asks for a step on Ana’s task. Why answer 404 rather than 403 forbidden?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. 403 would say: this exists, but it isn’t yours. That’s information. Ben could try every number, and learn how many tasks and steps exist. 404 says the same as for an id that really doesn’t exist: nothing.

</details>

### Design decisions, and why

{{picture 30-027-0 | Design decisions, and why. | A separate StepsController: TasksController is big enough Forms with buttons: the checklist works without JavaScript Steps reached through their task: ownership = 'is the task mine?' Someone else's step: 404, like Chapter 25's tasks Validation in one class, StepInput: used by the pages and the API}}

A few more decisions, each with its reason. Writing down the reason is what makes a decision reviewable. A separate controller, `StepsController`. `TasksController` already has ten actions; the checklist is a separate job. Each tick is a small form with a button, so the checklist works without JavaScript: on old phones, with scripts blocked, and for anything that can’t run JavaScript. It also needs no changes to the content security policy. Steps are reached through their task, so ownership means one question: is the task mine?

For someone else’s step: 404, exactly like tasks in Chapter 25. And validation lives in one class, `StepInput`, used by both the pages and the API. One rule, written once.

### One controller or two?

{{picture 30-028-0 | One controller or two?. Add actions to TasksController A new StepsController everything about tasks in one place one job per class @ nonew class @ small, easy to read e one file grows to 13 actions @ only the services it needs e its constructor gets yet another service e its own route prefix e harder to read and review e but: shares a view with TasksController}}

Here’s one decision worth looking at in detail: one controller, or two? Adding the actions to `TasksController`: no new class, but one file grows to more than a dozen actions, with yet another service in its constructor. A new `StepsController`: small, with only the services it needs, and its own route prefix. But it has to share a view, the task’s page, with `TasksController`. I chose the second. Every design has a cost, and this one’s cost will appear in the case study, twice. Good design doesn’t mean no costs; it means costs you can see and handle.

### Sketching the screen first

{{picture 30-029-0 | Sketching the screen first. Task's page: a 'Checklist' section Each step: one row heading, progress, the steps, the add form [tick button] text [Remove] Task list Invalid text '2 of 4 steps done' under the title same page, message under the box}}

Before code, a quick sketch of the screens. On paper is fine. It answers questions that are surprisingly hard to answer in code: where does it go, and what does it look like when something’s wrong? On the task’s page, a new section, called checklist: a heading, the progress, the steps, and the add form, in that order. Each step is one row: a tick button, the text, and a remove button at the far end.

If the text is invalid: the same page, with a message under the box. Deciding this early is what led to the add action showing the details view, and, later, to two of the case study’s problems. And on the task list, one small line under the title. A sketch like this takes five minutes, and a colleague, or Ana herself, can say this is what I meant, before anything is built.

### Out of scope — for now

{{picture 30-030-0 | Out of scope — for now. Not in this feature: reordering steps, editing a step's text, sharing a checklist. Each is a good idea. Each would double the work. Write them down, and ship the small version first.}}

{{picture 30-030-1 | CHECKPOINT - PAUSE AND THINK. Halfway through, you think: 'Reordering would be easy to add now.' What should you do? Write it down for later, and finish the A) Add it: it's easy agreed scope c) Start over with a bigger plan © Askcit}}

Just as important: what we’re not building. No reordering steps by dragging them. No editing a step’s text. No sharing a checklist with a colleague. Each of these is a good idea. Each would double the work, and delay the part Ana actually asked for. So: write them down, as future ideas, and ship the small version first. Real users, using the small version, will tell you which of these ideas they actually need. Two of them are exercises at the end of this chapter.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-031-0 | CHECKPOINT - PAUSE AND THINK. Halfway through, you think: 'Reordering would be easy to add now.' What should you do? A) Add it: it's easy rc) Start over with a bigger plan © Askcit Scope creep delays the part people asked for.}}

A checkpoint. Halfway through, you think: reordering would be easy to add right now. What should you do?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Write it down, and finish what was agreed. Easy additions are how features double in size and arrive late. In this chapter, reordering became an exercise, done separately, with its own tests.

{{picture 30-032-0 | The order of work: small, tested steps. Sa Ce a SS eS a -e}}

And the plan of work: small steps, from the bottom layer up, each one committed when it works. The data first, because everything else depends on it. Then the one piece of pure logic, the progress text, test first. The repository, with the ownership rule. The pages. The API. Integration tests: the acceptance criteria, written as code. Review and merge. And deploy, with a backup first.

</details>

### A branch for the feature

{{picture 30-033-0 | A branch for the feature. Real output - .NET SDK 10.0.114 - in the repository $ git switch -c feature/checklist Switched to a new branch 'feature/checklist'}}

One last thing before coding: a branch. Git switch dash c creates a branch called `feature/checklist`, and switches to it. From now on, every commit goes on this branch. Main stays exactly as it was, working, until the feature is finished and reviewed. If something urgent comes up, say a bug on the live site, you can switch back to main, fix it there, and come back to your branch later. Your half-finished feature never gets in the way.

### The Git commands of this chapter

{{picture 30-034-0 | The Git commands of this chapter. create a branch and move to it git switch -c feature/checklist git status --short what changed: M modified, ?? new git diff -U1 <file> the exact lines changed, before committing git add -A; git commit -m '...' save a snapshot, with a message the branch's commits git log --oneline main..feature/checklist git merge --no-ff feature/checklist join the branch to main, with a merge commit}}

Here are all the Git commands this chapter uses, in the order you’ll meet them. All of them were introduced in Chapter 28. Git switch `-c`: create a branch, and move to it. Git status, short: what’s changed, in one letter per file. Git diff: the exact lines, before you commit. Git add, and git commit: save a snapshot with a message. Git log, with two dots: the commits on the branch that main doesn’t have. And git merge, no fast forward: join the branch back to main.
