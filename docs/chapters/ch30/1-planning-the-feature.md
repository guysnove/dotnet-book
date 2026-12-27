---
chapter: 30
lesson: 1
---

# Planning the feature

## A motivating example {: data-t="201" }

### A motivating example: “Pack the old office”

> **Ana’s task is too big to finish in one go. She wants to break it into steps.**
>
> Buy boxes, pack books, label every box, book the van. And see “2 of 4 steps done”.

Here’s the request that starts this chapter. Ana uses TaskFlow every day. She has a task: “Pack the old office”. It’s due in six days, and it’s far too big to do in one go. Today, all TaskFlow can tell her is “not done”. That’s not very encouraging after a whole afternoon of packing. She asks for a checklist: break the task into steps, buy boxes, pack books, label every box, book the van. Tick each one off.

And on her task list, see her progress at a glance: “2 of 4 steps done”. It sounds small. But to build it properly, you’ll touch the database, the pages, the API, the security rules, the tests, Git and the server. That’s why it’s the perfect capstone.

### The plan for this chapter

1. **Looking back:** TaskFlow so far.
2. **Planning:** story, criteria, design.
3. **The data:** entity, migration.
4. **Logic, test first:** unit test, repository.
5. **Pages and API:** for people and programs.
6. **Case study, tests:** what they found.
7. **Git and review:** branch, commits, merge.
8. **Deploying the upgrade:** backup, migrate, roll back.
9. **Where next:** after this book.

Here’s the plan. First, a look back at TaskFlow: how it grew over the book, and how its parts fit together. Then planning: what exactly are we building, and how will we know it’s done? The data: a new table, and a migration. The logic, with a test written first, and a repository that only ever shows you your own data. The pages, for people, and the API, for programs. The case study: the integration tests, and the three real problems they found. Git: the branch, the commits, a review, and the merge. Deploying the upgrade to a server that already has users and data. And finally, where to go after this book.

### How to get the most from this chapter

> **Build the feature yourself, in a copy of Chapter 29’s TaskFlow, as you read.**
>
> Pause after each step. Compare your code with code/30. Your own mistakes will teach you more than mine.

A suggestion for this chapter. Don’t just read it: build the feature yourself, in a copy of Chapter 29’s TaskFlow, step by step.

<details class="answer" markdown="1"><summary>Show the answer</summary>

When something doesn’t work, compare your code with the finished version in the `code/30` folder. And don’t be discouraged by mistakes. You’ll see that I made several. Your own mistakes, found and fixed, will teach you more than anything I can show you.

</details>

## Looking back {: data-t="346" }

### Where you started

> **Chapter 1: what is a computer? Chapter 29: a secure web app, tested, deployed.**
>
> Chapters 1–16 gave you the foundations: computers, the web, C#, HTML, CSS, JavaScript and .NET.

Before we build, let’s look back, because it’s worth seeing how far you’ve come. In Chapter 1, the question was: what is a computer? By Chapter 29, you were deploying a secure web application, with accounts, a database, an API and 30 automated tests, behind a reverse proxy. The first 16 chapters gave you the foundations: how computers and the internet work, the C# language, from variables to classes, HTML, CSS and JavaScript for the browser, and an introduction to .NET. Then, in Chapter 17, TaskFlow was born.

### How TaskFlow grew (1): Chapters 17-23

| Chapter | What TaskFlow gained |
| --- | --- |
| 17 · First web app | MVC: the task list, a task’s page, the add form, the Done button |
| 18 · Routing | clean addresses like /tasks/3, route constraints, a friendly 404 page |
| 19 · Forms and validation | TaskInput, model binding, validation messages, the edit form |
| 20 · Reusable interfaces | partial views, the priority tag helper, the overdue view component |
| 21 · Architecture | ITaskRepository, dependency injection, TimeProvider, settings, middleware, logging |
| 22 · SQL | the Tasks table, designed and queried in SQL |
| 23 · Entity Framework Core | SQLite, migrations, EfTaskRepository: tasks survive a restart |

Here’s how TaskFlow grew, chapter by chapter. Chapter 17: the first version. A list of tasks, a page for each task, a form to add one, and a Done button, with the model view controller pattern. Chapter 18, routing: clean addresses like `/tasks/3`, constraints so that `/tasks/abc` never reaches your code, and a friendly “not found” page. Chapter 19: forms that bind to a model, `TaskInput`, with validation messages, and the edit form. Chapter 20: pieces you can reuse. Partial views, a tag helper for priorities, and a view component that counts overdue tasks. Chapter 21, architecture: the repository interface, dependency injection, a clock you can replace, settings, middleware, and logging. Chapter 22: SQL, where you designed the Tasks table by hand. And Chapter 23: Entity Framework Core and SQLite. Tasks finally survived a restart.

### How TaskFlow grew (2): Chapters 24-29

| Chapter | What TaskFlow gained |
| --- | --- |
| 24 · CRUD | projects, delete pages, a Version number that catches two people editing at once |
| 25 · Accounts | registering, signing in, hashed passwords; everyone sees only their own tasks |
| 26 · Web API | /api/tasks: JSON for programs; the Quick list, built with JavaScript |
| 27 · Security | security headers, a Content Security Policy, rate limits |
| 28 · Testing and Git | 30 automated tests, a Git history, continuous integration |
| 29 · Deploying | Production settings, forwarded headers, keys that survive restarts |
| 30 · Capstone | checklists: one feature, through every layer |

And the second half. Chapter 24: the full set of create, read, update and delete. Projects, delete pages, and a version number that notices when two people edit the same task. Chapter 25: accounts. Registering, signing in, passwords stored as hashes, and the rule that everyone sees only their own tasks. Chapter 26: the JSON API, and the quick list, a page built with JavaScript that talks to it. Chapter 27, security: headers, a content security policy, and rate limits. Chapter 28: 30 automated tests, a Git history, and continuous integration. Chapter 29: deploying, with production settings, forwarded headers, and data protection keys that survive a restart. And now, checklists. One feature, through every one of those layers.

### The foundations, inside this feature

| Chapters | Foundation | Where it appears in checklists |
| --- | --- | --- |
| 5–9 | C#: types, decisions, loops, methods, collections | `StepProgress()`: a list, `Count()`, a condition, a string |
| 10 | classes, objects, debugging | TaskStep, StepInput, StepDto; reading a stack trace |
| 11–12 | HTML and forms | every tick is a `<form method="post">` with one `<button>` |
| 13–14 | CSS, accessibility | a crossed-out step; aria-pressed; visually hidden names |
| 15 | JavaScript | not needed: the checklist works without it (and the API is ready for it) |

The first 16 chapters may feel far away, so here’s where their foundations appear inside this one feature. Chapters 5 to 9, C# itself: `StepProgress` is a list, a count with a condition, a decision and a string. Nothing more. Chapter 10, classes and objects: `TaskStep`, `StepInput` and `StepDto` are three small classes, each with one job. And debugging: you’ll read stack traces in the case study. Chapters 11 and 12, HTML and forms: every tick is a form, with the POST method, and one button. Chapters 13 and 14, CSS and accessibility: a crossed-out step, and buttons whose names make sense to a screen reader.

And Chapter 15, JavaScript: this time, deliberately not needed. The checklist works without it, and the API is ready for anyone who wants to add it.

### One request, through every layer

1. **Browser or program:** a form, a link, or `fetch()`.
2. **Middleware pipeline:** headers, sign-in, limits.
3. **Routing → controller:** TasksController, TasksApiController.
4. **Repository:** ITaskRepository, only my data.
5. **EF Core → SQLite:** DbContext, migrations.
6. **View or JSON:** Razor + partials, or a DTO.

Here’s TaskFlow’s architecture, as the path of one request. Keep this picture in mind: the new feature will add something to almost every box. A request starts in a browser, from a form or a link, or in a program, with `fetch`. It passes through the middleware pipeline: forwarded headers, security headers, authentication, which reads the sign-in cookie, authorization and the rate limiter. Routing chooses a controller action: one for pages, or one for the API.

The controller asks a repository for data. The repository’s rule since Chapter 25: every query starts from the signed-in user’s own data. The repository uses Entity Framework Core, which writes the SQL and talks to SQLite. Migrations keep the database’s tables in step with the classes. And the answer goes back: a Razor view, built from partial views, for people, or JSON, built from a data transfer object, for programs.

### Where each layer lives

| Layer | Folder | For checklists, we’ll add… |
| --- | --- | --- |
| Data model | Models, Data, Migrations | TaskStep, its configuration, a migration |
| Data access | Services | IStepRepository, EfStepRepository |
| Pages | Controllers, Views/Tasks | StepsController, _Steps and _AddStep partials |
| API | Api | StepsApiController, StepDto |
| Tests | TaskFlow.Tests | StepProgressTests, StepsTests |
| Settings, startup | Program.cs | one registration line (and one surprise) |

And here’s where each layer lives in the project, with what we’ll add for checklists. Planning at this level, before typing, tells you how big the work is. The data model: a new class, `TaskStep`, its configuration in the `DbContext`, and a migration. Data access: a new repository, with its interface. Pages: a new controller for the checklist forms, and two partial views. The API: a second API controller, and a data transfer object. Tests: unit tests for the progress text, and integration tests for everything else.

And `Program.cs`: one line, to register the repository. Plus one surprise change that the tests forced on us, which you’ll meet in the case study.

### Quick check

{{ask ch30-q11}}

### The starting point: Chapter 29’s TaskFlow, in a new repository

```text
$ git init -b main
$ git add -A
$ git commit -m "TaskFlow at the end of Chapter 29"
$ git log --oneline
574f1f5 TaskFlow at the end of Chapter 29
$ dotnet test
Passed!  - Failed:     0, Passed:    30, Skipped:     0, Total:    30, Duration: 10 s - TaskFlow.Tests.dll (net10.0)
```

Here’s the real starting point. I copied Chapter 29’s TaskFlow into a new folder, and made it a Git repository, with one commit, called “TaskFlow at the end of Chapter 29”. `git init -b main` names the first branch `main`. And before changing anything, I ran the tests. 30 passed. That’s the rule before starting any feature: make sure everything works now. Otherwise, when something breaks later, you can’t tell whether you broke it, or it was already broken.

## Planning the feature {: data-t="821" }

### Two ways to start

| What to compare | Straight to the code | Plan first, briefly |
| --- | --- | --- |
| The idea | “I’ll figure it out as I go” | half an hour, on paper |
| Questions | answered in a hurry, mid-code | a user story: who, what, why |
| “Done” means | “it runs on my machine” | acceptance criteria: how we’ll know it’s done |
| Security | remembered at the end, or never | in the design: data, addresses, rules |
| Changes | big, and hard to review | small steps, each one tested |

Planning isn’t paperwork. It’s deciding the hard questions while they’re still cheap to change.

There are two ways to start a feature. Straight to the code. It feels fast. But questions get answered in a hurry, in the middle of typing. “Done” means “it runs on my machine”. Security gets remembered at the end, or never. And the result arrives as one big change that nobody can review properly. Or: plan first, briefly. Half an hour, on paper. A user story that says who wants what, and why. Acceptance criteria that say how we’ll know it’s done.

A design for the data, the addresses and the rules. And a list of small steps, each one tested. Planning isn’t paperwork. It’s deciding the hard questions, like who may see a step, while changing your mind costs nothing but an eraser.

### Quick check

{{ask ch30-q12}}

### The user story

> **As a TaskFlow user, I want to break a task into checklist steps, so that I can see my progress on big tasks.**
>
> Who, what, why. The “why” decides what matters: progress must be visible at a glance.

Step one: a user story. It’s one sentence, with three parts. As a TaskFlow user: who. I want to break a task into checklist steps: what. So that I can see my progress on big tasks: why. The why is the most important part, because it decides what matters. Ana’s why is progress. So seeing progress at a glance, on the task list, isn’t a nice extra: it’s the point of the feature. Without the why, you might build steps and forget the progress entirely.

### Who else does this feature affect?

| Who | What the feature means for them |
| --- | --- |
| Ana | wants steps and visible progress |
| Every other user | must never see or change Ana’s steps: privacy |
| Programs using the API | need the same feature, and answers that don’t change shape |
| People using screen readers | need to know which steps are done without seeing a crossed-out line |

A story names one person. But a feature affects more people than the one who asked. Listing them early turns into acceptance criteria. Ana, who asked: steps, and visible progress. Every other user, who must never see or change Ana’s steps. Nobody asked for privacy; everybody expects it. Programs that use the API, which need the same feature, and answers whose shape doesn’t change under them. And people who use screen readers, who need to know which steps are done without seeing a line through the text. Each card became at least one criterion.

### Acceptance criteria: how we’ll know it’s done

1. On a task’s page, I can add a step: 1 to 120 characters
2. I can tick and untick a step; a ticked step looks done, to everyone
3. I can remove a step
4. The task list shows “2 of 4 steps done” for tasks with steps
5. Programs can do all of this through the API
6. Nobody else can see, tick or remove my steps
7. Deleting a task deletes its steps

Step two: acceptance criteria. Each one is a sentence you can check with a yes or a no. When all of them are yes, the feature is done. Not before, and, just as important, not after: no gold plating. One. On a task’s page, I can add a step, of one to 120 characters. Notice the numbers: a criterion without limits can’t be tested. Two. I can tick and untick a step, and a ticked step looks done, to everyone. To everyone includes people who use a screen reader. Three. I can remove a step. Four.

The task list shows “2 of 4 steps done”, for tasks that have steps. That’s the why from the story. Five. Programs can do all of this through the API. Six. Nobody else can see, tick or remove my steps. Seven. Deleting a task deletes its steps. Nobody asked for that one. But someone had to think of it: otherwise, the database would fill up with steps that belong to nothing.

### Vague or testable?

| Vague: can’t be checked | Testable: yes or no |
| --- | --- |
| “Steps should be easy to add” | “On a task’s page, I can add a step” |
| “It should be secure” | “Nobody else can see, tick or remove my steps” |
| “Show progress somehow” | “The list shows ‘2 of 4 steps done’” |
| “Text shouldn’t be too long” | “1 to 120 characters” |

If you can’t imagine the test, the criterion isn’t finished yet.

What makes a good acceptance criterion? Compare these. First, vague wishes. “Easy to add”: easy for whom? “Secure”: against what? “Show progress somehow.” “Not too long.” None of these can be answered with a yes or a no. Then the same wishes, made testable. Each one could become an automated test. In this chapter, all but one do. The missing test is one of your exercises. A simple rule: if you can’t imagine the test, the criterion isn’t finished yet.

### Quick check

{{ask ch30-q13}}

### Design: the Steps table

| Column | Type | Rule | Why |
| --- | --- | --- | --- |
| Id | INTEGER | primary key | to find one step |
| Text | TEXT | required, at most 120 characters | criterion 1 |
| Done | INTEGER (0/1) | false at first | criterion 2 |
| Position | INTEGER | 1, 2, 3… in the order added | steps stay in order |
| TaskItemId | INTEGER | foreign key → Tasks, ON DELETE CASCADE | criteria 6 and 7 |

Step three: the design. First, the data. A new table, `Steps`, with five columns. This is Chapter 22’s table design, done before writing any C#. `Id`, the primary key, to find one step. `Text`: required, at most 120 characters, from criterion one. `Done`: true or false. SQLite has no true or false type, so it stores 0 or 1. `Position`: 1, 2, 3, in the order the steps were added, so they always come back in the same order.

A database table has no order of its own. Without an `ORDER BY`, rows can come back in any order. And `TaskItemId`: a foreign key, pointing at the task the step belongs to. It makes ownership possible: a step is mine if its task is mine. And `ON DELETE CASCADE` means: when the task is deleted, the database deletes its steps too. Criterion seven, handled by the database itself.

### TaskFlow’s tables, after this feature

{{picture 30-022-0 | A diagram of TaskFlow’s tables. Users has Id, Email, DisplayName and PasswordHash. Tasks points to Users with UserId, and to Projects with ProjectId. Projects has Name, and points to Users. The new table Steps has Text, Done and Position, and points to Tasks with TaskItemId.}}

Here’s how the new table fits with the others. Four tables now. Users, from Chapter 25. Tasks, each with a user id, pointing at its owner, and an optional project id. And the new Steps table, each step pointing at its task. Notice what that gives us: to know who owns a step, follow the arrows. Step, to task, to user. That’s exactly what `MySteps`, a method you’ll write soon, does in one join. And Projects, which also belong to users, and group tasks.

### Quick check

{{ask ch30-q14}}

### Why not just a text column on Tasks?

| What to compare | Steps inside Tasks.Notes | A Steps table |
| --- | --- | --- |
| What it looks like | “[x] Buy boxes; [ ] Pack books” | one row per step |
| Migration | none needed | one small migration |
| Ticking | rewriting the whole text | changing one value |
| Counting | parsing text, in C# | the database, or a list |
| The API | can’t address one step | /api/tasks/3/steps/7 is one step |

A rule of thumb: if you’ll want to change, count or address the parts one by one, they deserve their own rows.

Was a new table really necessary? Here’s the alternative a hurried developer might choose. Put the steps inside the task’s notes, as text, with a mark for done. No migration needed. But ticking one step means rewriting the whole text. Counting means parsing text in C#. And the API can’t point at one step. A table: one small migration. Ticking changes one value in one row. Counting is easy. And every step has its own address.

A rule of thumb: if you’ll want to change, count, or address the parts one by one, they deserve their own rows.

### Design: the addresses

| Request | Does | Answers |
| --- | --- | --- |
| `POST /tasks/3/steps` | add a step (form) | 302 → /tasks/3#steps |
| `POST /tasks/3/steps/7/toggle` | tick or untick (form) | 302 → /tasks/3#steps |
| `POST /tasks/3/steps/7/delete` | remove (form) | 302 → /tasks/3#steps |
| `GET /api/tasks/3/steps` | the list, as JSON | 200 or 404 |
| `POST /api/tasks/3/steps` | add, as JSON | 201, 400 or 404 |
| `POST /api/tasks/3/steps/7/toggle` | tick or untick | 200 or 404 |
| `DELETE /api/tasks/3/steps/7` | remove | 204 or 404 |

Next, the addresses. Every one starts with the task: `/tasks/3/steps`. A step is always reached through its task. That makes the ownership rule simple: check the task. For the pages: a POST to `/tasks/3/steps` adds a step. The answer is a redirect back to the task’s page. The `#steps` at the end is a fragment: the browser scrolls to the element whose id is `steps`, the checklist. A POST to `/tasks/3/steps/7/toggle` ticks or unticks step 7. Always POST, never GET, because they change data, as you learned in Chapter 24.

And `/tasks/3/steps/7/delete` removes it. For the API, the same feature, in Chapter 26’s style: GET the list: 200, or 404 if there’s no such task. POST a new step: 201 Created, 400 for invalid text, 404 for no such task. Toggle: 200, with the step’s new state. And DELETE: 204 No Content. And for someone else’s task or step, always 404, never 403: we don’t even confirm that it exists.

### Quick check

{{ask ch30-q15}}

### Design decisions, and why

- A separate StepsController: TasksController is big enough.
- Forms with buttons: the checklist works without JavaScript.
- Steps reached through their task: ownership = “is the task mine?”
- Someone else’s step: 404, like Chapter 25’s tasks.
- Validation in one class, StepInput: used by the pages and the API.

A few more decisions, each with its reason. Writing down the reason is what makes a decision reviewable. A separate controller, `StepsController`. `TasksController` already has ten actions; the checklist is a separate job. Each tick is a small form with a button, so the checklist works without JavaScript: on old phones, with scripts blocked, and for anything that can’t run JavaScript. It also needs no changes to the content security policy. Steps are reached through their task, so ownership means one question: is the task mine?

For someone else’s step: 404, exactly like tasks in Chapter 25. And validation lives in one class, `StepInput`, used by both the pages and the API. One rule, written once.

### One controller or two?

| What to compare | Add actions to TasksController | A new StepsController |
| --- | --- | --- |
| The idea | everything about tasks in one place | one job per class |
| Size | no new class, but one file grows to 13 actions | small, easy to read |
| Services | its constructor gets yet another one | only those it needs |
| Addresses | mixed with the others | its own route prefix |
| The cost | harder to read and review | it shares a view with TasksController |

Every design has a cost. The cost of the second option will appear in the case study.

Here’s one decision worth looking at in detail: one controller, or two? Adding the actions to `TasksController`: no new class, but one file grows to more than a dozen actions, with yet another service in its constructor. A new `StepsController`: small, with only the services it needs, and its own route prefix. But it has to share a view, the task’s page, with `TasksController`. I chose the second. Every design has a cost, and this one’s cost will appear in the case study, twice. Good design doesn’t mean no costs; it means costs you can see and handle.

### Sketching the screen first

1. **Task’s page, a “Checklist” section:** heading, progress, the steps, the add form.
2. **Each step is one row:** a tick button, the text, and Remove.
3. **Invalid text:** the same page, with a message under the box.
4. **Task list:** “2 of 4 steps done” under the title.

Before code, a quick sketch of the screens. On paper is fine. It answers questions that are surprisingly hard to answer in code: where does it go, and what does it look like when something’s wrong? On the task’s page, a new section, called “Checklist”: a heading, the progress, the steps, and the add form, in that order. Each step is one row: a tick button, the text, and a remove button at the far end.

If the text is invalid: the same page, with a message under the box. Deciding this early is what led to the add action showing the details view, and, later, to two of the case study’s problems. And on the task list, one small line under the title. A sketch like this takes five minutes, and a colleague, or Ana herself, can say “this is what I meant” before anything is built.

### Out of scope — for now

> **Not in this feature: reordering steps, editing a step’s text, sharing a checklist.**
>
> Each is a good idea. Each would double the work. Write them down, and ship the small version first.

Just as important: what we’re not building. No reordering steps by dragging them. No editing a step’s text. No sharing a checklist with a colleague. Each of these is a good idea. Each would double the work, and delay the part Ana actually asked for. So: write them down, as future ideas, and ship the small version first. Real users, using the small version, will tell you which of these ideas they actually need. Two of them are exercises at the end of this chapter.

### Quick check

{{ask ch30-q16}}

### The order of work

1. **Data:** TaskStep + migration.
2. **Logic, test first:** `StepProgress()`.
3. **Repository:** only my steps.
4. **Pages:** StepsController, views.
5. **API:** StepsApiController.
6. **Integration tests:** the criteria, as code.
7. **Review, merge:** Git.
8. **Deploy:** backup first.

And the plan of work: small steps, from the bottom layer up, each one committed when it works. The data first, because everything else depends on it. Then the one piece of pure logic, the progress text, test first. The repository, with the ownership rule. The pages. The API. Integration tests: the acceptance criteria, written as code. Review and merge. And deploy, with a backup first.

### A branch for the feature

```text
$ git switch -c feature/checklist
Switched to a new branch 'feature/checklist'
```

One last thing before coding: a branch. `git switch -c` creates a branch called `feature/checklist`, and switches to it. From now on, every commit goes on this branch. `main` stays exactly as it was, working, until the feature is finished and reviewed. If something urgent comes up, say a bug on the live site, you can switch back to `main`, fix it there, and come back to your branch later. Your half-finished feature never gets in the way.

### The Git commands of this chapter

| Command | What it does |
| --- | --- |
| `git switch -c feature/checklist` | create a branch and move to it |
| `git status --short` | what changed: M modified, ?? new |
| `git diff -U1 <file>` | the exact lines changed, before committing |
| `git add -A`, then `git commit -m "…"` | save a snapshot, with a message |
| `git log --oneline main..feature/checklist` | the branch’s commits |
| `git merge --no-ff feature/checklist` | join the branch to main, with a merge commit |

Here are all the Git commands this chapter uses, in the order you’ll meet them. All of them were introduced in Chapter 28. `git switch -c`: create a branch, and move to it. `git status --short`: what’s changed, in one letter per file. `git diff`: the exact lines, before you commit. `git add`, and `git commit`: save a snapshot with a message. `git log`, with two dots: the commits on the branch that `main` doesn’t have. And `git merge --no-ff`: join the branch back to `main`.
