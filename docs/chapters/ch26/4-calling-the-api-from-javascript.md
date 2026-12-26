---
chapter: 26
lesson: 4
---

# Calling the API from JavaScript

### A page that uses the API

{{picture 26-074-0 | A page that uses the API. The Quick list: add and finish tasks without reloading the page. The browser downloads the page once. After that, JavaScript calls /api/tasks and redraws the list.}}

Curl is great for testing. But the most common client of an API is JavaScript, running in a page. So TaskFlow gets a new page, the Quick list, at `/tasks/quick`. You can add a task, and mark tasks done, and the page never reloads. Here’s the idea. The browser downloads the page once, with an empty list. Then JavaScript asks the API for the tasks, and draws them. When you add one, JavaScript posts it to the API, and draws the list again. This is how many modern web apps work, and how a phone app would use the same API.

### The action, and Views/Tasks/Quick.cshtml

{{code 26/TaskFlow/Views/Tasks/Quick.cshtml 4-19}}

The action, in Tasks Controller, is one line: Http Get quick, return View. The view has a heading, and a sentence explaining what the page does. Html dot `AntiForgeryToken`. You’ve seen it inside forms; here it’s on its own. It writes a hidden input, holding a token for this user, so the JavaScript can read it, and send it in the X CSRF token header. A small form, with a text box and an Add button.

A paragraph for messages, with role status, so screen readers announce changes, as you learned in Chapter 18. And an empty list, with the id quick list, which JavaScript will fill.

{{code 26/TaskFlow/Views/Tasks/Quick.cshtml 8-23}}

And the Scripts section, which the layout places at the end of the page, loads `quick.js`. `asp-append-version` adds a fingerprint to the address, so browsers fetch a new copy when the file changes.

### quick.js: GET, then draw the list

{{code 26/TaskFlow/wwwroot/js/quick.js 1-16}}

{{code 26/TaskFlow/wwwroot/js/quick.js 12-27}}

Now `quick.js`, in `wwwroot/js`. Three constants: the list, the message paragraph, and the token, read from the hidden input, by its name, `__Request` Verification Token. `loadTasks`. An async function, like an async method in C#. Await fetch `/api/tasks`. Fetch is the browser’s built-in way to send a request. With just an address, it’s a GET. It sends the cookie automatically, because the page and the API are on the same site. Then await `response.json`, which turns the JSON text into JavaScript objects.

Then empty the list, and for each task, create a list item. The title goes into a span, with `textContent`. Not `innerHTML`. Text content treats the title as plain text. If someone named a task with HTML or a script tag in it, it would show as text, and never run. That’s the JavaScript version of what Razor does automatically, which you learned in Chapter 18.

### CHECKPOINT - PAUSE AND THINK

{{picture 26-078-0 | CHECKPOINT - PAUSE AND THINK. A task is titled <img src=x onerror=alert(1)>. What does quick.js show? The text <img src=x onerror=alert(1)>, A) A broken image, and an alert box bs exactly as typed rc) Nothing: the task is skipped D An error in the console}}

Notice `task.Title`, and `task.Done`: the JSON names, with small letters. Done tasks get crossed out. Open tasks get a Done button, which calls `markDone` with the task’s id.

{{picture 26-079-0 | CHECKPOINT - PAUSE AND THINK. A task is titled <img src=x onerror=alert(1)>. What does quick.js show? The text <img src=x onerror=alert(1)>, A) A broken image, and an alert box Oo exactly as typed rc) Nothing: the task is skipped D An error in the console textContent never interprets HTML. innerHTML would have run the attacker's code.}}

A checkpoint. Someone creates a task whose title is an HTML image tag, with an on error attribute that runs JavaScript. What does the Quick list show?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The text, exactly as typed. `textContent` never treats text as HTML. With `innerHTML`, the browser would create the image, fail to load it, and run the attacker’s code. That’s cross-site scripting, which you’ll study properly in the next chapter.

</details>

### quick.js: POST with fetch

{{code 26/TaskFlow/wwwroot/js/quick.js 29-38}}

`addTask`. Fetch again, with a second argument, describing the request. Method POST. Two headers: Content Type, `application/json`, and X CSRF TOKEN, with the token. And the body: `JSON.stringify`, which turns a JavaScript object into JSON text. A title, and priority Medium. Then check the status. 201: created, so clear the message, and redraw the list. Anything else: read the Problem Details, and show its errors. `Object.values`, then flat, collects all the messages from all the fields into one list, joined into a sentence. Mark Done: a POST to the task’s done address, with the token, and no body.

Then redraw. And the form. When it’s submitted, `event.preventDefault` stops the browser’s normal form post, which would load a new page. Instead, call `addTask`. And the last line runs `loadTasks` once, when the script starts.

## The Quick list, running {: data-t="4028" }

### The Quick list: drawn by JavaScript

{{picture 26-081-0 | The Quick list: drawn by JavaScript. ° e 1 due in the next 2 TaskFlow (dev) Home My Projects Accounts About 1 overdue Ana Sign tasks task days out Quick list This page never reloads: JavaScript talks to /api/tasks and redraws the list. New task title Write report Call supplier Renew licence Plan team lunch Back to my tasks © 2026 - TaskFlow - Privacy - Chapter 26}}

Here it is, running, signed in as Ana. The four sample tasks, each with a Done button. The page arrived with an empty list. Everything you see in the list was drawn by `quick.js`, from the JSON.

### The Tasks page and the Quick list

{{picture 26-082-0 | The Tasks page and the Quick list. /tasks (Chapters 17-25) [tasks/quick (this chapter) server-rendered JavaScript + API @ the server builds the HTML e the server sends JSON e each click: anew page e@ each click: a small request e works without JavaScript @ needs JavaScript e simple to build and test @ more code, smoother feel Both are valid. Many sites mix them: pages first, JavaScript where it really helps.}}

Now TaskFlow has two ways of showing tasks. Let’s compare them honestly. The tasks page, which you’ve built since Chapter 17 is server-rendered: the server builds the HTML, and each click loads a new page. It works even with JavaScript turned off, and it’s simple to build and test. The Quick list uses JavaScript and the API: the server sends JSON, and each click is a small request. It feels smoother, but it needs JavaScript, and it’s more code: drawing the list, showing errors, keeping things in sync. Neither is better in general. Many good sites start with server-rendered pages, and add JavaScript where it really helps, like a quick add box. Frameworks like React, or Microsoft’s Blazor, take the JavaScript side much further.

### Adding a task

{{picture 26-083-0 | Adding a task. Real screenshot - Chromium - after typing (00k mee room' and clicking Add Home My Projects Accounts About 1overdue 1 due in the next 2 Sign TaskFlow (dev) tasks task days Ana out Quick list This page never reloads: JavaScript talks to /api/tasks and redraws the list. New task title Write report Call supplier Renew licence Plan team lunch Book meeting room Back to my tasks ©2028 - TaskFlaw - Privacy - C…}}

I typed book meeting room, and clicked Add. The new task appears at the end of the list, and the box is empty again. The address didn’t change, and the page didn’t reload.

### A title that’s too short

{{picture 26-084-0 | A title that’s too short. ° e BE eal creensnot-Cvomium ater typing ab' and clicking Ada Home My Projects Accounts About 1 overdue 1 due in the next 2 Sign TaskFlow (dev) tasks task days Ana out Quick list This page never reloads: JavaScript talks to /api/tasks and redraws the list. ab A title needs 3 to 80 characters. Write report Call supplier Renew licence Plan team lunch Book meeting room Back to my tasks}}

Then a title that’s too short: ab. The API answered 400, and the page shows the message from the `ProblemDetails`: A title needs 3 to 80 characters. The rule lives in one place, Task Input, and both the form page and the Quick list show it.

### Done

{{picture 26-085-0 | Done. ° BY ca screenshot. chromium after cling Done nextto 'Call supper” Home My Projects Accounts About 1 overdue 1 due in the next 2 Sign TaskFlow (dev) tasks task days Ana out Quick list This page never reloads: JavaScript talks to /api/tasks and redraws the list. ab A title needs 3 to 80 characters. Write report Renew licence Plan team lunch Book meeting room Caltsupptier Back to my tasks}}

And Done, next to call supplier. It’s crossed out now, and without a button. It moved to the end, because the repository sorts open tasks first. Three details worth noticing. The old error message, and the ab in the box, are still there; clearing them after a successful action would be a small improvement. The Renew licence button looks filled only because the mouse pointer ended up over it. And the summary at the top still says one due in the next two days: that was drawn by the server, when the page loaded, and JavaScript doesn’t update it. On a page like this, the parts drawn by the server and the parts drawn by JavaScript can disagree, until the next reload.

### What the page really sent

{{picture 26-086-0 | What the page really sent. Real output - every /api request the browser made, recorded by Playwright $ # Add “Book meeting room', Add 'ab', Done on 'Call supplier' POST /api/tasks X-CSRF-TOKEN vy > 201 body: ('title':'Book meeting room', 'priority': 'Medium') GET /api/tasks > 200 POST /api/tasks X-CSRF-TOKEN xv > 400 body: ('title': 'ab', 'priority' :'Medium') POST /api/tasks/4/done X-CSRF-TOKEN v > 204 GET /api/task…}}

And here’s what the page really sent, recorded while I clicked. In your own browser, you can see the same thing in the developer tools, on the Network tab: press F 12. Adding: a POST, with the token, and the JSON body. 201. Then a GET of the list, 200. The failed add: POST, 400 and no GET, because nothing changed. And Done: a POST to `/api/tasks/4/done`, with the token. 204. Then the list again. Every click is a small request, and a small JSON answer, instead of a whole page.

### Same site, and other sites

{{picture 26-087-0 | Same site, and other sites. fetch('/api/tasks') sends TaskFlow's cookie because the page and the API share an origin. A page on another origin calling TaskFlow's API would need CORS: the server's permission, given in headers.}}

One more idea about JavaScript and APIs. An origin is the combination of the scheme, the host, and the port: here, HTTP, localhost, 5135. The Quick list and the API share one origin. So fetch sends the cookie, and the page can read the answers. If a page on a different origin, say a separate front-end app on another port, called TaskFlow’s API, the browser would block it from reading the answers, unless TaskFlow says it’s allowed, with special headers.

That permission system is called CORS: cross-origin resource sharing. TaskFlow doesn’t need it, because its page and its API live together. If you build a separate front end one day, CORS is the word to look up, and the resources have a link.
