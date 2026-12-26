---
chapter: 26
lesson: 6
---

# Case study: entities in, entities out

### Case study: the shortest API

{{picture 26-113-0 | Case study: the shortest API. Why not just send the entities, and receive them? CaseEntityApi: a copy of TaskFlow with a shorter API. Same requests, very different results.}}

Time for the case study. When people write their first API, a very common shortcut is to skip the DTO and the input model: send the entities, and receive the entities. It’s shorter. It seems to work in a quick test. Let’s see what really happens. `CaseEntityApi` is a copy of this chapter’s TaskFlow, with one difference: a shorter Tasks API controller. I sent it the same kinds of requests as the real API, as Ana and as Ben.

### The shortcut: TaskItem in, TaskItem out

{{code 26/CaseEntityApi/Api/TasksApiController.cs 25-41}}

Here’s the shortcut. `GetAll` uses the context directly: tasks where `UserId` is mine, include the project, to list. And returns the list of `TaskItem` entities, as they are. Create takes a `TaskItem` as its parameter. Whatever JSON arrives is copied into a new entity. Add it, save it, return `CreatedAtAction`. Five lines. It compiles, with no warnings. Let’s count what goes wrong.

### Problem 1: the list crashes

{{picture 26-115-0 | Problem 1: the list crashes. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CaseEntityApi - Ana: GET /api/tasks; $ GET /api/tasks (signed in as Ana); 500 Internal Server Error; Content-Type: text/plain; charset=utf-8; System. Text.Json.JsonException: A possible object cycle was detected. This can either be due; to a cycle or if the object depth is Larger than the maximum allowed depth of 32. Consider; using ReferenceHandler.Preserve on to support cycles. Path: $.Projec … The picture shows more.}}

Problem one. Ana asks for her list. 500 Internal Server Error. In Development, the body shows the exception: a `JsonException`. A possible object cycle was detected. Look at the path in the message: Project, Tasks, Project, Tasks, and so on. Here’s what happened. The JSON serializer started with the first task, and wrote its Project. The project has a Tasks list, and EF Core had filled it with the tasks loaded in the same query, because it connects entities it has loaded to each other. Each of those tasks has a Project.

And so on, round and round, until the serializer gave up, at a depth of 32. Notice something else: Ben’s list worked, an empty array, because he has no tasks with projects. A quick test with a new account would have passed. That’s how this kind of bug reaches production.

### The error message’s suggestion

{{picture 26-116-0 | The error message’s suggestion. "Consider using ReferenceHandler.Preserve..."; That would make the crash go away — and keep every other problem.}}

The exception message itself suggests a fix: consider using `ReferenceHandler.Preserve`. There’s also an option called Ignore Cycles. Both are real settings, which change how the serializer handles loops. Preserve writes special id and ref markers into the JSON, so a repeated object can point back to its first copy; Ignore Cycles writes null where the loop would start. Should you use them here? I’d say no. They make the crash go away, but they don’t remove the user Ids, the user objects, or the database’s shape from your answers.

The JSON would also become harder for clients to read. The message is answering the question: how do I serialize this object? The better question is: should I be sending this object at all? A DTO answers that one.

### Problem 2: a task that belongs to nobody

{{picture 26-117-0 | Problem 2: a task that belongs to nobody. Text in a terminal window. The text of the lesson describes it.}}

Problem two. Ana creates a task, plain task, with just a title. 201 Created. It looks fine. But read the body. `userId`: null. The entity was saved exactly as it arrived, and nobody set the owner. `createdOn`: null too. Those were set by the repository’s Add Async, which this shortcut skipped. Ana will never see this task: her list only shows tasks where `userId` is hers. It exists in the database, and belongs to nobody. Also notice the response: `userId`, user, project. Database details, sent to every client.

And the Location says `/api/tasks` question mark `id=5`, because the action named in `CreatedAtAction` has no id in its route. That address runs `GetAll`, which ignores the id: it doesn’t lead to task five.

### Problem 3: a task planted in Ben’s list

{{picture 26-118-0 | Problem 3: a task planted in Ben’s list. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CaseEntityApi - Ana posts, then Ben reads his list; $ POST /api/tasks; {"title": "Surprise from Ana", "userId": 2, "done": true}; 201 Created; Location: http://Localhost:5451/api/tasks?id=6; "title": "Surprise from Ana", "priority": "Medium", "due": null, "done": true, "notes": null, "createdOn": null, ""projectId": null, "projectId": 1, 2, "user": null, "version": 0}}

Problem three, the most serious. Ana sends a task with two extra fields: `userId` two, and done true. 201. `userId`, two. Done, true.

{{picture 26-119-0 | Problem 3: a task planted in Ben’s list. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CaseEntityApi - Ana posts, then Ben reads his list; $ GET /api/tasks (signed in as Ben); 200 OK; "title": "Surprise from Ana", "priority": "Medium", "due": null, "done": true, "notes": null, "createdOn": null, "projectId": 1, "projectId": 1, "userId": 2, "user": null, "version": 0}}

And Ben’s list, which was empty a moment ago: now it contains surprise from Ana, already done. Ana wrote into Ben’s account. With the same trick, she could fill anyone’s list with junk, or with a convincing-looking task containing a link to a fake sign-in page. This is called over-posting, or mass assignment: the client sets fields it should never control, because the server copies everything it receives.

### Problem 4: an id from the client

{{picture 26-120-0 | Problem 4: an id from the client. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - CaseEntityApi - Ana: POST with 1; $ POST /api/tasks; {"title": "Take over", "id": 1}; 500 Internal Server Error; Content-Type: text/plain; charset=utf-8; Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity; changes. See the inner exception for details. ---> Microsoft.Data.Sqlite.SqliteException (0x80004005): SQLite Error 19: constraint failed: Tasks.Id'. (51 more Lines: the stack trace)}}

Problem four. A body that includes id one, an id that already exists. 500: a `DbUpdateException`, and inside it, SQLite error 19: unique constraint failed, `Tasks.Id`. The database refused, which is lucky. But the client caused a server error, the log fills with stack traces, and the response told the client which database we use. A client should never choose an id.

### What 500 tells a client

{{picture 26-121-0 | What 500 tells a client. In Development In Production (TaskFlow's setup); the exception's name and message TaskFlow's error page (UseExceptionHandler) the stack trace: file names, line numbers no details; useful for you, while building safe for strangers}}

A word about those error bodies. You saw stack traces in the 500 answers. That’s because the case study ran in Development. In Development, the developer exception page shows the exception, which is what you want while building. With a file path, line numbers, and here, the name of the database engine. That’s information an attacker would love. In Production, TaskFlow uses `UseExceptionHandler` instead, as you saw in [Chapter 18](../ch18/5-friendly-error-pages.md), so strangers see no details. Make sure an app you put online really runs as Production.

You’ll do that in Chapter 29. And remember: even with the details hidden, a 500 caused by client input is a bug to fix.

### The damage, in the database

{{picture 26-122-0 | The damage, in the database. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - sqlite3 taskflow.db (CaseEntityApi); SELECT Id, Title, Done, UserId FROM Tasks; Id Title Done UserId; 1 Renew licence 0 1; 2 Plan team lunch 0 1; 3 Write report 0 1; 4 Call supplier 0 1; 5 Plain task 0; 6 Surprise from Ana 1 2; +----+-------------------+------+--------+}}

Here’s the database afterwards. Tasks one to four: the sample tasks, Ana’s, user one. Task five: plain task, with no `UserId`, belonging to nobody. And task six: surprise from Ana, done, owned by user two, Ben. Five short lines of code, four real problems.

### Why the shortcut looks fine at first

{{picture 26-123-0 | Why the shortcut looks fine at first. It compiles A new account: A simple POST: 201 no warnings the empty list works looks right; Found by users Extra JSON fields Tasks with projects or by attackers planted, orphaned tasks > 500 cycle}}

Why do developers ship this? Because it looks fine at first. Step by step. It compiles, with no warnings. Test with a new account: the list is an empty array. It works. Post a simple task: 201. Looks right, unless you read the body carefully. Only real data, with projects, triggers the cycle. And only a deliberately unusual request, with extra fields, shows the over-posting. So, unless someone tests on purpose, the users find the first problem, and attackers find the second. Testing on purpose is the theme of Chapter 28.

### Reproduce the case study yourself

{{picture 26-124-0 | Reproduce the case study yourself. Step Do this You should see; Run CaseEntityApi (port 5451), register Ana, copy her the task list page; cookie 2 curl -i .../api/tasks with her cookie 500, object cycle 3 Register Ben; as Ana, POST 201, 2 4 As Ben, GET /api/tasks Ana's "Hello" in Ben's list; 5 Do steps 3-4 against TaskFlow (with the token) 201, and nothing in Ben's list}}

{{picture 26-124-1 | Question: Which single change fixes BOTH the planted task and the orphan task? A) Add [Required] to UserId. B) Accept an input model, and set UserId from the signed-in user. C) Turn off JSON cycles detection. D) Use PUT instead of POST.}}

You can reproduce the whole case study yourself. It’s the best way to make the lesson stick. Run `CaseEntityApi`, register Ana in the browser, and copy her sign-in cookie, as in guided exercise one. The case study’s API has no anti-forgery check, so curl with the cookie is enough. Ask for the list with curl, and the cookie. 500, with the object cycle. Register Ben in another browser window, a private one, so the two sign-ins don’t mix.

Then, as Ana, post a task with `UserId` two. As Ben, read the list: Ana’s task is there. And then the same attack against TaskFlow, where you’ll need the token, so use the Quick list’s page and your browser’s console, or compare with the result you saw earlier in this chapter: 201, and nothing in Ben’s list.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-125-0 | Question: Which single change fixes BOTH the planted task and the orphan task? A) Add [Required] to UserId. B) Accept an input model, and set UserId from the signed-in user. C) Turn off JSON cycles detection. D) Use PUT instead of POST. Note: The owner must come from the server, never from the body.}}

A checkpoint. Which single change fixes both the planted task and the orphan task?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Accept an input model, without `UserId`, and set the owner on the server, from the signed-in user. That’s exactly what Task Input and Add Async do. Adding Required to `UserId` would only force the attacker to send one.

</details>

## The fix: DTOs out, input models in {: data-t="5933" }

### The same attack, against TaskFlow

{{picture 26-126-0 | The same attack, against TaskFlow. Text in a terminal window. The text of the lesson describes it.}}

Now the same idea against this chapter’s TaskFlow, which you saw earlier: extra fields, id one, `userId` two, done true, version 50. 201. A new task, 7, not done, version zero. The body shows no `userId` at all, because Task DTO doesn’t have one.

{{picture 26-127-0 | The same attack, against TaskFlow. Text in a terminal window. The text of the lesson describes it.}}

And TaskFlow’s database at the end of the capture. Every task belongs to user one, Ana. Extra fields is there, with `UserId` one. Nothing belongs to nobody. Nothing was planted in Ben’s account. The extra fields were ignored, because Task Input doesn’t have them, and the repository sets the owner from the signed-in user, never from the request.

### The rules the case study teaches

{{picture 26-128-0 | The rules the case study teaches. Never bind input to an entity; Accept an input model with only the fields a client may set NewMenuItem); The server sets owner, id, dates; From the signed-in user and the clock, never from the body; Never send entities; Send DTOs: no loops, no hidden fields, a stable shape; Test with a second account; And with extra fields in the JSON: the attacks are just text}}

Four rules from this case study. One: never bind input to an entity. Accept an input model, with only the fields a client may set. `TaskInput` in TaskFlow; New MenuItem in the lab. Two: never send entities. Send DTOs. No loops, no hidden fields like `UserId`, and a shape that doesn’t change when your tables do. Three: the server sets the owner, the id, and the dates, from the signed-in user and the clock. Never from the request body.

And four: test like an attacker. Use a second account, and add extra fields to your JSON. Attacks on an API are just text, and curl is enough to try them.

### A test plan for any API endpoint

{{picture 26-129-0 | A test plan for any API endpoint. Test Expect; Not signed in; Valid request; Each validation rule broken; Broken JSON, wrong Content-Type Another user's id; Extra fields: id, UserId, done; Stale Version on update; Without the anti-forgery token (cookie APIs); 401; 200 204, and the right body 400, with that field's message; 400 415; 404; ignored; 409; 400}}

Here’s a test plan you can use for any endpoint. Everything on it, you’ve seen done for real in this chapter. Not signed in: 401. A valid request: the right success code, and check the body, not just the code. Break each validation rule, one at a time: 400, with that field’s message. Broken JSON, and a wrong content type: 400, or 415. Another user’s id: 404. Extra fields, like id, `UserId` and done: they must be ignored. Check the database.

A stale version on update: 409. And, for an API that uses cookies, a request without the token: 400. Eight tests. With curl, they take minutes, and they find the bugs this chapter showed.

### Looking further: versions and pages

{{picture 26-130-0 | Looking further: versions and pages. Two questions every growing API meets: how change it, and how do! send long lists? Versioning (/api/v2/...) and paging (?page=2&pageSize=20). TaskFlow doesn't need them yet.}}

Two questions every growing API meets, which TaskFlow doesn’t need yet, but you should recognise. First, changes. Once a phone app depends on your API, removing or renaming a field breaks it. Teams handle this with versions: the old addresses keep working, and new ones, like `/api/v` two, offer the changes. Second, long lists. Sending 10,000 tasks in one answer is slow. Instead, the client asks for a page at a time, with query values like `page=2`, and `pageSize=20`. Both ideas build directly on what you learned today: addresses, query strings, and DTOs that don’t change by accident.

### Create, two ways

{{picture 26-131-0 | Create, two ways. CaseEntityApi TaskFlow; task) Create(TaskInput input); _db.Tasks.Add(task); check the project is mine; await _db.SaveChangesAsync(); var task = await _tasks.AddAsync(input); return CreatedAtAction(..., return CreatedAtAction(..., task); TaskDto.From(saved)): Three more lines of thought, not of code: what may the client set, what do we send back, who decides the owner?}}

Side by side, the two versions of Create. The case study: take an entity, add it, save it, return it. Three lines. TaskFlow: take an input model, check the project, let the repository create the entity, with the owner and date set on the server, and return a DTO. Barely longer. The difference isn’t really the number of lines. It’s three questions answered on purpose: what may the client set? What do we send back? And who decides the owner?

## Guided exercises {: data-t="6199" }

### Guided exercise 1: meet your API with curl

{{picture 26-132-0 | Guided exercise 1: meet your API with curl. Step Do this You should see; Run TaskFlow. In a terminal: curl -i 1 localhost:5135/api/tasks 401 Unauthorized, no body; 2 Sign in in the browser, then open /api/tasks IS; print) 3 Open /api/tasks/99, then /api/tasks/abc 4 Copy the TaskFlow.Signin cookie (F12 > Application > Cookies) 200 OK and the same JSON; and repeat step 1 with -H "Cookie: TaskFlow.Signin=..."}}

Guided exercise one. Let’s meet the API by hand. Follow along: it takes five minutes. Run TaskFlow. In a terminal, curl `-i`, `/api/tasks`. You should see 401 with no body. Sign in in the browser, and open `/api/tasks`. Your tasks, as JSON. Tick Pretty print to read them more easily. Then `/api/tasks/99`: a JSON 404. And then `/api/tasks/abc`. You’ll get an HTML page not found! Why? Abc isn’t a number, so no action matches the address at all.

The request never reaches the API controller, so `SkipStatusCodePages` doesn’t apply, and the friendly page appears. That’s real, I tested it. It’s a small imperfection worth knowing about: an address that matches nothing is handled by the site, not by the API. And finally, copy your sign-in cookie, from the developer tools: F 12 Application, Cookies. Repeat the first curl, with the cookie in a header. 200 and the same JSON.

### Guided exercise 2: watch the Quick list work

{{picture 26-133-0 | Guided exercise 2: watch the Quick list work. Step Do this You should see; Open /tasks/quick, press F12, choose the Network; tab, and filter by Fetch/XHR GET /api/tasks > 200; POST /api/tasks > 201, then GET; 2 Add a task called "Water plants 200 3 click the POST line, then Headers and Payload and your JSON; Add a task called "ab". click the POST, then; 400, and the ProblemDetails JSON Response}}

Guided exercise two: watch the Quick list talk to the API, in your browser’s developer tools. Open `/tasks/quick`, press F 12, choose the Network tab, and filter by `Fetch/XHR`, so you only see the requests made by JavaScript. Reload the page: one GET, 200. Add a task called water plants. Two new lines: a POST, 201, and the GET that redraws the list. Click the POST line. Under Headers, find X CSRF TOKEN. Under Payload, the JSON your code sent.

Then add a task called ab. A POST with 400. Under Response, the `ProblemDetails`, with the title’s error message. This is how professionals debug JavaScript that talks to an API.

### Guided exercise 3: a body for the minimal API’s 404

{{picture 26-134-0 | Guided exercise 3: a body for the minimal API’s 404. Step Do this You should see; 1 Run MinimalApiLab. curl -i localhost:5461/menu/9 404, Content-Length: 0; In Program.cs, after builder.Build(), add: app.UseStatusCodePages(); 3 Stop, run again, and repeat the curl 404 with ProblemDetails JSON; Remove "public" from NewMenuItem, rebuild, and; POST {"name":"","price":99} 201: no validation! Put it back}}

Guided exercise three, with the café menu. Run `MinimalApiLab`, and curl menu nine. 404, content length zero. In `Program.cs`, right after `builder.Build`, add `app.UseStatusCodePages`. Run it again, and repeat the curl. Here’s what I got: HTTP/1.1 404 Not Found, content type `application/problem+json`, and a `ProblemDetails` body with the title Not Found. The status code pages middleware, together with the `ProblemDetails` service, writes the body. And then see the surprise for yourself: remove public from New MenuItem, rebuild, and send the bad request. 201. Put public back, and check that you get 400 again. Never trust validation you haven’t seen fail.

## Independent practice {: data-t="6415" }

{{picture 26-135-0 | Independent practice. A. A projects API: GET /api/projects (the user's projects, with task counts) and GET /api/projects/{id} (the project and its tasks, as TaskDtos). 404 for other people's projects. B. A Delete button on each line of the Quick list, which calls DELETE /api/tasks/{id} with the token, and redraws the list. Test both as Ana and as Ben. Solutions: ch26/code/Solutions/TaskFlowPractice}}

Now two exercises on your own. Try them before watching the solutions. A: a projects API. Get `/api/projects`: the signed-in user’s projects, with their task counts. And get `/api/projects/id`: the project, with its tasks, as `TaskDtos`. Other people’s projects: 404. Hint: the project repository already has the methods you need. B: a Delete button on each line of the Quick list, which calls DELETE on the task’s address, with the token, and then redraws the list. Test both as Ana, and as Ben. The solutions are in `Solutions/TaskFlowPractice`.


## Independent practice: solutions {: data-t="6475" }

### Solution A: ProjectsApiController

{{code 26/Solutions/TaskFlowPractice/Api/ProjectsApiController.cs 7-22}}

Solution A. A new controller, with the same five attributes as the tasks API. Route `api/projects`. `GetAll` returns `GetSummariesAsync` directly. `ProjectSummary`, from Chapter 24, is already a safe shape: a record with the id, name, description, and counts. No User Id, no navigation properties. It already is a DTO, so there’s no need for another one.

{{code 26/Solutions/TaskFlowPractice/Api/ProjectsApiController.cs 24-38}}

`GetById` uses `FindWithTasksAsync`, which filters by owner, through My Projects. Not found: 404. Otherwise, a new record, `ProjectDto`, with the tasks converted by `TaskDto.From`. A DTO can contain other DTOs: that’s how you send related data without loops.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-138-0 | Question: Why can GetaAll return List<ProjectSummary> directly, without a new DTO? A) ProjectSummary is an entity. B) ProjectSummary already contains only safe, chosen fields. C) Lists are never serialized. D) [ApiController] removes UserId automatically. Note: It's a record with id, name, description and counts: already a DTO in all but name.}}

A checkpoint. Why can `GetAll` return the list of `ProjectSummary` records directly, without writing a new DTO?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. `ProjectSummary` already contains only chosen, safe fields: id, name, description, and counts. It’s a DTO in everything but name. Writing another class with the same fields would add nothing. `ApiController` certainly doesn’t remove fields for you.

{{picture 26-139-0 | Solution A, tested. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlowPractice; $ GET /api/projects (Ana); 200 OK; "id": 1, "name": "Office move", "description": "Moving to the new building", "tasks": 1, "open": 1; "name": "Quarterly report", "description": null, "tasks": 1, "open": 1}}

Tested. Ana’s projects: Office move, and Quarterly report, each with one task, one open.

{{picture 26-140-0 | Solution A, tested. Text in a terminal window. The text of the lesson describes it.}}

Project one: Office move, with its task, call supplier, as a `TaskDto`. And Ben: an empty list, and 404 for Ana’s project. As it should be.

{{code 26/Solutions/TaskFlowPractice/wwwroot/js/quick.js 25-40}}

Solution B. Inside the loop that draws the list, a second button, for every task, done or not. Its text: Delete. When clicked, it calls `_deleteTask` with the task’s id.

{{code 26/Solutions/TaskFlowPractice/wwwroot/js/quick.js 48-63}}

`deleteTask`: fetch, with method DELETE, and the token header. No body. If the status is 204, clear the message; otherwise, show which status came back. Then redraw the list.

{{picture 26-143-0 | Solution B, tested. Screenshot. Chromium after clicking Delete next to "Plan team lunch"; TaskFlow (dev) My; Projects Accounts About tasks; in the next 2 Ana days; Quick list; task; In; This page never reloads: JavaScript talks to /api/tasks and redraws the list. New task title; Add Renew licence Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 26}}

And tested: I clicked Delete next to plan team lunch. The browser sent DELETE /api/tasks/2 which answered 204, then GET /api/tasks which answered 200. Three tasks left. One thing to consider: there’s no confirmation, so one click deletes a task. In a real app, you’d ask first, or offer an undo.

</details>

### Challenges, if you want more

{{picture 26-144-0 | Challenges, if you want more. Make every unknown /api/... address answer with JSON 404 (see /api/tasks/abc); Quick list: clear the message and the box after a successful action; GET /api/tasks?done=false: only open tasks; Ask before deleting, or offer Undo}}

If you’d like more practice, here are four challenges. I haven’t included solutions for these: they’re for exploring, and testing your own way, with the test plan from this chapter. Make every unknown address under `/api` answer with a JSON 404 instead of the HTML page you saw with abc. Hint: look up Map Fallback. On the Quick list, clear the old error message after any successful action. Add an optional query value to get `/api/tasks`: `done=false` returns only open tasks. And ask before deleting, or better, offer an undo for a few seconds.

## Common mistakes {: data-t="6714" }

### Common mistakes, and how to spot them

{{picture 26-145-0 | Common mistakes, and how to spot them. Symptom 500: possible object cycle Fields you didn't send change, or; the owner is wrong; An API error comes back as an HTML page; POST from JavaScript: 400 with only "Bad Request"; Invalid input is accepted by a minimal API; OpenAPI shows the wrong status codes; Likely cause; returning entities with navigation properties; binding the body to an entity; status code pages no matching route; no anti-forgery token; validation not wired up (AddValidation, public types); nothing declares them; Fix … The picture shows more.}}

Common mistakes, all of which you’ve now seen for real. A 500, saying possible object cycle: you’re returning entities with navigation properties. Return DTOs. Fields you didn’t send change, or the owner is wrong: the body is bound to an entity. Use an input model, and set the owner, id and dates on the server. An API error comes back as an HTML page: status code pages replaced it, or the address didn’t match any action. `SkipStatusCodePages`, and check the address.

A POST from JavaScript fails with 400 and only says Bad Request: the anti-forgery token is missing. Send it in the X CSRF token header. A minimal API accepts invalid input: validation isn’t wired up. Check `AddValidation`, check the types are public, and send a bad request to prove it. And OpenAPI lists the wrong status codes: nothing declares them. Use `ProducesResponseType`, or typed results.
