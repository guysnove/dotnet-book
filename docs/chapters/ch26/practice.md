---
chapter: 26
---

# Practice for chapter 26

Write your program in the box and select “Check my answer”. The page runs it with several tests and shows what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

These are web apps, and a web page can’t run a real server. So each box has one more file: a tiny copy of ASP.NET Core. Your code is the same as in a real project. `Server.Get(…)` sends a request to your app, like curl does, and `Server.Post(…)`, `Server.Put(…)` and `Server.Delete(…)` send the others. Error answers are shorter than the real ones: they have no `type` and no `traceId`. Pictures, `.cshtml` views and real addresses still need your own computer.

All results quoted here were produced by the code in `code/26/` on Sunday 08 November 2026 with .NET SDK 10.0.114.

## Guided exercise 1 — meet your API with curl
1. Run TaskFlow (`dotnet run` in `code/26/TaskFlow`). In a terminal: `curl -i localhost:5135/api/tasks` → **401 Unauthorized**, `Content-Length: 0`.
2. Sign in in the browser, open `http://localhost:5135/api/tasks` → your tasks as JSON (tick *Pretty-print*).
3. Open `/api/tasks/99` → JSON 404 (ProblemDetails). Open `/api/tasks/abc` → an **HTML** "Page not found": no action matches, so `[SkipStatusCodePages]` never applies.
4. Copy the `TaskFlow.SignIn` cookie (F12 → Application → Cookies), then `curl -i localhost:5135/api/tasks -H "Cookie: TaskFlow.SignIn=…"` → 200 and the same JSON.

## Guided exercise 2 — watch the Quick list work
1. Open `/tasks/quick`, press F12 → Network, filter *Fetch/XHR*, reload → `GET /api/tasks` 200.
2. Add "Water plants" → `POST /api/tasks` 201, then `GET /api/tasks` 200.
3. Click the POST → Headers (find `X-CSRF-TOKEN`) and Payload (your JSON).
4. Add "ab" → POST 400; Response shows the ProblemDetails with "A title needs 3 to 80 characters."

## Build the API yourself

Two steps from the lessons, before you use the real one.

{{exercise task-dto}}

{{exercise tasks-api}}

## Guided exercise 3 — a body for the minimal API's 404
1. Run `code/26/MinimalApiLab`; `curl -i localhost:5461/menu/9` → 404, `Content-Length: 0`.
2. In `Program.cs`, right after `var app = builder.Build();`, add `app.UseStatusCodePages();`.
3. Run again, repeat the curl. Real result:
```
HTTP/1.1 404 Not Found
Content-Type: application/problem+json

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a7f04058b2025353651e5112d8f5bbd3-5ae913b508ff007c-00"}
```
4. Remove `public` from `NewMenuItem`, rebuild, POST `{"name":"","price":99}` → **201** (no validation!). Put `public` back and check you get 400 again.

{{exercise cafe-api}}

## Independent exercise A — a projects API
Add `GET /api/projects` (the signed-in user's projects with task counts) and `GET /api/projects/{id}` (the project and its tasks as `TaskDto`s). Other users' projects → 404. Hint: `IProjectRepository` already has `GetSummariesAsync` and `FindWithTasksAsync`.

{{exercise projects-api}}

## Independent exercise B — a Delete button on the Quick list
Add a Delete button to every line of the Quick list. It sends `DELETE /api/tasks/{id}` with the `X-CSRF-TOKEN` header, then redraws the list.

Test both as Ana and as Ben (two accounts). Solutions: `code/26/Solutions/TaskFlowPractice`, and the answers at the end of this page.

{{exercise quick-delete}}

## Challenges (no solutions provided)
- Make every unknown `/api/…` address answer with a JSON 404 (hint: look up `MapFallback`).
- Quick list: clear the message and the text box after a successful action.
- `GET /api/tasks?done=false`: only open tasks.
- Ask before deleting, or offer Undo for a few seconds.

## Test plan for any endpoint
| Test | Expect |
|---|---|
| Not signed in | 401 |
| Valid request | 200 / 201 / 204 and the right body |
| Each validation rule broken | 400 with that field's message |
| Broken JSON, wrong Content-Type | 400 / 415 |
| Another user's id | 404 |
| Extra fields (id, userId, done) | ignored — check the database |
| Stale Version on update | 409 |
| No anti-forgery token (cookie APIs) | 400 |

## Answers

All outputs below are real, captured from `code/26/Solutions/TaskFlowPractice` (port 5471).

<details class="answer" markdown="1"><summary>A. ProjectsApiController</summary>

`Api/ProjectsApiController.cs`:
```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services;

namespace TaskFlow.Api;

// Independent exercise A (Chapter 26): the signed-in user's projects, as JSON.
[ApiController]
[Route("api/projects")]
[SkipStatusCodePages]
[AutoValidateAntiforgeryToken]
[Produces("application/json")]
public class ProjectsApiController : ControllerBase
{
    private readonly IProjectRepository _projects;

    public ProjectsApiController(IProjectRepository projects) => _projects = projects;

    // GET /api/projects  ProjectSummary is already a safe shape: id, name, description, counts.
    [HttpGet]
    public Task<List<Models.ProjectSummary>> GetAll() => _projects.GetSummariesAsync();

    // GET /api/projects/1  the project, with its tasks as TaskDtos
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _projects.FindWithTasksAsync(id);
        if (project is null)
        {
            return NotFound();
        }
        return new ProjectDto(project.Id, project.Name, project.Description,
                              project.Tasks.Select(TaskDto.From).ToList());
    }
}

// A project, with its tasks. A record, like TaskDto: only what a client needs.
public record ProjectDto(int Id, string Name, string? Description, List<TaskDto> Tasks);

```
Why no new DTO for the list: `ProjectSummary` already contains only chosen, safe fields (id, name, description, counts).

Tested as Ana:
```
GET /api/projects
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

```
GET /api/projects/1
200 OK

{
  "id": 1,
  "name": "Office move",
  "description": "Moving to the new building",
  "tasks": [
    {
      "id": 4,
      "title": "Call supplier",
      "priority": "High",
      "due": "2026-11-09",
      "done": false,
      "notes": null,
      "projectId": 1,
      "projectName": "Office move",
      "createdOn": "2026-11-08",
      "version": 0
    }
  ]
}
```

```
GET /api/projects/99
404 Not Found

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not
  Found","status":404,"traceId":"00-4383a77c36ca5bfeea69eabbb6ebbfac-5203db27ee2f94e8-00"}
```

As Ben: `GET /api/projects` → 200 `[]`; `GET /api/projects/1` → 404 Not Found.

</details>

<details class="answer" markdown="1"><summary>B. Delete button (wwwroot/js/quick.js)</summary>

```javascript
        // Independent exercise B: a Delete button for every task.
        const remove = document.createElement("button");
        remove.className = "btn btn-sm btn-outline-danger ms-2";
        remove.textContent = "Delete";
        remove.addEventListener("click", () => deleteTask(task.id));
        item.append(remove);
        list.append(item);

// DELETE /api/tasks/{id}: 204 when deleted, 404 if it was already gone.
async function deleteTask(id) {
    const response = await fetch(`/api/tasks/${id}`, { method: "DELETE", headers: { "X-CSRF-TOKEN": toke…
    message.textContent = response.status === 204 ? "" : `Not deleted (${response.status}).`;
    await loadTasks();
}
```
Tested: clicking Delete next to "Plan team lunch" sent: DELETE /api/tasks/2 -> 204, GET /api/tasks -> 200. Remaining list: Write report, Call supplier, Renew licence.

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3 (UseStatusCodePages in MinimalApiLab)</summary>

```
HTTP/1.1 404 Not Found
Content-Type: application/problem+json

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a7f04058b2025353651e5112d8f5bbd3-5ae913b508ff007c-00"}
```

And with `record` instead of `public record` (captured):
```
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: (the date and time)
Server: Kestrel
Location: /menu/4
Transfer-Encoding: chunked

{"id":4,"name":"","price":99}
```

</details>

<details class="answer" markdown="1"><summary>Reference: every TaskFlow API answer captured for the chapter</summary>

| Request | Answer |
|---|---|
| `POST /api/tasks` (post_ok) | 201 Created |
| `POST /api/tasks` (post_bad) | 400 Bad Request |
| `POST /api/tasks` (post_project) | 400 Bad Request |
| `POST /api/tasks` (post_badjson) | 400 Bad Request |
| `POST /api/tasks` (post_extra) | 201 Created |
| `GET /api/tasks/6` (get_new) | 200 OK |
| `PUT /api/tasks/6` (put_ok) | 200 OK |
| `PUT /api/tasks/6` (put_stale) | 409 Conflict |
| `POST /api/tasks/6/done` (done_ok) | 204 No Content |
| `DELETE /api/tasks/6` (delete_ok) | 204 No Content |
| `DELETE /api/tasks/6` (delete_again) | 404 Not Found |
| `DELETE /api/tasks/2` (delete_notoken) | 400 Bad Request |
| `GET /api/tasks` (ben_list) | 200 OK |
| `GET /api/tasks/2` (ben_task2) | 404 Not Found |
| `DELETE /api/tasks/2` (ben_delete2) | 404 Not Found |
| `PUT /api/tasks/2` (ben_put2) | 404 Not Found |
| `DELETE /api/tasks/2` (ben_with_ana_token) | 400 Bad Request |

</details>

<details class="answer" markdown="1"><summary>The case study (CaseEntityApi)</summary>

| Request | Answer |
|---|---|
| `GET /api/tasks`  (case_ben_empty) | 200 OK |
| `GET /api/tasks`  (case_list) | 500 Internal Server Error |
| `POST /api/tasks` {"title": "Plain task"} (case_post_plain) | 201 Created |
| `POST /api/tasks` {"title": "Surprise from Ana", "userId": 2, "done": true} (case_post_extra) | 201 Created |
| `POST /api/tasks` {"title": "Take over", "id": 1} (case_post_id) | 500 Internal Server Error |
| `GET /api/tasks`  (case_ben_after) | 200 OK |

Database afterwards:
```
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

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/26).
