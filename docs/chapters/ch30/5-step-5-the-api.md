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

{{picture 30-103-0 | CHECKPOINT - PAUSE AND THINK. What would go wrong if the API returned TaskStep entities directly? The TaskItem navigation could pull in the A) Nothing bs ] task, its user, and cycles @ JSON can't hold booleans D It would be slower to compile}}

A checkpoint. What would go wrong if the API returned task step entities directly?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-103-2 | CHECKPOINT - PAUSE AND THINK. What would go wrong if the API returned TaskStep entities directly? The TaskItem navigation could pull in the A) Nothing Oo task, its user, and cycles rc) JSON can't hold booleans D It would be slower to compile Entities aren't designed to leave the server; DTOs are.}}

B. The task item navigation property could pull in the task, then its user, with the password hash, and loops back to the steps. Chapter 26’s case study saw exactly that kind of cycle. A DTO sends only what you choose.

</details>

### The API, for real (1)

{{picture 30-104-0 | The API, for real (1). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - requests sent with Ana's cookies and token $ GET /api/tasks/5/steps 200 OK [ ( One)? al, 'text': 'Buy boxes', 'done': true, 'position': 1 Be ( Oris 2p 'text': 'Pack books', 'done': true, 'position': 2 By (}}

Here’s the API answering real requests, sent with Ana’s sign-in cookie, and her anti-forgery token for the posts and deletes. Get the steps of her task: 200 and a JSON array, in order of position. The first two are done, as I ticked them on the page. The pages and the API share one database, so they always agree.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-105-0 | CHECKPOINT - PAUSE AND THINK. Why does StepsApiController use Stepinput and not TaskStep as its parameter? A program could otherwise set Done, A) TaskStep is too big bs ) Position or TaskItemId (over-posting) c) Records are required D No reason}}

A checkpoint. Why does the API’s add action take a step input, and not a task step?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-105-1 | CHECKPOINT - PAUSE AND THINK. Why does StepsApiController use StepInput and not TaskStep as its parameter? A program could otherwise set Done, A) TaskStep is too big cs ) Position or TaskItemId (over-posting) rc) Records are required D ) No reason Input classes accept only what a client may change.}}

B. With `TaskStep`, a program could send done, position, or even another task item id, and they’d be bound. That’s over-posting. Step input accepts only the text.

{{picture 30-106-1 | The API, for real (2). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - adding a step $ POST /api/tasks/5/steps X-CSRF-TOKEN: .. ('text': 'Return the keys') 201 Created Location: http://Localhost:5135/api/tasks/5/steps/5 ( 'id': 5, 'text': 'Return the keys', 'done': false, 'yosition': 5 )}}

Post a step: return the keys. 201 created. The Location header points at the new step, 5, on task 5. And the body is the new step, at position five.

{{picture 30-107-0 | The API, for real (2). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - adding a step $ POST /api/tasks/5/steps X-CSRF-TOKEN: .. ('text': '') 400 Bad Request ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.1', 'title': 'One or more validation errors occurred.', 'status': 400, 'errors': ( 'Text': [ 'Please write what the step is.' ] Bo 'traceld': '00-be318F479e65cd8bd3028F98359da8dc-4e565e1648d535a5 -00…}}

With an empty text: 400, and a problem details object, with the same message as the form: please write what the step is. One rule, written once, working in two places.

</details>

### The API, for real (3)

{{picture 30-108-0 | The API, for real (3). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - more answers $ POST /api/tasks/5/steps X-CSRF-TOKEN: .. ('text': 'yyyy.. (121 characters) ') 400 Bad Request ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.1', 'title': 'One or more validation errors occurred.', 'status': 400, 'errors': ( 'Text': [ 'A step can be at most 120 characters.' ] Bo 'traceld': '00-1a490e5c83f5358d4b756a4…}}

121 characters: 400, a step can be at most 120 characters.

{{picture 30-109-0 | The API, for real (3). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - more answers $ POST /api/tasks/999/steps X-CSRF-TOKEN: .. ('text': 'Nowhere') 404 Not Found ('type':'https://tools.ietf.org/html/rfc9110#section-15.5.5', 'title': 'Not Found', 'status':404,'traceld' : '00-da139f2d3faf29F885b68587d59F960e -61b68b122F4F6618-00') $ POST /api/tasks/5/steps ('text': 'No token') 400 Bad Request ('type':'https://tool…}}

A task that doesn’t exist, 999: 404. And no anti-forgery token: 400 with no body. The request never reached the action. A malicious page could make Ana’s browser send this post, with her cookie, but it can’t read her token. That’s Chapter 26’s protection, inherited by simply copying an attribute.

### The API, for real (4)

{{picture 30-110-0 | The API, for real (4). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - toggle, read, delete $ POST /api/tasks/5/steps/5/toggle X-CSRF-TOKEN: .. 200 OK ( Miel's By 'text': 'Return the keys', 'done': true, 'position': 5 Ip $ DELETE /api/tasks/5/steps/5 X-CSRF-TOKEN: .. 204 No Content (no body)}}

Toggle the new step: 200 and the step, now done: true. Delete it: 204 no content.

{{picture 30-111-0 | The API, for real (4). Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - toggle, read, delete $ DELETE /api/tasks/5/steps/5 X-CSRF-TOKEN: .. 404 Not Found ('type':'https://tools.ietf.org/html/rfc9110#section-15.5.5', 'title': 'Not Found', 'status':404,'traceId' : '00-83258ec05607F1a9b43d5f152534e6b4 -5cac093eFf3694096-00')}}

And delete it again: 404. It’s gone. A program can safely retry a delete: the second answer just says there’s nothing left to delete.

### Ben tries Ana’s steps

{{picture 30-112-0 | Ben tries Ana’s steps. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - requests sent with Ben's cookies and token $ GET /api/tasks/5/steps 404 Not Found $ POST /api/tasks/5/steps/1/toggle X-CSRF-TOKEN: .. 404 Not Found $ DELETE /api/tasks/5/steps/1 X-CSRF-TOKEN: .. 404 Not Found $ GET /tasks/5 # the page, in Ben's browser Page not found - TaskFlow (dev)}}

Then I registered Ben, in a separate browser, and he tried Ana’s task and steps, with his own valid token. Get the steps: 404. Toggle her first step: 404. Delete it: 404. And the task’s page, in his browser: page not found. Criterion six, by hand. The automated test checks the same thing on every run.

### Criterion 7: deleting a task deletes its steps

{{picture 30-113-0 | Criterion 7: deleting a task deletes its steps. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - sqlite3 on TaskFlow's database (Development) $ sqlite3 -header -table taskflow.db 'SELECT Id, Text, Done, Position, TaskItemId FROM Steps ..' 4-7 --$-- 2-2-2 ----------- 4-2-2 - --4------- 2-4 ------ 2-5 --4 | Id | Text | Done | Position | TaskItemId | $o-- $222 2-2-2 - = --- 2-2-4 - - 2-2 -- $4 -- = == 4 | 1 | Buy box…}}

And criterion seven, checked in the database itself. Here’s the Steps table, with sqlite three. Ana’s checklist on task 5, and two steps on a short-lived task, 6. Notice the positions on task 5: one to four, then six. Step five, return the keys, was deleted. Positions only need to be in order; gaps don’t matter.

{{picture 30-114-0 | Criterion 7: deleting a task deletes its steps. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - sqlite3 on TaskFlow's database (Development) $ DELETE /api/tasks/6 # Ana deletes 'Short-lived task' sqlite3 taskflow.db 'SELECT count(*) FROM Steps WHERE TaskItemId = 6;' 0}}

Then Ana deleted the short-lived task, through the API. Count the steps of that task: zero. The task repository only removed the task. Its steps were removed by the database, because of on delete cascade. A detail for the curious: sqlite three, on the command line, has foreign keys switched off by default, for old compatibility reasons: pragma foreign keys says 0. Entity Framework Core switches them on for every connection it opens, which is why the cascade worked. If you delete rows by hand in sqlite three, remember to switch them on first.

### The SQL of that delete

{{picture 30-115-0 | The SQL of that delete. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow's console, DELETE /api/tasks/6 $ # what EF Core sent SELECT 't'.'Id', 't'.'CreatedOn', 't'.'Done', 't'.'Due', 't'.'Notes', 't'.'Priority', 't'.'ProjectId', 't'.'Title', 't'.'UserId', 't'.'Version' FROM 'Tasks' AS 't' WHERE 't'.'UserId' = @userId AND 't'.'Id' = @id LIMIT 1 -- parameters: @userId='?' (DbType = Int32), @id='?' (DbType =…}}

And the proof that the database did the work: the SQL Entity Framework sent for that delete. A select, to find the task, through My Tasks. Then one delete, from Tasks, with the version check from Chapter 24. Not a single statement about Steps. The two steps disappeared because of the foreign key’s on delete cascade, inside the database.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-116-0 | CHECKPOINT - PAUSE AND THINK. A program sends DELETE /api/tasks/3/steps/7 twice. What are the two answers? © 204, then 204 © 204, then 404 © 404, then 204 © 200, then 500}}

A checkpoint. A program sends the same delete twice. What are the two answers?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-116-2 | CHECKPOINT - PAUSE AND THINK. A program sends DELETE /api/tasks/3/steps/7 twice. What are the two answers? © 204, then 204 © 404, then 204 © 200, then 500 The first deletes it; the second finds nothing to delete.}}

B. 204, then 404, exactly as you saw. The end state is the same, the step is gone, so it’s safe for a program to retry a delete when it isn’t sure the first one arrived.

</details>

### The OpenAPI document noticed

{{picture 30-117-0 | The OpenAPI document noticed. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - /openapi/v1.json (Development), the paths with 'steps' $ # paths in /openapi/v1.json that contain 'steps', and their methods /api/tasks/(taskId)/steps: GET, POST /api/tasks/(taskId)/steps/(stepId): DELETE, GET /api/tasks/(taskId)/steps/(stepId)/toggle: POST}}

And a bonus from Chapter 26: the OpenAPI document, in Development, already describes the new endpoints, with no extra work. Here are its paths that contain steps, with their methods. A program’s developer can read this, or generate a client from it.
