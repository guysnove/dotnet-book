---
chapter: 26
lesson: 3
---

# Calling, creating and deleting

## Calling the API {: data-t="2403" }

### First try: not signed in

{{picture 26-044-0 | First try: not signed in. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - before the fix (recorded while building this chapter) $ curl -i Localhost:5135/api/tasks HTTP/1.1 401 Unauthorized Content-Type: text/html; charset=utf-8 Date: (the date and time) Server: Kestrel Location: http://Localhost:5135/account/signin?returnUrl=%2Fapi%2Ftasks Transfer-Encoding: chunked <!DOCTYPE html> .. (3080 characters of HTML) <t…}}

Time to call the API. The first request I sent, while writing this chapter, was without signing in. Every page in TaskFlow requires a sign-in, thanks to the fallback policy from the last chapter, and so does the API. The status was 401 Unauthorized. Good. But look at the rest. Content Type: `text/html`. And the body: 3,000 characters of HTML, the Something went wrong page, with the menu, the footer, and a sentence saying: the server answered with `statusCode` 401.

A program can’t do anything useful with that. Two things happened here, and both are worth understanding. First, the 401. In older versions of ASP.NET Core, a request that wasn’t signed in was redirected to the sign-in page, with a 302, even for an API. That was a common problem: the program would follow the redirect, and receive a sign-in form. Since .NET 10 cookie authentication recognises API endpoints, like controllers with `ApiController`, and answers 401 instead.

Notice the Location header is still there; only the status code changed. Microsoft’s documentation describes this change, and it’s linked in the resources. Second, the HTML. The 401 had no body, so the status code pages middleware from Chapter 20 did its job: it replaced it with a friendly page. Friendly for people. Not for programs.

### Program.cs: where the HTML came from

{{code 26/TaskFlow/Program.cs 79-94}}

Let’s find where that HTML came from, in `Program.cs`. The pipeline, from Chapter 20. In Production, `UseExceptionHandler` sends errors to an error page. And here: `UseStatusCodePagesWithReExecute`. When a response has an error status, and no body, this middleware runs the request again, against `/status/the` code, which renders a page. It sits before authentication and authorization, so it also sees the 401 that authorization produces. For pages, that’s exactly what we wanted in Chapter 20. For the API, it isn’t. Skip Status Code Pages, on the API controller, tells this middleware: leave responses from these endpoints alone. One attribute, and every action in the controller is covered.

### -NET 10 and cookie redirects: your options

{{picture 26-046-0 | -NET 10 and cookie redirects: your options. You wart... Use Where [ApiController], minimal 401/403 for API endpoints nothing: it's the default in .NET 10 APIs returning JSON One endpoint to redirect [AllowCookieRedirect] / on that endpoint anyway .AllowCookieRedirect() 401/403 for an endpoint not detected .DisableCookieRedirect() on that endpoint The old behaviour the IgnoreRedirectMetadata switch project file or eve…}}

Since this change surprised me, here’s what Microsoft’s documentation lists, so you know your options when you meet it in other projects. 401 and 403 for API endpoints: nothing to do. In .NET 10 it’s the default for controllers with `ApiController`, and for minimal API endpoints that read or write JSON. If one endpoint should redirect to the sign-in page anyway, mark it with `AllowCookieRedirect`. If an endpoint isn’t recognised as an API, but should answer 401 mark it with `DisableCookieRedirect`.

And to bring back the old redirecting behaviour for the whole app, there’s a switch called `IgnoreRedirectMetadata`, set in the project file or in code. You’d only need it for an older app that depends on the redirects. The link to this page is in the resources.

### After [SkipStatusCodePages]: a clean 401

{{picture 26-047-0 | After [SkipStatusCodePages]: a clean 401. Cx x) Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - TaskFlow, as in this chapter's code $ curl -i Localhost:5135/api/tasks HTTP/1.1 401 Unauthorized Content-Length: 0 Date: (the date and time) Server: Kestrel Location: http://localhost :5135/account/signin?ReturnUrl=%2Fapi%2Ftasks}}

That’s why the controller has `SkipStatusCodePages`. Same request, after adding it. 401 Unauthorized, content length zero: no body at all. The client checks the status, and knows it must sign in. Simple, honest, and easy to handle in any language.

### Signed in: the cookie travels with curl

{{picture 26-048-0 | Signed in: the cookie travels with curl. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - Ana's sign-in cookie, sent by curl $ curl -i localhost:5135/api/tasks -H 'Cookie: TaskFlow.SignIne-..' HTTP/1.1 200 OK Content-Type: application/json; charset=utf-8 Date: (the date and time) Server: Kestrel Transfer-Encoding: chunked [('id':3,'title':'Write report','priority':'High', 'due':'2026-11-06','done': false, 'notes':…}}

Now as Ana. I registered her in the browser, then copied her sign-in cookie, and sent it with curl, using `-H`, for a header. You saw this trick in the last chapter: the cookie is the sign-in. 200 OK. Content type `application/json`. And the body: a JSON array, in square brackets, of 4 tasks: Write report, Call supplier, Renew licence, Plan team lunch. The same tasks as her task list page, in the same order, because it’s the same repository.

And the Write report task is overdue; the API doesn’t say so, because overdue is something a client can work out from the due date.

### The same address, in the browser

{{picture 26-049-0 | The same address, in the browser. ° e Pretty-print () i 3,'title': 'Write report' , 'priori igh', 'due' 26 -11- lone’ ‘alse, 'notes' :null, “project 2, 'projectName’ juarterly report', reatedOn': '2026- itle jue 2026-11- Rt. 08','version':0),('il Call supplier', 'priority': 'High' 09' jone’ ‘alse, “notes :null, 'projectId' :1, 'projectName' ffice mov ','createdOn' 2026-11- ersion :0),('id':1, 'title': 'Renew cence', …}}

You can also open a GET address in the browser, which sends the cookie automatically. Chromium shows the JSON as plain text, with a Pretty print box at the top, which formats it with indentation. That’s a quick way to check what your API returns. But a browser’s address bar can only send GET requests. For POST, PUT and DELETE, you need curl, or code.

### A surprise: /api/tasks/abc

{{picture 26-050-0 | A surprise: /api/tasks/abc. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - Ana's cookie, an address that isn't a number $ curl -i Localhost:5135/api/tasks/abc -H 'Cookie: TaskFlow.SignIne=..' HTTP/1.1 404 Not Found Content-Type: text/html; charset=utf-8 Date: (the date and time) Server: Kestrel Cache-Control: no-cache, no-store Pragma: no-cache Set-Cookie: .AspNetCore.Antiforgery .70znS-fG63u4=CfDJ8048chkRIRBAUM…}}

One more experiment, which taught me something. `/api/tasks/abc`. The id must be a number, because of the int constraint. 404 but as HTML: content type `text/html`, and TaskFlow’s page not found, title included. Why didn’t Skip Status Code Pages help? Because no action matched. The int constraint means abc doesn’t fit Get By Id, so the request never reached the API controller, and its attributes never applied. The site’s page-not-found handling took over. Is that a problem?

A little. A careful client sends numbers, and will never see this. But if you want every address under `/api` to answer in JSON, there are ways, such as a catch-all endpoint for `/api`. I’m leaving that as a challenge in the exercises. The lesson: test the addresses that don’t exist, too.

## Anti-forgery tokens for an API {: data-t="2822" }

### A POST with only the cookie: 400

{{picture 26-051-0 | A POST with only the cookie: 400. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - Ana's cookie, but no token $ curl -i -X POST localhost:5135/api/tasks -H 'Cookie: TaskFlow.SignIne..' \ -H 'Content-Type: application/json' --data '('title':'Book meeting room')' HTTP/1.1 400 Bad Request Content-Type: application/problem+json; charset=utf-8 Date: (the date and time) Server: Kestrel Transfer-Encoding: chunked ('type'…}}

Next, creating a task with curl. Dash capital X POST. A Content Type header, saying the body is JSON. And `--data`, with the JSON: a title, book meeting room. Ana’s cookie is there. 400, Bad Request, with a Problem Details body that only says: Bad Request. Nothing about the title. The task wasn’t created. Why? Because of Auto Validate Antiforgery Token. A POST that relies on the sign-in cookie must also carry an anti-forgery token, and this one didn’t.

### Why a cookie isn’t enough

{{picture 26-052-0 | Why a cookie isn’t enough}}

You met this attack in Chapter 19, with forms. It’s called cross-site request forgery. Here’s why it applies to an API that uses cookies, too. Ana is signed in to TaskFlow. Her browser holds the cookie. In another tab, she visits some other site. That site contains code that makes her browser send a POST to TaskFlow. For example, to mark tasks done, or delete them. The browser attaches TaskFlow’s cookie automatically, as it does for every request to TaskFlow.

So, to the server, the request looks like Ana’s. The defence: a second secret, the anti-forgery token, which TaskFlow puts inside its own pages. The other site can’t read TaskFlow’s pages, so it can’t get the token. No token, 400. And the forged request fails. Browsers also have a first line of defence: the sign-in cookie is Same Site Lax, which, as you saw in the last chapter, stops it being sent on most requests started by other sites. The token is the second line. Security works in layers, so that one mistake doesn’t open everything.

### Cookies, or tokens?

{{picture 26-053-0 | Cookies, or tokens?. Cookie sign-in (this chapter) Bearer tokens phone apps, scripts, other servers browser pages on the same site e Authorization: Bearer ... header e the browser sends it automatically e so: anti-forgery tokens needed e the client adds it on purpose e perfect for TaskFlow's own JavaScript @ no automatic sending, so no CSRF e@ awkward for phone apps and scripts @ needs a way to issue tokens}}

{{picture 26-053-1 | CHECKPOINT - PAUSE AND THINK. Why does a GET /api/tasks NOT need the anti-forgery token? GET must never change data, so forging A) GET requests can't carry headers bs ) one changes nothing rc) The token only works with forms D GET requests aren't signed in}}

You may wonder: does a phone app really copy a cookie? Usually not. There are two main ways to identify the caller of an API. Cookies, as in this chapter. The browser sends them automatically. That’s convenient for TaskFlow’s own JavaScript, and it’s exactly why anti-forgery tokens are needed. For a phone app or a script, cookies are possible, as you saw with curl, but awkward. And bearer tokens. After signing in, the client receives a token, a long string, and sends it on purpose, with every request, in a header called Authorization, with the word Bearer. Because the browser never adds it automatically, another site can’t make the browser send it, so there’s no forgery problem.

But the server needs a way to issue and check tokens. TaskFlow’s API uses the cookie, because its first client is its own page. ASP.NET Core supports bearer tokens too; you’ll find a link in the resources. The status codes, the DTOs, and everything else in this chapter stay the same either way.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-054-0 | CHECKPOINT - PAUSE AND THINK. Why does a GET /api/tasks NOT need the anti-forgery token? GET must never change data, so forging A) GET requests can't carry headers Oo one changes nothing rc) The token only works with forms D GET requests aren't signed in AutoValidateAntiforgeryToken skips GET, HEAD, OPTIONS and TRACE: they must be safe.}}

A checkpoint. Why does a GET to `/api/tasks` not need the anti-forgery token?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. A GET must never change data, so a forged GET can’t do any harm. Another site also can’t read TaskFlow’s JSON answer, because browsers keep the answers of one site away from another site’s pages. That rule is called the same-origin policy.

</details>

### Program.cs: the token travels in a header

{{code 26/TaskFlow/Program.cs 17-21}}

A form sends the token as a hidden field. JavaScript sending JSON has no form fields, so it sends the token in an HTTP header instead. This line, in `Program.cs`, tells ASP.NET Core the header’s name: `X-CSRF-TOKEN`. CSRF is the short name of the attack: cross-site request forgery. The next line is for OpenAPI, later. So now a request that changes something must have both the cookie and the header. Get requests don’t need the token: Auto Validate checks every method except GET, HEAD, OPTIONS and TRACE, which shouldn’t change anything. That’s another reason a GET must never change data.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-056-0 | CHECKPOINT - PAUSE AND THINK. Where must quick.js put the anti-forgery token? A) In the JSON body, as 'token' © inthe x-CSRF-TOKEN header rc) In the address, as ?token= D Nowhere: the cookie is enough}}

A checkpoint. Where must `quick.js` put the anti-forgery token, for TaskFlow to accept it?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 26-056-2 | CHECKPOINT - PAUSE AND THINK. Where must quick.js put the anti-forgery token? A) In the JSON body, as 'token' rc) In the address, as ?token= D Nowhere: the cookie is enough Program.cs set HeaderName = 'X-CSRF-TOKEN'.}}

B. In the X CSRF token header, because that’s the name `Program.cs` gave. In the body, ASP.NET Core wouldn’t look for it. And in the address, it could end up in logs and browser history.

</details>

## Creating, with the token {: data-t="3160" }

### 201 Created, and a Location

{{picture 26-057-0 | 201 Created, and a Location. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - from Ana's signed-in browser, with the token $ POST /api/tasks X-CSRF-TOKEN: .. ('title': 'Order chairs', 'priority': 'High', 'due': '2026-11-11', 'projectId': 1) 201 Created Location: http://localhost:5135/api/tasks/6 ( 'id': 6, 'title': 'Order chairs', 'priority': 'High', 'due': '2026-11-11', 'done': false, 'notes': null, 'ProjectId': …}}

To send requests with the token, I used the browser itself, signed in as Ana: it has the cookie, and I read the token from one of TaskFlow’s pages, exactly as JavaScript will. The request: POST `/api/tasks`, the X CSRF token header, and a body: order chairs, priority High, due in three days, project one. 201 Created. The Location header: `/api/tasks/6`, the new task’s address, built by Created At Action. And the body: the new task, as a DTO, with its id, and the project’s name, Office move, which the client didn’t send, and the server filled in. Version zero, and created on today’s date.

### What the token and the cookie look like

{{picture 26-058-0 | What the token and the cookie look like. Item Real size Where it lives Sign-in cookie browser cookie, HttpOnly: JavaScript 646 characters can't read it (TaskFlow.SignIn) Anti-forgery token (hidden 198 characters inside the page; quick.js reads it input) a second, matching Anti-forgery cookie cookie browser cookie, sent automatically}}

Here’s what’s travelling with each request, with real sizes from the capture. The sign-in cookie: 646 characters of encrypted data. It’s `HttpOnly`, so JavaScript can’t read it, not even TaskFlow’s own. The anti-forgery token, in the hidden input: 198 characters. JavaScript can read this one, because it’s part of the page. And a third piece: a separate anti-forgery cookie, which ASP.NET Core sets, and checks against the token. The server only accepts the request when the cookie and the token match, and belong to the signed-in user. Another site can make the browser send the cookies, but it can’t read the page, so it can’t supply the matching token.

### 400: what’s wrong, field by field

{{picture 26-059-0 | 400: what’s wrong, field by field. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - two bad requests $ POST /api/tasks X-CSRF-TOKEN: ... ('title': 'ab', 'priority': 'Urgent') 400 Bad Request ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.1', 'title': 'One or more validation errors occurred.' 'status': 400, 'errors': ( 'Titlen: [ 'A title needs 3 to 80 characters.' Iq 'Priority': [ 'Please choose High,…}}

Now mistakes. A title that’s too short, ab, and a priority that doesn’t exist, Urgent. 400. The title: one or more validation errors occurred. And errors, with one entry per field, using the messages from Task Input’s attributes: a title needs 3 to 80 characters. Please choose High, Medium or Low. My code never ran: Api Controller checked the input, and answered on its own.

{{picture 26-060-0 | 400: what’s wrong, field by field. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - two bad requests $ POST /api/tasks X-CSRF-TOKEN: .. ('title': 'Wrong project', 'projectId': 99) 400 Bad Request ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.1', 'title': 'One or more validation errors occurred.', 'status': 400, 'errors': ( 'Projectid': [ 'There is no such project.' ] Bo 'traceld': 'Q0-2c4f2f617dee515…}}

And a project that doesn’t exist: project 99. 400 again, same format, and the message from my own check: there is no such project. A client can treat both kinds of error the same way, which is exactly why Validation Problem exists.

### JSON names and C# names

{{picture 26-061-0 | JSON names and C# names. 'title' in the JSON fills Title in TaskInput. Reading ignores capitals; writing uses camelCase. That's ASP.NET Core's default for web apps.}}

A detail you may have noticed. The JSON I sent said title, with a small t. `TaskInput`’s property is Title, with a capital. It worked anyway. ASP.NET Core’s JSON settings for web apps ignore capitals when reading, and write names in camel case: a small first letter, and capitals for later words, like project Name. So C# code can follow C# style, and JSON can follow JavaScript style. Notice that the error messages use the C# names, Title and Priority, with capitals. A small inconsistency, but now you know where it comes from.

### Broken JSON, and fields that aren’t in the input

{{picture 26-062-0 | Broken JSON, and fields that aren’t in the input. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - two more requests $ POST /api/tasks X-CSRF-TOKEN: .. ('title': 'Missing quote) 400 Bad Request ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.1', 'title': 'One or more validation errors occurred.', 'status': 400, 'errors': ( Fe fl 'The JSON value could not be converted to TaskFlow.Models.TaskInput. Path:…}}

What if the JSON itself is broken? Here, a closing quote is missing. 400, and two errors. Dollar sign, which means the whole body: the JSON value could not be converted to `TaskInput`, with the position where reading failed. And input: the input field is required, because nothing usable arrived.

{{picture 26-063-0 | Broken JSON, and fields that aren’t in the input. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - two more requests $ POST /api/tasks X-CSRF-TOKEN: .. ('title': 'Extra fields', 'id': 1, 'userId': 2, 'done': true, 'version': 50) 201 Created Location: http://localhost:5135/api/tasks/7 ( 'id': 7, 'title': 'Extra fields', 'priority': 'Medium', 'due': null, 'done': false, 'notes': null, 'projectId': null, 'projectName…}}

And an important one. A body with extra fields: id one, `userId` two, done true, version 50. Someone trying to overwrite task one, give a task to user two, or create it already done. 201 Created. But look at what was created: a new task, number 7, not done, version zero. And the database shows its owner is Ana, user one. Task Input has no Id, no `userId`, no Done, so those fields were simply ignored. Remember that request: the case study sends a similar one to an API without an input model.

## Updating and deleting {: data-t="3443" }

### PUT: 200, then 409

{{picture 26-064-0 | PUT: 200, then 409. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - two updates, based on the same Version $ PUT /api/tasks/6 X-CSRF-TOKEN: .. ('title': 'Order 12 chairs', 'priority': 'High', 'due': '2026-11-11', 'projectId': 1, 'version': 60) 200 OK ( 'id': 6, 'title': 'Order 12 chairs', 'priority': 'High', 'due': '2026-11-11', 'done': false, 'notes': null, 'projectId': 1, 'projectName': 'Office move', 'createdO…}}

Updating. Put to the new task’s address, with all its fields, and the Version the client read, zero. The title changes to order 12 chairs. 200, OK, and the updated task: version one now.

{{picture 26-065-0 | PUT: 200, then 409. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - two updates, based on the same Version $ PUT /api/tasks/6 X-CSRF-TOKEN: .. ('title': 'Order 10 chairs', 'priority': 'Low', 'version': O) 409 Conflict ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.10', 'title': 'The task was changed by someone else.', 'status': 409, 'detail': 'Fetch it again, apply your change, and send it with the n…}}

Then a second update, still based on version zero, as if another program had read the task before the first update. 409, Conflict, with the title and detail from my code: the task was changed by someone else. Fetch it again. Without this check, the second update would have silently replaced the first one. You saw that problem, lost updates, in Chapter 24.

### The SQL behind 200 and 409

{{picture 26-066-0 | The SQL behind 200 and 409. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EF Core, the two PUTs $ # PUT 1: based on Version 0 SQL> UPDATE 'Tasks' SET 'Title' = @p0, 'Version' = @p1 WHERE 'Id' = @p2 AND 'Version' = @p3 RETURNING 1; parameters: @p2='?' (DbType = Int32), @pO='?' (Size = 15), @p1='?' (DbType = Int32), @p3='?' (DbType = Int32)}}

Behind the scenes, the conflict check is the one from Chapter 24. The first PUT: update tasks, set the title and the version, where the id matches, and the version is still the one the client read. It found the row, and changed it.

{{picture 26-067-0 | The SQL behind 200 and 409. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - EF Core, the two PUTs $ # PUT 2: also based on Version 0 SQL> UPDATE 'Tasks' SET 'Due' = @p0, 'Priority' = @p1, 'ProjectId' = @p2, 'Title' = @p3, 'Version' = @p4 WHERE 'Id' = @p5 AND 'Version' = @pé RETURNING 1; parameters: @p5='?' (DbType = Int32), @pO='?' (DbType = Date), @p1='?' (Size = 3), @p2='?' (DbType = Int32), @p3='?' (Size = 15)…}}

The second PUT: the same where clause, with version zero. But the version was now one, so the update matched no rows. EF Core noticed that zero rows changed, and the repository turned that into Conflict. The API turned Conflict into 409. Three layers, each doing one job.

### Done, delete, and delete again

{{picture 26-068-0 | Done, delete, and delete again. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - three requests $ POST /api/tasks/6/done X-CSRF-TOKEN: .. 204 No Content (no body) $ DELETE /api/tasks/6 X-CSRF-TOKEN: .. 204 No Content (no body)}}

Mark it done: 204 No Content. No body. Delete it: 204 again.

{{picture 26-069-0 | Done, delete, and delete again. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - three requests $ DELETE /api/tasks/6 X-CSRF-TOKEN: .. 404 Not Found il 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.5', 'title': 'Not Found', 'status': 404, 'tracelId': '00-b80cf70b41d36F13b3debe80F5b39660-192c9495105Fe171-00' )}}

And delete it a second time: 404, `NotFound`, because it’s gone. Each status code tells the client exactly what happened.

### Ben, and Ana’s task

{{picture 26-070-0 | Ben, and Ana’s task. Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - signed in as Ben $ GET /api/tasks 200 OK [] $ GET /api/tasks/2 DELETE /api/tasks/2 X-CSRF-TOKEN: .. PUT /api/tasks/2 X-CSRF-TOKEN: .. ('title': 'Hacked', 'priority': 'Low', 'version': O) GET /api/tasks/2 > 404 Not Found DELETE /api/tasks/2 > 404 Not Found PUT /api/tasks/2 > 404 Not Found}}

Then Ben, a second account, as you learned to test in the last chapter. His list: an empty array. Correct. Ben tries task two, which is Ana’s: reading it, deleting it, and replacing it. 404 404 404. The repository’s My Tasks filter protects the API exactly as it protects the pages.

{{picture 26-071-0 | Ben, and Ana’s task. Cx x) Real output - .NET SDK 10.0.114 - EF Core 10.0.14 - signed in as Ben $ # Ben's cookie, with the token from Ana's page DELETE /api/tasks/2 X-CSRF-TOKEN: .. 400 Bad Request ( 'type': 'https://tools.ietf.org/html/rfc9110#section-15.5.1', 'title': 'Bad Request', 'status': 400, 'traceld': 'Q0-8c5238520291a4f53Ffdb2bbcec28d3b4-565340F416F34bab -00' )}}

And one more: Ben’s cookie, with the anti-forgery token copied from Ana’s page. 400. A token belongs to the user it was made for, so it can’t be borrowed from someone else.

### Every answer you’ve seen from TaskFlow’s API

{{picture 26-072-0 | Every answer you’ve seen from TaskFlow’s API. POST /api/tasks (valid) 201 Created POST /api/tasks (title 'ab') 400 Bad Request POST /api/tasks (extra fields) 201 Created PUT /api/tasks/6 (current Version) 200 OK PUT /api/tasks/6 (old Version) 409 Conflict 204 No Content POST /api/tasks/6/done 404 Not Found DELETE /api/tasks/6 (already deleted) GET /api/tasks/2 (Ben, Ana's task) 404 Not Found DELETE /api/tasks/2 (no t…}}

Let’s put the answers side by side. Every row is a real request from this chapter, with its real answer. A valid POST: created. A title that’s too short: bad request. Extra fields: created, with the extras ignored. An update with the current version: OK. With an old version: conflict. Marking done: no content. Deleting something already deleted: `NotFound`. Ben asking for Ana’s task: `NotFound`. And a delete without the token: bad request. Nine requests, six different codes, each one meaning something precise. That’s what makes an API easy to program against.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-073-0 | CHECKPOINT - PAUSE AND THINK. Ben DELETEs /api/tasks/2 (Ana's task) with his own valid token. What happens, and why? 404: DeleteAsync only finds Ben's own A) 204: the token is valid Cs ) tasks rc) 401: he isn't Ana D 409: the version changed The token proves the request came from TaskFlow's page; ownership is checked by the repository.}}

A checkpoint. Ben sends a DELETE for task two, Ana’s task, with his own, valid token. What happens, and why?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. 404, which you saw for real. The token only proves that the request came from one of TaskFlow’s own pages. It says nothing about which tasks Ben may touch. Ownership is a separate check, done by the repository. Each protection answers one question.

</details>
