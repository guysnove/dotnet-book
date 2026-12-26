---
chapter: 26
lesson: 2
---

# TaskFlow’s API

### What to send: the entity, or a DTO?

{{picture 26-023-0 | What to send: the entity, or a DTO? The entity: A DTO: TaskDto; the database's shape the API's shape, chosen on purpose; UserId: who owns it only what a client needs; User and Project: whole objects the project's name, as text; changes when the database changes stays the same when tables change; everything, whether needed or not no secrets, no loops; DTO = data transfer object: a small class whose only job is to carry data across the wire.}}

Before writing the controller, one decision. What exactly should the API send for a task? The easy answer is: the Task Item entity itself, the class EF Core loads from the database. The case study at the end of this chapter shows what happens when you do that. For now, here’s the reasoning. The entity has the database’s shape. It has User Id: who owns the task, which clients don’t need. It has navigation properties, User and Project, which are whole objects, with their own navigation properties.

It changes every time you change the database. And it sends everything, needed or not. The alternative is a DTO, a data transfer object: a small class whose only job is to carry data to the client. It has exactly the fields a client needs, chosen on purpose. The project’s name, as plain text, rather than a whole project. And it stays the same when you reorganise your tables, so the phone app keeps working. DTO: data transfer object.

You’ll also hear view model, or response model, for the same idea. It’s the API version of what Task Input already does for forms: a separate class for what crosses the boundary.

### Api/TaskDto.cs

{{code 26/TaskFlow/Api/TaskDto.cs 6-21}}

Here’s TaskFlow’s DTO, in a new folder called Api. It’s a record, which you met in [Chapter 10](../ch10/3-shared-objects-null-records-and-enums.md): a short way to write a class whose job is holding values. The values in parentheses become properties. Id, Title, Priority, Due, Done, Notes. The project’s id, and its name, as text. When it was created. And Version, which a client must send back when it updates the task, so the conflict check from Chapter 24 still works.

And a small static method, From, which builds a DTO from an entity. Notice `task.Project`, question mark, `.Name`: if the task has no project, the name is null, rather than a crash. No User Id, no navigation properties. The comment at the top says it plainly: chosen on purpose.

### The same task, two shapes (real answers)

{{picture 26-025-0 | The same task, two shapes (real answers). Entity JSON (case study) TaskDto JSON (TaskFlow) what looks like as JSON what the real API sends; id, title, priority, due, done, notes, createdOn, id, title, priority, due, done, notes, projectid, project, UserId, user, version projectName, createdOn, version; Gone: UserId, user, project (a whole object). Added: projectName (just the text).}}

{{picture 26-025-1 | Question: Which field should a task DTO for TaskFlow's API NOT include? A) Title. B) Due. C) UserId. D) Version.}}

Here’s the difference in practice, from two real answers you’ll see later in the chapter. On the left, the field names an entity produces when it’s sent as JSON, from the case study: id, title, priority, and so on, plus project, `UserId`, and user. Project and user are whole objects, with their own fields and lists. On the right, the DTO’s field names, from TaskFlow’s real answer. The same useful information. No `UserId`. No user.

And instead of a whole project object, just its name. Small differences on a slide. As the case study shows, big differences in practice.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-026-0 | Question: Which field should a task DTO for TaskFlow's API NOT include? A) Title. B) Due. C) UserId. D) Version. Note: clients don't need the owner's id; the server knows who is signed in. Version is needed for updates.}}

A checkpoint. Which field should a `TaskDto` for TaskFlow’s API not include?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. `UserId`. The client is the signed-in user; the server already knows who that is. Version stays, because a client must send it back when updating.

</details>

## An API controller {: data-t="1590" }

### TasksApiController: the attributes

{{picture 26-027-0 | TasksApiController: the attributes. // TaskFlow's tasks, as JSON, for programs rather than people (Chapter 26). // [ApiController]: invalid input is answered with 400 automatically, and [FromBody] is assumed. [ApiController]; [Route("api/tasks")]; [SkipStatusCodePages] // errors stay JSON: no HTML "Something went wrong" page; [AutoValidateAntiforgeryToken] // POST, PUT and DELETE need the X-CSRF-TOKEN header; [Produces("application/json")] // every answer is JSON}}

Now the controller, in `Api/TasksApiController.cs`. Look at the top first: five attributes, and each one matters. `ApiController`. This switches on API behaviour. Two things you’ll see working: when the input breaks a validation rule, the controller answers 400 automatically, before your code runs. And a complex parameter, like Task Input, is read from the JSON body, without writing From Body. Route, `api/tasks`: every action in this controller starts with that address. Putting APIs under `/api` is a common habit.

It keeps them apart from the pages. `SkipStatusCodePages`. Remember the friendly error pages from [Chapter 18](../ch18/5-friendly-error-pages.md)? Without this line, they also replace the API’s errors with HTML. You’ll see that really happen in a moment. `AutoValidateAntiforgeryToken`: requests that change something need a token. Also coming up, with a real experiment. And Produces `application/json`: every answer is JSON. Then the class. It inherits from Controller Base, not Controller. Controller adds support for views, which an API never uses. Controller Base has everything else: Ok, Not Found, Created At Action, and so on.

### What [ApiController] does for you

{{picture 26-028-0 | What [ApiController] does for you. Behaviour Without it With it; your action runs; you check; Invalid input 400 with errors, automatically; ModelState Complex parameters write [FromBody] yourself read from the JSON body Error results (NotFound()) an empty response a ProblemDetails body; Routes conventional routes work attribute routes required}}

`ApiController` changes four behaviours. It’s worth knowing exactly which, so nothing surprises you. Invalid input: in the form controllers, you checked `ModelState.IsValid` yourself. Here, if validation fails, the action never runs, and the client gets a 400 with the errors. You saw that with the title ab. Complex parameters, like Task Input, are read from the JSON body, without writing `FromBody`. Error results, like `NotFound`, get a `ProblemDetails` body. You saw that with task 99.

And every action must have an attribute route, like Http Get with a template, or Route on the class. The pattern route in `Program.cs` doesn’t apply to API controllers.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-029-0 | Question: Why does TasksApiController inherit from ControllerBase rather than Controller? A) ControllerBase is faster. B) An API never returns views, and Controller only adds view Support. C) Controller can't return JSON. D) [ApiController] requires it.}}

A checkpoint. Why does `TasksApiController` inherit from `ControllerBase`, rather than Controller?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 26-029-1 | Question: Why does TasksApiController inherit from ControllerBase rather than Controller? A) ControllerBase is faster. B) An API never returns views, and Controller only adds view support. C) Controller can't return JSON. D) [ApiController] requires it. Note: Controller = ControllerBase + views (View(), ViewData, TempData...). An API needs none of that.}}

B. Controller is `ControllerBase`, plus support for views: the View method, `ViewData`, `TempData`. An API never returns views, so it doesn’t need them. Controller would also work; `ControllerBase` simply says clearly: no pages here.

{{code 26/TaskFlow/Api/TasksApiController.cs 16-31}}

The constructor asks for two repositories, the same ones the pages use. All the rules you built are inside them: each user sees only their own tasks, thanks to My Tasks, from the last chapter. The API gets that protection for free. `GetALL`. `HttpGet`, with no template, so it answers get `/api/tasks`. It returns a list of Task DTOs. `GetAllAsync` from the repository, then Select, with `TaskDto.From`, turning each entity into a DTO. Returning an object is enough: ASP.NET Core turns it into JSON, with status 200.

{{code 26/TaskFlow/Api/TasksApiController.cs 30-45}}

`GetById`. `HttpGet`, with `id:int`: the id must be a whole number. The return type is `ActionResult` of `TaskDto`, which means: either a `TaskDto`, or some other result, like `NotFound`. If `FindAsync` finds nothing, return `NotFound`, which becomes a 404 with a Problem Details body. Otherwise, return the DTO. Ignore the `ProducesResponseType` lines for now. They don’t change what happens. They describe it, for OpenAPI, later in the chapter.

</details>

### Three ways to declare what an action returns

{{picture 26-032-0 | Three ways to declare what an action returns. TaskDto>>; GetAll; always data: always 200 simplest; OpenAPI knows the type; Task<ActionResult< TaskDto>>; GetById, Create, Update; data, or another result (NotFound, Problem...) return the DTO directly for 200; OpenAPI still knows the type; (MarkDone, Delete): any result, no data type — fine when there's never a body.}}

You’ve now seen three different return types. Here’s when to use each. A plain type, like a list of Task DTOs: the action always returns data, so the answer is always 200. `GetAll` can’t fail, except for sign-in, which is checked before it runs. `ActionResult` of `TaskDto`: either the data, or another result, like `NotFound` or Problem. You can return the DTO directly, and it becomes a 200. Use it when an action can fail in more than one way. And `IActionResult`, for `MarkDone` and Delete, which never send data: only status codes.

### Where each parameter comes from

{{picture 26-033-0 | Where each parameter comes from. Attribute Reads from Example in this chapter; [FromRoute] the address's {placeholders} id in /api/tasks/{id} [FromQuery] ?name=value max in /menu?max=3 [FromBody] the JSON body Taskinput in Create and Update; [FromHeader] a request header (not used here)}}

How does ASP.NET Core know where each parameter comes from? It uses rules, which you can override with attributes. `FromRoute`: a placeholder in the address. Id, in `/api/tasks/id`, is matched automatically, because the template names it. `FromQuery`: the query string, after the question mark. You’ll see it in the minimal API, with max. `FromBody`: the JSON body. With `ApiController`, a class like `TaskInput` is read from the body automatically. And `FromHeader`, which reads a request header. We don’t need it here, but now you know it exists.

### POST: create, and answer 201 Created

{{code 26/TaskFlow/Api/TasksApiController.cs 47-60}}

Create. `HttpPost`, so it answers post `/api/tasks`. Its parameter is `TaskInput`: the same input model the add form uses, with the same validation attributes. So the rules are written once, and the form and the API both follow them. One check that attributes can’t do: if the body names a project, it must be one of this user’s projects. If not, add a model error, and return `ValidationProblem`: a 400 in the same format as the automatic one.

You’ll see both. Then add the task, and load it again, so the answer includes the project’s name. And the last line: `CreatedAtAction`. That sends status 201 Created, with the new task in the body, and a Location header pointing to the action named `GetById`, with this id. In other words: here’s the address of the thing you just created. A client can save it, or follow it.

### The journey of one POST

{{picture 26-035-0 | The journey of one POST. Authentication Anti-forgery filter the cookie > Ana X-CSRF-TOKEN valid? 201 JSON Model binding + validation TaskDto serialized JSON > Taskinput, rules checked}}

Let’s follow one POST all the way through, because it explains every error you’ll see. Authentication reads the cookie, and decides who’s asking: Ana. Authorization checks the fallback policy: signed in? If not, 401, and nothing else runs. The anti-forgery filter checks the token. If not, 400. Model binding reads the JSON into a `TaskInput`, and validation checks its attributes. With `ApiController`, failure means 400 with errors. Only now does your action run: the project check, and `AddAsync`.

And the result is turned into JSON, with a 201. Most of the work happened before your code. That’s why the action is so short.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-036-0 | Question: What does CreatedAtAction(nameof(GetById), new {id = task.Id }, dto) produce? A) 200 OK, and the DTO. B) 201 Created, a Location header for GetById's address, and the DTO. C) 302 to GetById. D) 201 Created, with no body.}}

A checkpoint. What does `CreatedAtAction`, with `GetById`, the new id, and the DTO, produce?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 26-036-1 | Question: What does CreatedAtAction(nameof(GetById), new { id = task.Id }, dto) produce? A) 200 OK, and the DTO. B) 201 Created, a Location header for GetById's address, and the DTO. C) 302 to GetById. D) 201 Created, with no body. Note: It builds the address from the action's route and the id, and sends the DTO as the body.}}

B. 201 Created; a Location header with `GetById`’s address for that id; and the DTO as the body. Not a redirect: the client decides whether to follow the Location.

Update. `HttpPut`, with an id in the address, and a `TaskInput` in the body. The same project check. Then `UpdateAsync`, which you wrote in Chapter 24. It answers with a `SaveResult`: Saved, `NotFound`, or Conflict.

</details>

### PUT: update, or 404, or 409

{{code 26/TaskFlow/Api/TasksApiController.cs 65-80}}

{{code 26/TaskFlow/Api/TasksApiController.cs 73-88}}

`NotFound` becomes a 404. And Conflict becomes a 409 built with Problem, with a title and a detail written for the client’s developer: fetch it again, apply your change, and send it with the new Version. On the edit page, a person saw a message. Here, a program gets a status code it can check. Otherwise, load the saved task and return it, with its new Version, so the client is up to date.

### Done and Delete: 204 No Content

{{code 26/TaskFlow/Api/TasksApiController.cs 92-107}}

The last two actions are one line each. `MarkDone`: post `/api/tasks/id/done`. Delete: the `HttpDelete` method, on the task’s address. Both use the question mark and colon operator: if the repository says it worked, `NoContent`, which is 204. If not, `NotFound`. 204 means: done, and there’s nothing to send back. The client already knows what it deleted.

{{code 26/TaskFlow/Api/TasksApiController.cs 96-111}}

And the helper. If `projectId` isn’t a number, there’s no project, which is fine. Otherwise, `FindAsync` must find it, among this user’s projects. That’s the whole API: about a hundred lines, most of them comments and attributes, because the repository does the real work.

### The API in TaskFlow’s log

The real output of the first 22 API requests:

```
GET /api/tasks -> 401 in 227 ms
GET /api/tasks/2 -> 401 in 6 ms
GET /api/tasks -> 200 in 59 ms
GET /api/tasks/2 -> 200 in 81 ms
GET /api/tasks/99 -> 404 in 17 ms
GET /api/tasks/abc -> 404 in 128 ms
POST /api/tasks -> 400 in 11 ms
GET /api/tasks -> 200 in 3 ms
GET /api/tasks -> 200 in 3 ms
POST /api/tasks -> 201 in 70 ms
GET /api/tasks -> 200 in 7 ms
POST /api/tasks -> 400 in 7 ms
POST /api/tasks/4/done -> 204 in 79 ms
GET /api/tasks -> 200 in 4 ms
POST /api/tasks -> 201 in 22 ms
POST /api/tasks -> 400 in 1 ms
POST /api/tasks -> 400 in 2 ms
POST /api/tasks -> 400 in 2 ms
POST /api/tasks -> 201 in 8 ms
GET /api/tasks/6 -> 200 in 2 ms
PUT /api/tasks/6 -> 200 in 42 ms
PUT /api/tasks/6 -> 409 in 6 ms
```

The `RequestTimingMiddleware` you wrote in [Chapter 21](../ch21/2-the-pipeline-in-depth.md) logs every request, including API calls. Here are the first 22 API requests from this chapter’s capture, as the server saw them: the method, the address, the status, and the time. The 401s at the start, before signing in. The two hundreds, 404s and four hundreds of the experiments. And at the end, the PUT that got 409. Notice how fast they are: mostly a few milliseconds, once the app has warmed up.

The first requests are slower, while things load for the first time. A log like this is often the first place to look when a client says the API doesn’t work.

### The same SQL as the page

{{picture 26-042-0 | The same SQL as the page. Text in a terminal window. The text of the lesson describes it.}}

And here’s the SQL behind get `/api/tasks`. It’s exactly the query the task list page runs: tasks, with a left join to projects, where `userId` is the signed-in user’s, sorted. The API didn’t need a single new query. The DTO is made afterwards, in C#, from the loaded entities. A small observation: the query loads every column, including `userId`, and then `TaskDto.From` leaves some out. For TaskFlow, that’s fine. For very large lists, you could select only the DTO’s fields directly in the query, with Select, as you did for project summaries in Chapter 24.

### What changed in TaskFlow in this chapter

{{picture 26-043-0 | What changed in TaskFlow in this chapter. File; Api/TaskDto.cs; Api/TasksApiController.cs; Program.cs; Controllers/TasksController.cs; Views/Tasks/Quick.cshtml, wwwroot/js/quick.js; TaskFlow.csproj; New or changed; new; new; changed; changed; new; changed; Why; what the API sends; the six endpoints; antiforgery header, OpenAPI; the Quick action; the Quick list page; Microsoft.AspNetCore.OpenApi package}}

Before we call it, here’s everything that changed in TaskFlow in this chapter, so you can compare with your own copy. Two new files in a new Api folder: the DTO, and the API controller. `Program.cs`: two service lines, and Map `OpenAPI`. Tasks Controller: the one-line Quick action. The Quick list’s view and script. And the project file, with the OpenAPI package. No database changes this time: no migration. The API uses the tables you already have.
