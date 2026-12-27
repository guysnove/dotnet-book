---
chapter: 26
lesson: 6
---

# Case study: entities in, entities out

### Case study: the shortest API

> **Why not just send the entities, and receive them?**
>
> CaseEntityApi: a copy of TaskFlow with a shorter API. Same requests, very different results.

Time for the case study. When people write their first API, a very common shortcut is to skip the DTO and the input model: send the entities, and receive the entities. It’s shorter. It seems to work in a quick test. Let’s see what really happens. `CaseEntityApi` is a copy of this chapter’s TaskFlow, with one difference: a shorter `TasksApiController`. I sent it the same kinds of requests as the real API, as Ana and as Ben.

### The shortcut: TaskItem in, TaskItem out

{{code 26/CaseEntityApi/Api/TasksApiController.cs 25-41}}

Here’s the shortcut. `GetAll` uses the context directly: tasks where `UserId` is mine, with `Include` for the project, and `ToListAsync`. And it returns the list of `TaskItem` entities, as they are. `Create` takes a `TaskItem` as its parameter. Whatever JSON arrives is copied into a new entity. Add it, save it, return `CreatedAtAction`. Five lines. It compiles, with no warnings. Let’s count what goes wrong.

### Problem 1: the list crashes

```text
$ GET /api/tasks   (signed in as Ana)
500 Internal Server Error
Content-Type: text/plain; charset=utf-8

System.Text.Json.JsonException: A possible object cycle was detected. This can either be due
  to a cycle or if the object depth is larger than the maximum allowed depth of 32. Consider
  using ReferenceHandler.Preserve on JsonSerializerOptions to support cycles. Path:
  $.Project.Tasks.Project.Tasks.Project.Tasks. … .Project.Tasks.Id.
   … (130 more lines: the stack trace)
```

Problem one. Ana asks for her list. 500 Internal Server Error. In Development, the body shows the exception: a `JsonException`. It detected a possible object cycle. Look at the path in the message: `Project`, `Tasks`, `Project`, `Tasks`, and so on. Here’s what happened. The JSON serializer started with the first task, and wrote its `Project`. The project has a `Tasks` list, and EF Core had filled it with the tasks loaded in the same query, because it connects entities it has loaded to each other. Each of those tasks has a `Project`.

And so on, round and round, until the serializer gave up, at a depth of 32. Notice something else: Ben’s list worked, an empty array, because he has no tasks with projects. A quick test with a new account would have passed. That’s how this kind of bug reaches production.

### The error message’s suggestion

> **“Consider using ReferenceHandler.Preserve…”**
>
> That would make the crash go away, and keep every other problem.

The exception message itself suggests a fix: consider using `ReferenceHandler.Preserve`. There’s also an option called `IgnoreCycles`. Both are real settings, which change how the serializer handles loops. `Preserve` writes special `$id` and `$ref` markers into the JSON, so a repeated object can point back to its first copy; `IgnoreCycles` writes `null` where the loop would start. Should you use them here? I’d say no. They make the crash go away, but they don’t remove the user ids, the user objects, or the database’s shape from your answers.

The JSON would also become harder for clients to read. The message is answering the question: how do I serialize this object? The better question is: should I be sending this object at all? A DTO answers that one.

### Problem 2: a task that belongs to nobody

```text
$ POST /api/tasks
  {"title": "Plain task"}
201 Created
Location: http://localhost:5451/api/tasks?id=5

{
  "id": 5,
  "title": "Plain task",
  "priority": "Medium",
  "due": null,
  "done": false,
  "notes": null,
  "createdOn": null,
  "projectId": null,
  "project": null,
  "userId": null,
  "user": null,
  "version": 0
}
```

Problem two. Ana creates a task, “Plain task”, with just a title. 201 Created. It looks fine. But read the body. `userId` is `null`. The entity was saved exactly as it arrived, and nobody set the owner. `createdOn` is `null` too. Those were set by the repository’s `AddAsync`, which this shortcut skipped. Ana will never see this task: her list only shows tasks where `userId` is hers. It exists in the database, and belongs to nobody. Also notice the response: `userId`, `user`, `project`. Database details, sent to every client.

And the `Location` says `/api/tasks?id=5`, because the action named in `CreatedAtAction` has no id in its route. That address runs `GetAll`, which ignores the id: it doesn’t lead to task five.

### Problem 3: a task planted in Ben’s list

```text
$ POST /api/tasks
  {"title": "Surprise from Ana", "userId": 2, "done": true}
201 Created
Location: http://localhost:5451/api/tasks?id=6

{
  "id": 6,
  "title": "Surprise from Ana",
  "priority": "Medium",
  "due": null,
  "done": true,
  "notes": null,
  "createdOn": null,
  "projectId": null,
  "project": null,
  "userId": 2,
  "user": null,
  "version": 0
}
```

Problem three, the most serious. Ana sends a task with two extra fields: a `userId` of 2, and `done` set to true. The answer is 201, with a `userId` of 2, and `done` true.

```text
$ GET /api/tasks   (signed in as Ben)
200 OK

[
  {
    "id": 6,
    "title": "Surprise from Ana",
    "priority": "Medium",
    "due": null,
    "done": true,
    "notes": null,
    "createdOn": null,
    "projectId": null,
    "project": null,
    "userId": 2,
    "user": null,
    "version": 0
  }
]
```

And Ben’s list, which was empty a moment ago: now it contains “Surprise from Ana”, already done. Ana wrote into Ben’s account. With the same trick, she could fill anyone’s list with junk, or with a convincing-looking task containing a link to a fake sign-in page. This is called over-posting, or mass assignment: the client sets fields it should never control, because the server copies everything it receives.

### Problem 4: an id from the client

```text
$ POST /api/tasks
  {"title": "Take over", "id": 1}
500 Internal Server Error
Content-Type: text/plain; charset=utf-8

Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity
  changes. See the inner exception for details.
 ---> Microsoft.Data.Sqlite.SqliteException (0x80004005): SQLite Error 19: 'UNIQUE
   constraint failed: Tasks.Id'.
   … (51 more lines: the stack trace)
```

Problem four. A body that includes an `id` of 1, an id that already exists. 500: a `DbUpdateException`, and inside it, SQLite error 19: the unique constraint on `Tasks.Id` failed. The database refused, which is lucky. But the client caused a server error, the log fills with stack traces, and the response told the client which database we use. A client should never choose an id.

### What 500 tells a client

| In Development | In Production (TaskFlow’s setup) |
| --- | --- |
| the exception’s name and message | TaskFlow’s error page (`UseExceptionHandler`) |
| the stack trace: file names, line numbers | no details |
| useful for you, while building | safe for strangers |

A word about those error bodies. You saw stack traces in the 500 answers. That’s because the case study ran in Development. In Development, the developer exception page shows the exception, which is what you want while building. With a file path, line numbers, and here, the name of the database engine. That’s information an attacker would love. In Production, TaskFlow uses `UseExceptionHandler` instead, as you saw in [Chapter 18](../ch18/5-friendly-error-pages.md), so strangers see no details. Make sure an app you put online really runs as Production.

You’ll do that in Chapter 29. And remember: even with the details hidden, a 500 caused by client input is a bug to fix.

### The damage, in the database

```text
$ SELECT Id, Title, Done, UserId FROM Tasks;
+----+-------------------+------+--------+
| Id |       Title       | Done | UserId |
+----+-------------------+------+--------+
| 1  | Renew licence     | 0    | 1      |
| 2  | Plan team lunch   | 0    | 1      |
| 3  | Write report      | 0    | 1      |
| 4  | Call supplier     | 0    | 1      |
| 5  | Plain task        | 0    |        |
| 6  | Surprise from Ana | 1    | 2      |
+----+-------------------+------+--------+
```

Here’s the database afterwards. Tasks one to four: the sample tasks, Ana’s, user one. Task 5: “Plain task”, with no `UserId`, belonging to nobody. And task 6: “Surprise from Ana”, done, owned by user 2, Ben. Five short lines of code, four real problems.

### Why the shortcut looks fine at first

1. **It compiles:** no warnings.
2. **A new account: `[]`.** The empty list works.
3. **A simple POST: 201.** Looks right.
4. **Tasks with projects:** 500, a cycle.
5. **Extra JSON fields:** planted and orphaned tasks.
6. **Found by users,** or by attackers.

Why do developers ship this? Because it looks fine at first. Step by step. It compiles, with no warnings. Test with a new account: the list is an empty array. It works. Post a simple task: 201. Looks right, unless you read the body carefully. Only real data, with projects, triggers the cycle. And only a deliberately unusual request, with extra fields, shows the over-posting. So, unless someone tests on purpose, the users find the first problem, and attackers find the second. Testing on purpose is the theme of Chapter 28.

### Reproduce the case study yourself

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Run CaseEntityApi (port 5451), register Ana, copy her cookie | the task list page |
| 2 | `curl -i …/api/tasks` with her cookie | 500, object cycle |
| 3 | Register Ben; as Ana, POST `{"title":"Hello","userId":2}` | 201, `"userId": 2` |
| 4 | As Ben, GET /api/tasks | Ana’s “Hello” in Ben’s list |
| 5 | Do steps 3–4 against TaskFlow (with the token) | 201, and nothing in Ben’s list |

You can reproduce the whole case study yourself. It’s the best way to make the lesson stick. Run `CaseEntityApi`, register Ana in the browser, and copy her sign-in cookie, as in guided exercise one. The case study’s API has no anti-forgery check, so curl with the cookie is enough. Ask for the list with curl, and the cookie. 500, with the object cycle. Register Ben in another browser window, a private one, so the two sign-ins don’t mix.

Then, as Ana, post a task with a `userId` of 2. As Ben, read the list: Ana’s task is there. And then the same attack against TaskFlow, where you’ll need the token, so use the Quick list’s page and your browser’s console, or compare with the result you saw earlier in this chapter: 201, and nothing in Ben’s list.

### Quick check

{{ask ch26-q61}}

## The fix: DTOs out, input models in {: data-t="5933" }

### The same attack, against TaskFlow

```text
$ POST /api/tasks
  X-CSRF-TOKEN: …
  {"title": "Extra fields", "id": 1, "userId": 2, "done": true, "version": 50}
201 Created
Location: http://localhost:5135/api/tasks/7

{
  "id": 7,
  "title": "Extra fields",
  "priority": "Medium",
  "due": null,
  "done": false,
  "notes": null,
  "projectId": null,
  "projectName": null,
  "createdOn": "2026-11-08",
  "version": 0
}
```

Now the same idea against this chapter’s TaskFlow, which you saw earlier: the body with four extra fields. 201. A new task, number 7, not done, version 0. The body shows no `userId` at all, because `TaskDto` doesn’t have one.

```text
$ SELECT Id, Title, Done, UserId, Version FROM Tasks;
+----+-------------------+------+--------+---------+
| Id |       Title       | Done | UserId | Version |
+----+-------------------+------+--------+---------+
| 1  | Renew licence     | 0    | 1      | 0       |
| 2  | Plan team lunch   | 0    | 1      | 0       |
| 3  | Write report      | 0    | 1      | 0       |
| 4  | Call supplier     | 1    | 1      | 1       |
| 5  | Book meeting room | 0    | 1      | 0       |
| 7  | Extra fields      | 0    | 1      | 0       |
+----+-------------------+------+--------+---------+
```

And TaskFlow’s database at the end of the test run. Every task belongs to user 1, Ana. The task “Extra fields” is there, with a `UserId` of 1. Nothing belongs to nobody. Nothing was planted in Ben’s account. The extra fields were ignored, because `TaskInput` doesn’t have them, and the repository sets the owner from the signed-in user, never from the request.

### The rules the case study teaches

1. **Never bind input to an entity.** Accept an input model with only the fields a client may set (TaskInput, NewMenuItem).
2. **Never send entities.** Send DTOs: no loops, no hidden fields, a stable shape.
3. **The server sets owner, id, dates.** From the signed-in user and the clock, never from the body.
4. **Test with a second account.** And with extra fields in the JSON: the attacks are just text.

Four rules from this case study. One: never bind input to an entity. Accept an input model, with only the fields a client may set. `TaskInput` in TaskFlow; `NewMenuItem` in the lab. Two: never send entities. Send DTOs. No loops, no hidden fields like `UserId`, and a shape that doesn’t change when your tables do. Three: the server sets the owner, the id, and the dates, from the signed-in user and the clock. Never from the request body.

And four: test like an attacker. Use a second account, and add extra fields to your JSON. Attacks on an API are just text, and curl is enough to try them.

### A test plan for any API endpoint

| Test | Expect |
| --- | --- |
| Not signed in | 401 |
| Valid request | 200 / 201 / 204, and the right body |
| Each validation rule broken | 400, with that field’s message |
| Broken JSON, wrong Content-Type | 400 / 415 |
| Another user’s id | 404 |
| Extra fields: id, userId, done | ignored |
| Stale Version on update | 409 |
| Without the anti-forgery token (cookie APIs) | 400 |

Here’s a test plan you can use for any endpoint. Everything on it, you’ve seen done for real in this chapter. Not signed in: 401. A valid request: the right success code, and check the body, not just the code. Break each validation rule, one at a time: 400, with that field’s message. Broken JSON, and a wrong content type: 400, or 415. Another user’s id: 404. Extra fields, like `id`, `userId` and `done`: they must be ignored. Check the database.

A stale version on update: 409. And, for an API that uses cookies, a request without the token: 400. Eight tests. With curl, they take minutes, and they find the bugs this chapter showed.

### Looking further: versions and pages

> **Two questions every growing API meets: how do I change it, and how do I send long lists?**
>
> Versioning (/api/v2/…) and paging (?page=2&pageSize=20). TaskFlow doesn’t need them yet.

Two questions every growing API meets, which TaskFlow doesn’t need yet, but you should recognise. First, changes. Once a phone app depends on your API, removing or renaming a field breaks it. Teams handle this with versions: the old addresses keep working, and new ones, like `/api/v2`, offer the changes. Second, long lists. Sending 10,000 tasks in one answer is slow. Instead, the client asks for a page at a time, with query values like `page=2` and `pageSize=20`. Both ideas build directly on what you learned in this chapter: addresses, query strings, and DTOs that don’t change by accident.

### Create, two ways

| CaseEntityApi: `Create(TaskItem task)` | TaskFlow: `Create(TaskInput input)` |
| --- | --- |
| `_db.Tasks.Add(task);` | check the project is mine |
| `await _db.SaveChangesAsync();` | `var task = await _tasks.AddAsync(input);` |
| `return CreatedAtAction(…, task);` | `return CreatedAtAction(…, TaskDto.From(saved));` |

Three more lines of thought, not of code: what may the client set, what do we send back, who decides the owner?

Side by side, the two versions of `Create`. The case study: take an entity, add it, save it, return it. Three lines. TaskFlow: take an input model, check the project, let the repository create the entity, with the owner and date set on the server, and return a DTO. Barely longer. The difference isn’t really the number of lines. It’s three questions answered on purpose: what may the client set? What do we send back? And who decides the owner?

## Guided exercises {: data-t="6199" }

### Guided exercise 1: meet your API with curl

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Run TaskFlow. In a terminal: `curl -i localhost:5135/api/tasks` | 401 Unauthorized, no body |
| 2 | Sign in in the browser, then open /api/tasks | your tasks as JSON (tick Pretty print) |
| 3 | Open /api/tasks/99, then /api/tasks/abc | 99: JSON 404. abc: an HTML page! |
| 4 | Copy the TaskFlow.SignIn cookie (F12 → Application → Cookies) and repeat step 1 with `-H "Cookie: TaskFlow.SignIn=…"` | 200 OK and the same JSON |

Guided exercise one. Let’s meet the API by hand. Follow along: it takes five minutes. Run TaskFlow. In a terminal, use `curl -i` on `/api/tasks`. You should see 401, with no body. Sign in in the browser, and open `/api/tasks`. Your tasks, as JSON. Tick Pretty print to read them more easily. Then `/api/tasks/99`: a JSON 404. And then `/api/tasks/abc`. You’ll get an HTML page that says “page not found”! Why? Abc isn’t a number, so no action matches the address at all.

The request never reaches the API controller, so `SkipStatusCodePages` doesn’t apply, and the friendly page appears. That’s real, I tested it. It’s a small imperfection worth knowing about: an address that matches nothing is handled by the site, not by the API. And finally, copy your sign-in cookie, from the developer tools: F12, Application, Cookies. Repeat the first curl, with the cookie in a header. 200, and the same JSON.

### Guided exercise 2: watch the Quick list work

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Open /tasks/quick, press F12, choose the Network tab, and filter by Fetch/XHR | GET /api/tasks → 200 |
| 2 | Add a task called “Water plants” | POST /api/tasks → 201, then GET → 200 |
| 3 | Click the POST line, then Headers and Payload | X-CSRF-TOKEN, and your JSON body |
| 4 | Add a task called “ab”. Click the POST, then Response | 400, and the ProblemDetails JSON |

Guided exercise two: watch the Quick list talk to the API, in your browser’s developer tools. Open `/tasks/quick`, press F12, choose the Network tab, and filter by `Fetch/XHR`, so you only see the requests made by JavaScript. Reload the page: one GET, 200. Add a task called “Water plants”. Two new lines: a POST, 201, and the GET that redraws the list. Click the POST line. Under Headers, find `X-CSRF-TOKEN`. Under Payload, the JSON your code sent.

Then add a task called “ab”. A POST with 400. Under Response, the `ProblemDetails`, with the title’s error message. This is how professionals debug JavaScript that talks to an API.

### Guided exercise 3: a body for the minimal API’s 404

| Step | Do this | You should see |
| --- | --- | --- |
| 1 | Run MinimalApiLab. `curl -i localhost:5461/menu/9` | 404, Content-Length: 0 |
| 2 | In Program.cs, after `builder.Build()`, add: `app.UseStatusCodePages();` | (the build succeeds) |
| 3 | Stop, run again, and repeat the curl | 404 with ProblemDetails JSON |
| 4 | Remove “public” from NewMenuItem, rebuild, and POST `{"name":"","price":99}` | 201: no validation! Put it back |

Guided exercise three, with the café menu. Run `MinimalApiLab`, and send a request to `/menu/9` with curl. 404, content length zero. In `Program.cs`, right after `builder.Build`, add `app.UseStatusCodePages`. Run it again, and repeat the curl. Here’s what I got: HTTP/1.1 404 Not Found, content type `application/problem+json`, and a `ProblemDetails` body with the title Not Found. The status code pages middleware, together with the `ProblemDetails` service, writes the body. And then see the surprise for yourself: remove `public` from `NewMenuItem`, rebuild, and send the bad request. 201. Put `public` back, and check that you get 400 again. Never trust validation you haven’t seen fail.

## Independent practice {: data-t="6415" }

- **A. A projects API:** GET /api/projects (the user’s projects, with task counts) and GET /api/projects/{id} (the project and its tasks, as TaskDtos). 404 for other people’s projects.
- **B. A Delete button** on each line of the Quick list, which calls DELETE /api/tasks/{id} with the token, and redraws the list.
- Test both as Ana and as Ben. Solutions: `code/26/Solutions/TaskFlowPractice`.

[Write A here and check it](practice.md#projects-api){ .btn } [Write B here and check it](practice.md#quick-delete){ .btn }

Now two exercises on your own. Try them before reading the solutions. A: a projects API. GET `/api/projects`: the signed-in user’s projects, with their task counts. And GET `/api/projects/{id}`: the project, with its tasks, as `TaskDto` objects. Other people’s projects: 404. Hint: the project repository already has the methods you need. B: a Delete button on each line of the Quick list, which calls DELETE on the task’s address, with the token, and then redraws the list. Test both as Ana, and as Ben. The solutions are in `Solutions/TaskFlowPractice`.

## Independent practice: solutions {: data-t="6475" }

### Solution A: ProjectsApiController

{{code 26/Solutions/TaskFlowPractice/Api/ProjectsApiController.cs 7-22}}

Solution A. A new controller, with the same five attributes as the tasks API. The route is `api/projects`. `GetAll` returns `GetSummariesAsync` directly. `ProjectSummary`, from Chapter 24, is already a safe shape: a record with the id, name, description, and counts. No `UserId`, no navigation properties. It already is a DTO, so there’s no need for another one.

{{code 26/Solutions/TaskFlowPractice/Api/ProjectsApiController.cs 24-38}}

`GetById` uses `FindWithTasksAsync`, which filters by owner, through `MyProjects`. Not found: 404. Otherwise, a new record, `ProjectDto`, with the tasks converted by `TaskDto.From`. A DTO can contain other DTOs: that’s how you send related data without loops.

### Quick check

{{ask ch26-q62}}

### Solution A, tested

```text
$ GET /api/projects   (Ana)
200 OK

[
  {
    "id": 1,
    "name": "Office move",
    "description": "Moving to the new building",
    "tasks": 1,
    "open": 1
  },
  {
    "id": 2,
    "name": "Quarterly report",
    "description": null,
    "tasks": 1,
    "open": 1
  }
]
```

Tested. Ana’s projects: “Office move”, and “Quarterly report”, each with one task, one open.

```text
$ GET /api/projects/1   (Ana)
200 OK

{"id":1,"name":"Office move","description":"Moving to the new building",
 "tasks":[{"id":4,"title":"Call supplier","priority":"High","due":"2026-11-09","done":false,"notes":null,"projectId":1,"projectName":"Office move","createdOn":"2026-11-08","version":0}]}
$ GET /api/projects, then /api/projects/1   (Ben)
200 OK  []
404 Not Found
```

Project 1: “Office move”, with its task, “Call supplier”, as a `TaskDto`. And Ben: an empty list, and 404 for Ana’s project. As it should be.

{{code 26/Solutions/TaskFlowPractice/wwwroot/js/quick.js 25-40}}

Solution B. Inside the loop that draws the list, a second button, for every task, done or not. Its text: Delete. When clicked, it calls `deleteTask` with the task’s id.

{{code 26/Solutions/TaskFlowPractice/wwwroot/js/quick.js 48-63}}

`deleteTask`: `fetch`, with the method DELETE, and the token header. No body. If the status is 204, clear the message; otherwise, show which status came back. Then redraw the list.

{{picture 26-143-0 | Screenshot. The Quick list after clicking Delete next to “Plan team lunch”. Three tasks are left, each with a button Done and a button Delete.}}

And tested: I clicked Delete next to “Plan team lunch”. The browser sent DELETE `/api/tasks/2`, which answered 204, then GET `/api/tasks`, which answered 200. Three tasks left. One thing to consider: there’s no confirmation, so one click deletes a task. In a real app, you’d ask first, or offer an undo.

### Challenges, if you want more

- Make every unknown /api/… address answer with JSON 404 (see /api/tasks/abc).
- Quick list: clear the message and the box after a successful action.
- `GET /api/tasks?done=false`: only open tasks.
- Ask before deleting, or offer Undo.

If you’d like more practice, here are four challenges. I haven’t included solutions for these: they’re for exploring, and testing your own way, with the test plan from this chapter. Make every unknown address under `/api` answer with a JSON 404 instead of the HTML page you saw with abc. Hint: look up `MapFallback`. On the Quick list, clear the old error message after any successful action. Add an optional query value to GET `/api/tasks`: `done=false` returns only open tasks. And ask before deleting, or better, offer an undo for a few seconds.

## Common mistakes {: data-t="6714" }

### Common mistakes, and how to spot them

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| 500: possible object cycle | returning entities with navigation properties | return DTOs |
| Fields you didn’t send change, or the owner is wrong | binding the body to an entity | an input model; the server sets owner/id/dates |
| An API error comes back as an HTML page | status code pages / no matching route | `[SkipStatusCodePages]`; check the address |
| POST from JavaScript: 400 with only “Bad Request” | no anti-forgery token | send X-CSRF-TOKEN from the page |
| Invalid input is accepted by a minimal API | validation not wired up (AddValidation, public types) | send a bad request, and check |
| OpenAPI shows the wrong status codes | nothing declares them | `[ProducesResponseType]` or `TypedResults` |

Common mistakes, all of which you’ve now seen for real. A 500, about a possible object cycle: you’re returning entities with navigation properties. Return DTOs. Fields you didn’t send change, or the owner is wrong: the body is bound to an entity. Use an input model, and set the owner, id and dates on the server. An API error comes back as an HTML page: status code pages replaced it, or the address didn’t match any action. `SkipStatusCodePages`, and check the address.

A POST from JavaScript fails with 400, and only says Bad Request: the anti-forgery token is missing. Send it in the `X-CSRF-TOKEN` header. A minimal API accepts invalid input: validation isn’t wired up. Check `AddValidation`, check the types are public, and send a bad request to prove it. And OpenAPI lists the wrong status codes: nothing declares them. Use `ProducesResponseType`, or typed results.
