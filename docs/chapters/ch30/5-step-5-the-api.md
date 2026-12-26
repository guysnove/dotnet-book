---
chapter: 30
lesson: 5
---

# Step 5: the API

### StepsApiController: the same feature, as JSON

{{code 30/TaskFlow/Api/StepsApiController.cs 8-20}}

Step five: the API, for programs. The comment lists its five endpoints, with their answers. And the attributes are exactly those of Chapter 26’s tasks API, copied on purpose. API controller: automatic 400 for invalid input. `SkipStatusCodePages`: errors stay JSON. `AutoValidateAntiforgeryToken`: posts and deletes need the X CSRF token header. Produces JSON. And Chapter 27’s rate limit for the API. Consistency is a feature. Someone who knows the tasks API can guess how the steps API behaves, and they’ll be right.

### The API: reading and adding

{{code 30/TaskFlow/Api/StepsApiController.cs 29-44}}

Get all: null from the repository becomes 404. Otherwise, 200 with each step turned into a step DTO.

{{code 30/TaskFlow/Api/StepsApiController.cs 48-63}}

Add: the same `StepInput` class as the form. If the text is empty, or too long, the API controller attribute answers 400 before this code even runs. And on success, `CreatedAtAction`: 201 with a Location header pointing at the new step’s own address, built from `GetById`’s route.

### StepDto: only what a program needs

{{code 30/TaskFlow/Api/StepDto.cs 1-9}}

And the DTO, data transfer object, a record, as in Chapter 26: the id, the text, done, and the position. Not the task item navigation property, and not the user. Chapter 26’s case study showed what happens when entities go straight out as JSON: cycles, and data that shouldn’t leave the server.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-103-0 | Question: What would go wrong if the API returned TaskStep entities directly? A) Nothing. B) The Taskitem navigation could pull in the task, its user, and cycles. C) JSON can't hold booleans. D) It would be slower to compile.}}

A checkpoint. What would go wrong if the API returned task step entities directly?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-103-2 | Question: What would go wrong if the API returned TaskStep entities directly? A) Nothing. B) The Taskitem navigation could pull in the task, its user, and cycles. C) JSON can't hold booleans. D) It would be slower to compile. Note: Entities aren't designed to leave the server; DTOs are.}}

B. The task item navigation property could pull in the task, then its user, with the password hash, and loops back to the steps. Chapter 26’s case study saw exactly that kind of cycle. A DTO sends only what you choose.

</details>

### The API, for real (1)

{{picture 30-104-0 | The API, for real (1). Text in a terminal window. The text of the lesson describes it.}}

Here’s the API answering real requests, sent with Ana’s sign-in cookie, and her anti-forgery token for the posts and deletes. Get the steps of her task: 200 and a JSON array, in order of position. The first two are done, as I ticked them on the page. The pages and the API share one database, so they always agree.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-105-0 | Question: Why does StepsApiController use StepInput and not TaskStep as its parameter? A) TaskStep is too big. B) A program could otherwise set Bone, Position or TaskItemId (over-posting). C) Records are required. D) No reason.}}

A checkpoint. Why does the API’s add action take a step input, and not a task step?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-105-1 | Question: Why does StepsApiController use StepInput and not TaskStep as its parameter? A) TaskStep is too big. B) A program could otherwise set Done, Position or TaskItemId (over-posting). C) Records are required. D) No reason. Note: Input classes accept only what a client may change.}}

B. With `TaskStep`, a program could send done, position, or even another task item id, and they’d be bound. That’s over-posting. Step input accepts only the text.

{{picture 30-106-1 | The API, for real (2). Text in a terminal window. The text of the lesson describes it.}}

Post a step: return the keys. 201 created. The Location header points at the new step, 5, on task 5. And the body is the new step, at position five.

{{picture 30-107-0 | The API, for real (2). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - adding a step; $ POST /api/tasks/5/steps; X-CSRF-TOKEN: {"text": ""}; 400 Bad Request; "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1", "title": "One or more validation errors occurred.", "status": 400, "errors": {; "Text": [; "Please write what the step is."; "traceId":}}

With an empty text: 400, and a problem details object, with the same message as the form: please write what the step is. One rule, written once, working in two places.

</details>

### The API, for real (3)

{{picture 30-108-0 | The API, for real (3). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 more answers; $ POST /api/tasks/5/steps; X-CSRF-TOKEN: {"text": (121 characters); 400 Bad Request; "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1", "title": "One or more validation errors occurred.", "status": 400, "errors": {; "Text": [; "A step can be at most 120 characters."; "traceId":}}

121 characters: 400, a step can be at most 120 characters.

{{picture 30-109-0 | The API, for real (3). Text in a terminal window. The text of the lesson describes it.}}

A task that doesn’t exist, 999: 404. And no anti-forgery token: 400 with no body. The request never reached the action. A malicious page could make Ana’s browser send this post, with her cookie, but it can’t read her token. That’s Chapter 26’s protection, inherited by simply copying an attribute.

### The API, for real (4)

{{picture 30-110-0 | The API, for real (4). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 toggle, read, delete; $ POST /api/tasks/5/steps/5/toggle; X-CSRF-TOKEN: 200 OK; "text": "Return the keys", "done": true, "position": 5; $ DELETE /api/tasks/5/steps/5; X-CSRF-TOKEN: .. 204 No Content; (no body)}}

Toggle the new step: 200 and the step, now done: true. Delete it: 204 no content.

{{picture 30-111-0 | The API, for real (4). Text in a terminal window. The text of the lesson describes it.}}

And delete it again: 404. It’s gone. A program can safely retry a delete: the second answer just says there’s nothing left to delete.

### Ben tries Ana’s steps

{{picture 30-112-0 | Ben tries Ana’s steps. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - requests sent with Ben's cookies and token; $ GET /api/tasks/5/steps; 404 Not Found; $ POST /api/tasks/5/steps/1/toggle; 404 Not Found; $ DELETE /api/tasks/5/steps/1; 404 Not Found; $ GET /tasks/5 # the page, in Ben's browser; Page not found - TaskFlow (dev)}}

Then I registered Ben, in a separate browser, and he tried Ana’s task and steps, with his own valid token. Get the steps: 404. Toggle her first step: 404. Delete it: 404. And the task’s page, in his browser: page not found. Criterion six, by hand. The automated test checks the same thing on every run.

### Criterion 7: deleting a task deletes its steps

{{picture 30-113-0 | Criterion 7: deleting a task deletes its steps. Text in a terminal window. The text of the lesson describes it.}}

And criterion seven, checked in the database itself. Here’s the Steps table, with sqlite three. Ana’s checklist on task 5, and two steps on a short-lived task, 6. Notice the positions on task 5: one to four, then six. Step five, return the keys, was deleted. Positions only need to be in order; gaps don’t matter.

{{picture 30-114-0 | Criterion 7: deleting a task deletes its steps. Text in a terminal window. The text of the lesson describes it.}}

Then Ana deleted the short-lived task, through the API. Count the steps of that task: zero. The task repository only removed the task. Its steps were removed by the database, because of on delete cascade. A detail for the curious: sqlite three, on the command line, has foreign keys switched off by default, for old compatibility reasons: pragma foreign keys says 0. Entity Framework Core switches them on for every connection it opens, which is why the cascade worked. If you delete rows by hand in sqlite three, remember to switch them on first.

### The SQL of that delete

{{picture 30-115-0 | The SQL of that delete. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, DELETE /api/tasks/6; $ # what EF Core sent; SELECT "t"."Id", "t"."CreatedOn", "t"."Done", "t"."Due", "t"."Notes", "t"."Priority", "t"."Title", "t"."UserId", "t"."Version"; FROM "Tasks" AS "t"; WHERE "t"."UserId" = @userId AND "t"."Id" = @id; LIMIT 1; -- parameters: @userId='?' (DbType = Int32), @id='?' (DbType = Int32); DELETE FROM "Tasks"; WHERE "Id" = @pO AND "Version" = @p1; RETURNING 1; -- parameters: (DbType = Int32), (DbType = Int32)}}

And the proof that the database did the work: the SQL Entity Framework sent for that delete. A select, to find the task, through My Tasks. Then one delete, from Tasks, with the version check from Chapter 24. Not a single statement about Steps. The two steps disappeared because of the foreign key’s on delete cascade, inside the database.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-116-0 | Question: A program sends DELETE /api/tasks/3/steps/7 twice. What are the two answers? A) 204, then 204. B) 204, then 404. C) 404, then 204. D) 200, then 500.}}

A checkpoint. A program sends the same delete twice. What are the two answers?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-116-2 | Question: A program sends DELETE /api/tasks/3/steps/7 twice. What are the two answers? A) 204, then 204. B) 204, then 404. C) 404, then 204. D) 200, then 500. Note: The first deletes it; the second finds nothing to delete.}}

B. 204, then 404, exactly as you saw. The end state is the same, the step is gone, so it’s safe for a program to retry a delete when it isn’t sure the first one arrived.

</details>

### The OpenAPI document noticed

{{picture 30-117-0 | The OpenAPI document noticed. Real output - .NET SDK 10.0.114 EF Core 10.0.14 - /openapi/v1.json (Development), the paths with "steps"; $ # paths in /openapi/v1.json that contain "steps", and their methods; /api/tasks/{taskId}/steps: GET, POST; /api/tasks/{taskId}/steps/{stepId}: DELETE, GET; /api/tasks/{taskId}/steps/{stepId}/toggle: POST}}

And a bonus from Chapter 26: the OpenAPI document, in Development, already describes the new endpoints, with no extra work. Here are its paths that contain steps, with their methods. A program’s developer can read this, or generate a client from it.
