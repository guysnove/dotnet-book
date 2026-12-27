---
chapter: 30
lesson: 5
---

# Step 5: the API

### StepsApiController: the same feature, as JSON

{{code 30/TaskFlow/Api/StepsApiController.cs 8-20}}

Step five: the API, for programs. The comment lists its five endpoints, with their answers. And the attributes are exactly those of Chapter 26’s tasks API, copied on purpose. `[ApiController]`: automatic 400 for invalid input. `[SkipStatusCodePages]`: errors stay JSON. `[AutoValidateAntiforgeryToken]`: POST and DELETE need the `X-CSRF-TOKEN` header. `[Produces]`: the answers are JSON. And Chapter 27’s rate limit for the API. Consistency is a feature. Someone who knows the tasks API can guess how the steps API behaves, and they’ll be right.

### The API: reading and adding

{{code 30/TaskFlow/Api/StepsApiController.cs 29-44}}

`GetAll`: `null` from the repository becomes 404. Otherwise, 200, with each step turned into a `StepDto`.

{{code 30/TaskFlow/Api/StepsApiController.cs 48-63}}

`Add`: the same `StepInput` class as the form. If the text is empty, or too long, the `[ApiController]` attribute answers 400 before this code even runs. And on success, `CreatedAtAction`: 201, with a `Location` header pointing at the new step’s own address, built from `GetById`’s route.

### StepDto: only what a program needs

{{code 30/TaskFlow/Api/StepDto.cs 1-9}}

And the DTO, data transfer object, a record, as in Chapter 26: the id, the text, done, and the position. Not the task item navigation property, and not the user. Chapter 26’s case study showed what happens when entities go straight out as JSON: cycles, and data that shouldn’t leave the server.

[Write it here and check it](practice.md#steps-api){ .btn }

### Quick check

{{ask ch30-q51}}

### The API, for real (1)

```text
$ GET /api/tasks/5/steps
200 OK

[
  {
    "id": 1,
    "text": "Buy boxes",
    "done": true,
    "position": 1
  },
  {
    "id": 2,
    "text": "Pack books",
    "done": true,
    "position": 2
  },
  {
  …
```

Here’s the API answering real requests, sent with Ana’s sign-in cookie, and her anti-forgery token for the posts and deletes. GET the steps of her task: 200, and a JSON array, in order of position. The first two are done, as I ticked them on the page. The pages and the API share one database, so they always agree.

### Quick check

{{ask ch30-q52}}

### The API, for real (2)

```text
$ POST /api/tasks/5/steps
  X-CSRF-TOKEN: …
  {"text": "Return the keys"}
201 Created
Location: http://localhost:5135/api/tasks/5/steps/5

{
  "id": 5,
  "text": "Return the keys",
  "done": false,
  "position": 5
}
```

POST a step, “Return the keys”: 201 Created. The `Location` header points at the new step, 5, on task 5. And the body is the new step, at position 5.

```text
$ POST /api/tasks/5/steps
  X-CSRF-TOKEN: …
  {"text": ""}
400 Bad Request

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Text": [
      "Please write what the step is."
    ]
  },
  "traceId": "00-be318f479e65cd8bd3028f98359da8dc-4e565e1648d535a5-00"
}
```

With an empty text: 400, and a problem details object, with the same message as the form: “Please write what the step is.” One rule, written once, working in two places.

### The API, for real (3)

```text
$ POST /api/tasks/5/steps
  X-CSRF-TOKEN: …
  {"text": "yyyy… (121 characters)"}
400 Bad Request

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Text": [
      "A step can be at most 120 characters."
    ]
  },
  "traceId": "00-1a490e5c83f5358d4b756a4c85fbc32e-4850f1b5707b0a4f-00"
}
```

With 121 characters: 400, and the message about 120 characters.

```text
$ POST /api/tasks/999/steps
  X-CSRF-TOKEN: …
  {"text": "Nowhere"}
404 Not Found

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not
  Found","status":404,"traceId":"00-da139f2d3faf29f885b68587d59f960e-61b68b122f4f6618-00"}
$ POST /api/tasks/5/steps
  {"text": "No token"}
400 Bad Request

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Bad
  Request","status":400,"traceId":"00-d8c05e25024e7f8f6790c2242a2caa7d-d9d8cfa2aceeb596-00"}
```

A task that doesn’t exist, 999: 404. And no anti-forgery token: 400, with no body. The request never reached the action. A malicious page could make Ana’s browser send this POST, with her cookie, but it can’t read her token. That’s Chapter 26’s protection, inherited by simply copying an attribute.

### The API, for real (4)

```text
$ POST /api/tasks/5/steps/5/toggle
  X-CSRF-TOKEN: …
200 OK

{
  "id": 5,
  "text": "Return the keys",
  "done": true,
  "position": 5
}
$ DELETE /api/tasks/5/steps/5
  X-CSRF-TOKEN: …
204 No Content

(no body)
```

Toggle the new step: 200, and the step, now with `"done": true`. Delete it: 204 No Content.

```text
$ DELETE /api/tasks/5/steps/5
  X-CSRF-TOKEN: …
404 Not Found

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not
  Found","status":404,"traceId":"00-83258ec05607f1a9b43d5f152534e6b4-5cac093ef3694096-00"}
```

And delete it again: 404. It’s gone. A program can safely retry a delete: the second answer just says there’s nothing left to delete.

### Ben tries Ana’s steps

```text
$ GET /api/tasks/5/steps
404 Not Found
$ POST /api/tasks/5/steps/1/toggle
  X-CSRF-TOKEN: …
404 Not Found
$ DELETE /api/tasks/5/steps/1
  X-CSRF-TOKEN: …
404 Not Found
$ GET /tasks/5   # the page, in Ben's browser
Page not found - TaskFlow (dev)
```

Then I registered Ben, in a separate browser, and he tried Ana’s task and steps, with his own valid token. GET the steps: 404. Toggle her first step: 404. Delete it: 404. And the task’s page, in his browser: “page not found”. Criterion six, by hand. The automated test checks the same thing on every run.

### Criterion 7: deleting a task deletes its steps

```text
$ sqlite3 -header -table taskflow.db 'SELECT Id, Text, Done, Position, TaskItemId FROM Steps …'
+----+-----------------+------+----------+------------+
| Id |      Text       | Done | Position | TaskItemId |
+----+-----------------+------+----------+------------+
| 1  | Buy boxes       | 1    | 1        | 5          |
| 2  | Pack books      | 1    | 2        | 5          |
| 3  | Label every box | 0    | 3        | 5          |
| 4  | Book the van    | 0    | 4        | 5          |
| 6  | <b>Bold?</b>    | 0    | 6        | 5          |
| 7  | Step one        | 0    | 1        | 6          |
| 8  | Step two        | 0    | 2        | 6          |
+----+-----------------+------+----------+------------+
```

And criterion seven, checked in the database itself. Here’s the `Steps` table, with sqlite3. Ana’s checklist on task 5, and two steps on a short-lived task, 6. Notice the positions on task 5: 1 to 4, then 6. The step at position 5, “Return the keys”, was deleted. Positions only need to be in order; gaps don’t matter.

```text
$ DELETE /api/tasks/6   # Ana deletes 'Short-lived task'
$ sqlite3 taskflow.db 'SELECT count(*) FROM Steps WHERE TaskItemId = 6;'
0
```

Then Ana deleted the short-lived task, through the API. Count the steps of that task: zero. The task repository only removed the task. Its steps were removed by the database, because of `ON DELETE CASCADE`. A detail for the curious: sqlite3, on the command line, has foreign keys switched off by default, for old compatibility reasons: `PRAGMA foreign_keys` says 0. Entity Framework Core switches them on for every connection it opens, which is why the cascade worked. If you delete rows by hand in sqlite3, remember to switch them on first.

### The SQL of that delete

```text
# what EF Core sent
SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority",
  "t"."ProjectId", "t"."Title", "t"."UserId", "t"."Version"
FROM "Tasks" AS "t"
WHERE "t"."UserId" = @userId AND "t"."Id" = @id
LIMIT 1
-- parameters: @userId='?' (DbType = Int32), @id='?' (DbType = Int32)

DELETE FROM "Tasks"
WHERE "Id" = @p0 AND "Version" = @p1
RETURNING 1;
-- parameters: @p0='?' (DbType = Int32), @p1='?' (DbType = Int32)
```

And the proof that the database did the work: the SQL Entity Framework sent for that delete. A `SELECT`, to find the task, through `MyTasks`. Then one `DELETE`, from `Tasks`, with the version check from Chapter 24. Not a single statement about `Steps`. The two steps disappeared because of the foreign key’s `ON DELETE CASCADE`, inside the database.

### Quick check

{{ask ch30-q53}}

### The OpenAPI document noticed

```text
# paths in /openapi/v1.json that contain "steps", and their methods
/api/tasks/{taskId}/steps: GET, POST
/api/tasks/{taskId}/steps/{stepId}: DELETE, GET
/api/tasks/{taskId}/steps/{stepId}/toggle: POST
```

And a bonus from Chapter 26: the OpenAPI document, in Development, already describes the new endpoints, with no extra work. Here are its paths that contain steps, with their methods. A program’s developer can read this, or generate a client from it.
