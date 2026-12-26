---
chapter: 26
lesson: 1
---

# What an API is

## A motivating example {: data-t="187" }

### A motivating example: a phone app

{{picture 26-003-0 | A motivating example: a phone app. "Can our phone app show my tasks?"; The app needs the tasks — not a page with menus, buttons and styles around them.}}

Let’s start with a realistic request. TaskFlow’s users like it, and someone asks: can our phone app show my tasks? Or: can I write a small script that adds a task every Monday? Or: can the task list update without reloading the whole page? In all three cases, the program needs the tasks themselves: titles, due dates, done or not. It doesn’t need menus, buttons, styles and footers around them. Today, TaskFlow can only send pages.

So a program would have to download a whole page, and dig the tasks out of the HTML. That’s fragile: change one class name in a view, and the program breaks.

### Three clients, one API

{{picture 26-004-0 | Three clients, one API. client Example What it needs from TaskFlow; A page the Quick list in this chapter the list, add, done: small JSON JavaScript answers A phone app "show my tasks on my phone" the same data, its own screens; A script or another; "add a task every Monday" create tasks without a browser server}}

Here are the three kinds of client this chapter has in mind. JavaScript in a page: you’ll build one, the Quick list, which adds tasks and marks them done without reloading. A phone app, which draws its own screens, and only needs the data. And a script, or another server, which does something automatically, without any screen at all. One API serves all three, which is why its rules must be clear and consistent.

### Pages and APIs

{{picture 26-005-0 | Pages and APIs. A page An API; for a person for a program; GET /tasks GET /api/tasks Content-Type: text/html Content-Type: application/json the data, wrapped in layout and styles only the data; errors: a friendly page errors: a status code, and JSON; Same tasks, same database, same rules. Only the format of the answer changes.}}

So TaskFlow will offer the same data in two forms. A page, for a person. Get `/tasks` answers with HTML: the data, wrapped in a layout. When something goes wrong, the person sees a friendly page explaining it. And an API, for a program. Get `/api/tasks` answers with JSON: only the data. When something goes wrong, the program gets a status code it can check, and a short JSON description of the problem. No page, because nobody would read it. Same tasks, same database, same rules about who owns what. Only the format of the answer changes. And as you’ll see, the controllers can share almost everything: the repository you already wrote does the real work.

### The plan for this chapter

{{picture 26-006-0 | The plan for this chapter. 1. What an API is 3. Calling it methods, status codes, JSON curl, sign-in, anti-forgery; 6. Case study 4. JavaScript and OpenAPI entities in, entities out a page that uses the API}}

Here’s the plan. First, what an API is: HTTP methods, status codes, and JSON, the vocabulary of every API. Then TaskFlow’s API: a data transfer object, and an API controller. Then calling it, with curl: what happens when you’re not signed in, and why some requests need an anti-forgery token. Then a page that uses the API from JavaScript, and an automatic description of the API, called OpenAPI. Then minimal APIs, a lighter way to write endpoints, with a café menu. And the case study: an API that sends and receives entities directly, and four things that go wrong.

## What an API is {: data-t="390" }

### API: an application programming interface

{{picture 26-007-0 | API: an application programming interface. A set of addresses a program can call, with agreed rules for what to send and what comes back. A web API uses HTTP: the same requests and responses you studied in Chapter 16.}}

API stands for application programming interface. Don’t let the long name worry you. An interface is simply a meeting point: the place where two things connect. A programming interface is a meeting point for programs. A web API is a set of web addresses that a program can call, with agreed rules: what to send, and what comes back. And it uses HTTP, exactly the requests and responses you studied in Chapter 16: a method, an address, headers, and sometimes a body. Nothing new to install. You already know most of what an API needs.

### One real request, taken apart

{{picture 26-008-0 | One real request, taken apart. Part In this request Meaning; Method POST create something Address /api/tasks the collection of tasks Header Content-Type: application/json the body is JSON Header X-CSRF-TOKEN: the anti-forgery token; who is asking (sent by the; Cookie browser); {"title": "Order chairs", "priority": "High", "due": "2026-11-11", 1}; the new task}}

Let’s take one real request apart, the one that created a task later in this chapter. Every API request has the same parts as the page requests you studied in Chapter 16. The method: POST, which means create. The address: `/api/tasks`, the collection of tasks. A header, Content Type: `application/json`. It tells the server how to read the body. Without it, as you’ll see with the minimal API, the server can refuse the request. Another header, carrying the anti-forgery token. More on that later.

The sign-in cookie, which the browser adds by itself. And the body: the new task, as JSON. A title, a priority, a due date, and a project id. That’s all an API request is: text, in a format both sides agreed on.

### JSON: data as text

{{picture 26-009-0 | JSON: data as text. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - GET /api/tasks/2, signed in as Ana (formatted); $ curl Localhost:5135/api/tasks/2 -H "Cookie: "title": "Plan team Lunch", "priority": "High", "due": null, "done": false, "notes": null, "projectId": 1, "projectName": null, "createdOn": "2026-11-08", "version": 0}}

Here’s what TaskFlow’s API sends for one task. This is JSON, which stands for JavaScript Object Notation. You first met it in [Chapter 3](../ch03/2-the-backend.md), and again in Chapter 21, with configuration files. It’s data as plain text, which any language can read: C#, JavaScript, Python, Swift on a phone. Curly braces surround an object. Inside, pairs of a name in quotes, a colon, and a value. Text values are in quotes, like the title. Numbers aren’t, like the id. True and false, and null, which means no value: this task has no due date and no project.

Notice the names: id, title, priority, starting with a small letter. In C#, the properties are Id and Title, with capitals. ASP.NET Core converts the names automatically, because small first letters are the usual style in JSON, and in JavaScript. And notice what’s not here: no HTML, no layout. Just the task.

### JSON’s six kinds of value

{{picture 26-010-0 | JSON’s six kinds of value. JSON; object; array; string"; number; true false; null; Example from TaskFlow; a whole task; the list from /api/tasks; "title": "Plan team lunch"; "done": false; "due": null; C# type; TaskDto; TaskDto> string; int, decimal; bool; a nullable type: DateOnly?}}

JSON has only six kinds of value, which makes it easy for every language to read. Here they are, with examples from TaskFlow, and the C# types they come from. An object, in curly braces: a whole task. In C#, a `TaskDto`. An array, in square brackets: a list, like the one `/api/tasks` returns. A string, in double quotes, like the title. A number, without quotes: the id. JSON doesn’t distinguish whole numbers from decimals. True or false: done.

And null: no value. A due date of null comes from a nullable `DateOnly`. And a date with a value? JSON has no date type, so it’s sent as a string: "2026-11-11", year, month, day. That’s the international standard format, ISO 8601, and every language can read it.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-011-0 | Question: Which of these is valid JSON? A) {title: 'Plan lunch'}. B) {"title": "Plan lunch", "done": false}. C) {"title": "Plan lunch", done}. D) <task title="Plan lunch" />.}}

A quick checkpoint. Which of these is valid JSON?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 26-011-1 | Question: Which of these is valid JSON? A) {title: 'Plan lunch'}. B) {"title": "Plan lunch", "done": false}. C) {"title": "Plan lunch", done}. D) <task title="Plan lunch" />. Note: Names and strings need double quotes; every name needs a value; angle brackets are HTML/XML.}}

B. In JSON, names and text values need double quotes, not single quotes, and every name needs a value. The last one is XML, an older format that some APIs still use.

{{picture 26-012-1 | HTTP methods: what the client wants to do. Method; GET; GET; POST; PUT; DELETE; POST; Address /api/tasks; /api/tasks/2; /api/tasks; /api/tasks/2; /api/tasks/2; /api/tasks/2/done; Meaning; read the list; read one task; create a new task; replace task 2's fields; delete task 2; an action: mark done; Body? no; no; JSON: the task; JSON: the task; no; no}}

In an API, the address names a thing, and the HTTP method says what to do with it. Here are the methods TaskFlow’s API will use. The things are called resources: here, tasks. Get `/api/tasks`: read the list. Get never changes anything. It only reads, so it’s safe to repeat. Get `/api/tasks/2`: read one task, number two. The id is part of the address. Post to `/api/tasks`: create a new task, described in JSON, in the request body. Put to `/api/tasks/2`: replace task two’s fields with the ones in the body. Delete `/api/tasks/2`: delete it.

And post to `/api/tasks/2/done`: an action that doesn’t fit neatly into create, read, update or delete. Using a POST, to a small address under the task, is a common way to express it. This style of design, with resources and methods, is often called REST. You don’t need to know the theory; you need consistent, predictable addresses.

</details>

### Safe, and repeatable

{{picture 26-013-0 | Safe, and repeatable. Method Changes data? Same request twice... Real example; same answer, nothing; GET never changes /api/tasks: 200, 200 PUT yes same final state replace with the same fields DELETE yes same final state (gone) 204, then 404; POST yes two new tasks! each POST creates one}}

Two words you’ll meet in API documentation: safe, and idempotent. Safe means the request never changes anything. Idempotent is a long word for: doing it twice has the same effect as doing it once. GET is safe: it only reads. You can repeat it as often as you like. That’s why browsers and tools feel free to repeat GET requests, and why a GET must never delete or change anything. PUT is idempotent: replacing a task with the same fields twice leaves it in the same state. With TaskFlow’s Version check, the second identical PUT would actually get a 409, because the version moved on. That’s our extra protection, on top of the rule.

DELETE is idempotent too. You saw it for real: the first delete gave 204, the second 404. Different status codes, but the same final state: the task is gone. POST is neither. Two identical POSTs create two tasks. That’s why a phone app shouldn’t blindly retry a POST after a network error: it might create a duplicate.

### Good addresses, and confusing ones

{{picture 26-014-0 | Good addresses, and confusing ones. Confusing Better Why; GET /api/getTasks GET /api/tasks the method already says "get" GET /api/deleteTask?id=2 DELETE /api/tasks/2 a GET must never change data POST /api/task/new POST /api/tasks the new; items; GET /api/tasks/2/Details GET /api/tasks/2 the task's address is the task}}

A few examples of address design. None of the confusing ones would stop working, but they make an API harder to guess and easier to misuse. Get `/api/getTasks` repeats itself. The method already says get. Use nouns in addresses, and let the method be the verb. Get `/api/delete` task: a dangerous one. Tools, browsers, and even link previews in chat apps may send GET requests on their own. A GET that deletes will, one day, delete something by accident. Post `/api/task/new`. Post to the collection, `/api/tasks`, is the usual way to say: add one to this collection.

And the details of task two are simply `/api/tasks/2`. Plural collection names, ids in the path, methods for actions. Consistent addresses are easy to guess, which makes an API pleasant to use.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-015-0 | Question: A phone app loses its connection right after sending POST /api/tasks. Is it safe to just send it again? A) Yes, POST is idempotent. B) Not necessarily: the first POST may have created the task already. C) Yes, the server ignores duplicates. D) No, POST can only be sent once per day.}}

A checkpoint. A phone app loses its connection right after sending a POST to create a task. Is it safe to just send it again?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 26-015-1 | Question: A phone app loses its connection right after sending POST /api/tasks. Is it safe to just send it again? A) Yes, POST is idempotent. B) Not necessarily: the first POST may have created the task already. C) Yes, the server ignores duplicates. D) No, POST can only be sent once per day. Note: POST isn't idempotent: two POSTs, two tasks. The app should check the list first.}}

B. Not necessarily. The first request may have reached the server, and created the task, before the connection dropped. Sending it again creates a second one. A careful app first reads the list, to check.

{{picture 26-016-1 | And PATCH? PATCH: change only some fields. TaskFlow uses PUT (send all editable fields) plus small action addresses like /done.}}

You may also meet a fifth method, PATCH. Where PUT replaces all the editable fields, PATCH changes only some of them: for example, only the title. PATCH sounds convenient, but it raises questions: does a missing field mean leave it alone, or set it to null? TaskFlow avoids that by using PUT, which always sends every editable field, plus small action addresses, like `/done`, for the common one-field changes. Both designs are common; the important thing is to choose one, and document it.

</details>

### Status codes: what happened

{{picture 26-017-0 | Status codes: what happened. Code Name TaskFlow's API sends it when... 200 OK here's what you asked for; 201 Created a task was created: Location says where 204 No Content done, and there's nothing to send back; 400 Bad Request the input is wrong: the body says what; 401 Unauthorized you're not signed in; 404 Not Found no such task (for you); 409 Conflict someone changed the task since you read it; 500 Internal Server Error a bug on the server}}

For a page, the status code mattered less, because a person reads the page. For a program, the status code is the first thing it checks. Here are the ones you’ll see TaskFlow’s API send, all real, later in this chapter. 200 OK: here’s what you asked for. 201 Created: a new task exists now. A Location header tells the client the new task’s address. 204 No Content: it worked, and there’s nothing to send back, for example after a delete. 400 Bad Request: the input is wrong, and the body explains what’s wrong, field by field. 401 Unauthorized. Despite the name, it means: you’re not authenticated.

In other words, please sign in. 404 Not Found: no such task. Or, as you learned in the last chapter, no such task for you. 409 Conflict: somebody changed the task since you read it. You built that check, with the Version column, in Chapter 24. And 500: an error on the server, which means a bug. A well-built API should never send it on purpose. The rule of thumb: codes in the two hundreds mean success, four hundreds mean the client did something wrong, and five hundreds mean the server did.

### Which code? A decision path for TaskFlow’s API

{{picture 26-018-0 | Which code? A decision path for TaskFlow’s API. Signed in? Input valid? no > 401 no > 400 + errors; Success Exists, and yours? 200 - 204 no > 404}}

Here’s the order in which TaskFlow’s API checks a request, and the code each check sends when it fails. Knowing the order helps you read an error quickly. First: are you signed in? If not, 401. This is checked before anything else, by the authorization middleware. Then, for requests that change data: is there a valid anti-forgery token? If not, 400, with just Bad Request. Is the input valid? If not, 400, with the errors, field by field. Does the task exist, and is it yours?

If not, 404. For an update: is the version still the one you read? If not, 409. And if everything passes: success. 200 with data, 201 for something new, 204 with nothing to say.

### 401, 403, or 404?

{{picture 26-019-0 | 401, 403, or 404? Code Means TaskFlow's API; 401 "Who are you?" Sign in first no sign-in cookie; 403 Know who you are; you may not" not used by the tasks API; 404 "There's nothing here (for you)" someone else's task, or no such task}}

Three codes that people often confuse. 401: the server doesn’t know who you are. Sign in, and try again. 403, Forbidden: the server knows who you are, and you’re not allowed. In the last chapter, when Ben opened an admin page, he was sent to the access denied page: that’s the page version of this answer. The tasks API doesn’t use it. And 404: there’s nothing here, at least not for you. For someone else’s task, TaskFlow answers 404 rather than 403, so it doesn’t even confirm that the task exists. You learned that in the IDOR case study.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-020-0 | Question: Ben is signed in and sends GET /api/tasks/2, which is Ana's task. What should he get? A) 200 with the task. B) 401 Unauthorized. C) 403 Forbidden. D) 404 Not Found. Note: Signed in (not 401), and the task isn't his: 404 doesn't confirm it exists. Tested later.}}

A checkpoint. Ben is signed in, and asks for task two, which belongs to Ana. What should he get?

<details class="answer" markdown="1"><summary>Show the answer</summary>

D. 404. Not 401 because he is signed in. And 404 rather than 403 so the API doesn’t confirm that task two exists. You’ll see this answer for real in a few minutes.

</details>

### When something’s wrong: ProblemDetails

{{picture 26-021-0 | When something’s wrong: ProblemDetails. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - GET /api/tasks/99, signed in as Ana; $ curl -i Localhost:5135/api/tasks/99 -H "Cookie: TaskFlow.SignIn-.."; HTTP/1.1 404 Not Found; Content-Type: application/json; charset=utf-8; Date: (the date and time); Server: Kestrel; Transfer-Encoding: chunked; {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not; Found",}}

When an API says no, it should still say why, in a form programs understand. ASP.NET Core uses a standard format for that, called `ProblemDetails`. Here’s a real one: task 99 doesn’t exist. 404 not found. The body is JSON, with a type, which is a link to the part of the HTTP standard that defines the status. A title, Not Found. The status again. And a trace id, which also appears in the server’s logs, so a developer can find exactly this request later. Any client, in any language, can read these fields.

### ProblemDetails: the fields

{{picture 26-022-0 | ProblemDetails: the fields. Field; type; title; status; detail; errors; traceld; In TaskFlow's answers; a link to the HTTP standard's section; "Not Found", "The task was changed..."; 404, 409, 400; "Fetch it again, apply your change..."; "Title": ["A title needs..."]; -00; For; a stable identifier of the problem; a short summary for humans; the status code, repeated; what to do (optional); validation errors, per field; find this request in the logs}}

The `ProblemDetails` format is a published standard, so it’s worth knowing its fields. You’ll see all of them in TaskFlow’s answers. Type: a link identifying the kind of problem. ASP.NET Core uses links to the HTTP standard. Title: a short summary, for humans. Status: the status code again, so it’s still there if the JSON is saved somewhere on its own. Detail: more explanation, or what to do. TaskFlow’s conflict answer uses it. Errors: added by ASP.NET Core for validation problems, with a list of messages for each field.

And trace id: an identifier for this exact request, which tools that collect logs can use to find it. When a user reports an error, ask for the trace id.
