---
chapter: 17
lesson: 6
---

# Adding and finishing tasks

## Adding tasks {: data-t="4877" }

### TasksController: Create, twice

{{code 17/TaskFlow/Controllers/TasksController.cs 32-47}}

Now, adding tasks. This needs two actions with the same name, Create. Here they are, in the second half of tasks controller. Lines 35 to 39: the first Create. The attribute HTTP Get says: this action only answers GET requests. It just returns View: the empty form. Visiting `/Tasks/Create` in the browser is a GET, so this is the one that answers. Lines 42 to 54: the second Create, with the attribute HTTP Post. It only answers POST requests, which is what the form will send. Two methods can share a name in C# because their parameters are different, as you learned in Chapter 9.

Line 43: `ValidateAntiForgeryToken`. This checks the hidden security value you saw in the HTML. We’ll test what it does in a moment. Line 44: three parameters, title, priority, and due, a nullable date. Their names match the name attributes of the form’s fields. Model binding reads the posted form, and fills each parameter from the field with the same name. Title is a nullable string, because the field could be missing.

{{code 17/TaskFlow/Controllers/TasksController.cs 42-57}}

Lines 46 to 50: a simple check. If the title is empty, or only spaces, put an error message in `ViewData`, and return View: show the form again, with the message. Chapter 19 replaces this with ASP.NET Core’s proper validation system. This is the simplest version that works. Line 51: otherwise, add the task, with the title’s spaces trimmed. Line 52: put a message in `TempData`. Line 53: redirect to the Index action. Name of Index gives the text Index, but the compiler checks it: if you rename the method, you get a build error instead of a broken redirect. We’ll come back to `TempData` and the redirect in a moment.

### Views/Tasks/Create.cshtml: the form

{{code 17/TaskFlow/Views/Tasks/Create.cshtml 2-17}}

Here’s the form’s view. It has no `@model` line, because the form starts empty. Lines 7 to 10: if the controller put an error in `ViewData`, show it in a red alert box. `role="alert"` makes screen readers announce it immediately, as you learned in Chapter 14. Line 12: the form, with `asp-action` Create, and method post. The tag helper writes the action address, and adds the hidden token.

{{code 17/TaskFlow/Views/Tasks/Create.cshtml 16-31}}

Then three fields, each with a label connected by for and id, as in Chapter 12. The important part is each field’s name attribute: title, priority, and due. Those names must match the parameters of the POST action, or the values won’t arrive.

### The form the browser received

{{picture 17-093-0 | The form the browser received. Text in a terminal window. The text of the lesson describes it.}}

And lines 29 and 30: a submit button, and a Cancel link back to the list.

And here’s the start and the end of the form in the real HTML. The form tag helper wrote `action="/Tasks/Create"`. The cancel link’s H ref is `/Tasks`. And at the end, the hidden input, `__RequestVerificationToken`, with its long random value, which I’ve shortened. The server also sent a cookie with a matching secret. When the form is posted, the validate anti-forgery token attribute checks that the two match. A form on another website can’t know the value, so it can’t trick a logged-in visitor’s browser into posting to TaskFlow. This protects against an attack called cross-site request forgery, covered in Chapter 27.

### /Tasks/Create

{{picture 17-095-0 | /Tasks/Create. Screenshot. Chromium after clicking 'Add a task'; TaskFlow Home My tasks About; Add a task; Title; Priority Medium; Due date (optional); mm/dd/yyyy; Add task Cancel; 2026 - TaskFlow - Privacy - built in Chapter 17}}

Here’s the form in Chromium, after clicking Add a task. A title box. Priority, with Medium already selected. A date picker for the due date. Chromium shows the date as month, day, year, because that’s this browser’s language setting. Yours may show a different order, but the value it sends is always year, month, day.

### Sending a title of three spaces

{{picture 17-096-0 | Sending a title of three spaces. Screenshot. screenshot Chromium the form, sent with a blank title; TaskFlow Home My tasks About; Add a task; Please give the task a title. Title; Priority; Medium; Due date (optional); mm/dd/yyyy A; Add task Cancel; - TaskFlow - Privacy - built in Chanter 17}}

First, a test that should fail. I typed three spaces as the title, and clicked Add task. The POST action’s check caught it, and the form came back, with a red message: please give the task a title. Notice one weakness: the form came back empty. If I had chosen a priority and a date, they’d be lost, and I’d have to fill them in again. That’s annoying for a visitor. Chapter 19 fixes it, by binding the form to a model, so that the view can refill every field.

### What happened when I added a task

{{picture 17-097-0 | What happened when I added a task. Request Status Meaning; the form's data; the task is added; 'go to; 1 POST /Tasks/Create 302; the browser follows the redirect: the new; 2 GET /Tasks 200 list}}

Then I typed a real task: order new cups, priority Low, due in three days, and clicked Add task. I recorded the requests Chromium really made, leaving out the stylesheets and scripts. One: POST `/Tasks/Create`, with the form’s data. The action added the task, and answered 302 with Location `/Tasks`. No page at all. Two: the browser followed the redirect, with GET `/Tasks`, and received the list, 200. So the page you see after adding a task came from a GET request, not from the POST.

This pattern is called Post, Redirect, Get, or PRG. Why bother? Because if the POST had returned the list directly, the browser would remember the POST as the last request. Pressing refresh would send the form again, and add the task a second time. Browsers even show a warning about resending a form. With PRG, refresh repeats only the harmless GET. Use this pattern after every form that changes data.

### The list, after adding a task

{{picture 17-098-0 | The list, after adding a task. Screenshot. localhost:5135/Tasks Chromium after the redirect; TaskFlow Home My tasks About; My tasks; Added "Order new cups". 5 of 5 tasks still to do. Task Priority Due; Write report High Thu 5 Nov Call supplier High Sun 8 Nov Order new cups Low Tue 10 Nov Renew licence Medium Thu 12 Nov Plan team lunch Low}}

And here’s the list after the redirect: the green message, added, order new cups. Five of five tasks still to do. And the new task is in the list, sorted by its due date, between call supplier and renew licence. Where did the green message come from? From Temp Data. Temp Data is like `ViewData`, but it survives one redirect. The POST action put the message in, and the next request, the GET, read it out. ASP.NET Core kept it in a cookie in between. Once a Temp Data value has been read, it’s removed. I checked that: I pressed refresh on this page.

The list came back, still with five tasks, so nothing was added twice, thanks to PRG. And the green message had gone, because it had already been read. That’s exactly what you want from a message like this: shown once, then gone.

### Adding a task, step by step

{{picture 17-099-0 | Adding a task, step by step. GET /Tasks/Create POST /Tasks/Create Repository.Add the empty form title, priority, due + token and TempData["Message"] GET /Tasks 302 > /Tasks the list, and the message once RedirectToAction(Index)}}

Here’s the whole add-a-task journey in one picture. First, GET `/Tasks/Create`: the first Create action shows the empty form, with its hidden token. The visitor fills it in, and clicks Add task. The browser sends POST `/Tasks/Create`, with the fields and the token. The second Create action checks the token, checks the title, adds the task to the repository, and leaves a message in Temp Data. It answers 302, with Location `/tasks`. And the browser follows, with GET `/tasks`, which shows the list, and the message, once.

If the title had been blank, the journey would have stopped at the POST, which would have shown the form again, with the red message. Every form you build in this course will follow this same shape.

## Marking tasks done {: data-t="5409" }

### clicking Done on ’Write report’

{{picture 17-100-0 | clicking Done on ’Write report’. Screenshot. localhost:5135/Tasks Chromium - after clicking Done; TaskFlow Home My tasks About; My tasks 4 of 5 tasks still to do. Task Priority Due; Call supplier High Sun 8 Nov Done Order new cups Low Tue 10 Nov Done Renew licence Medium Thu 12 Nov Done Plan team lunch Low Done Write report High; 2026 - TaskFlow - Privacy - built in Chapter 17}}

The Done button uses the same pattern. Clicking it posts its little form to `/Tasks/Done/1`. The Done action, at the end of the controller, calls mark done, returns Not Found if there’s no such task, and otherwise redirects to Index. I recorded the requests again: POST  `/Tasks/Done/1`, 302, then GET  `/tasks`, 200. And here’s the result. Four of five tasks still to do. Write report has moved to the bottom, because finished tasks sort last. It’s grey, with a line through it, and it has no Done button, and no overdue badge, because a finished task can’t be late.

### Why changes must be POST

{{picture 17-101-0 | Why changes must be POST. Real output - .NET SDK 10.0.114 answered by TaskFlow; $ curl -i; HTTP/1.1 404 Not Found; Content-Length: 0; $ curl -i -X POST http://Localhost:5135/Tasks/Create \; --data "title=Sneaky&priority=High"; HTTP/1.1 400 Bad Request; Content-Length: 0}}

Two more real tests, with curl. First: an ordinary GET to `/Tasks/Done/1`, as if someone had typed it in the address bar, or followed a link. 404. The Done action has the HTTP Post attribute, so for a GET, no action matches the address. That’s deliberate. A GET should never change anything. Browsers, search engines, and link previews in chat apps all follow links freely, sometimes before anyone clicks. If marking a task as done were a GET link, a search engine visiting your site could mark every task as done.

So: GET for reading, POST for changing. Always. Second: a POST to `/Tasks/Create`, with a title and a priority, but without the hidden token. 400 bad request. Validate anti-forgery token rejected it, and nothing was added. Only forms that came from TaskFlow’s own pages are accepted.

### TaskFlow on a phone

{{picture 17-102-0 | TaskFlow on a phone. TaskFlow; My tasks 4 of tasks still to do. Priority Due High Sun 8 Nov Order new cups Low Tue 10 Nov; Renew licence Medium Thu Nov Done; Low Done; Write-report High; 2026 - TaskFlow - Privacy - built in Chapter 17; The list (Write report done); Real screens; TaskFlow; Add a task; Title; Priority Medium Due date (optional); mm/dd/yyyy; Addtask; 2026 - TaskFlow Privacy - built in Chapter 17; Add a task; phone size, 390 px wide}}

Finally, I checked TaskFlow on a phone-sized screen. The menu folds away, as in the template. The table fits, just, because the titles are short. A very long title would make it tight, and Chapter 20 improves the list’s design for small screens. And the add a task form, where Bootstrap’s form control class makes every field the full width of the screen, which is comfortable for thumbs.

### TaskFlow’s addresses, so far

{{picture 17-103-0 | TaskFlow’s addresses, so far. Request; GET; GET /Home/About; GET /Tasks; GET /Tasks/Details/{id} GET /Tasks/Create POST /Tasks/Create; POST /Tasks/Done/{id}; Action; HomeController.About; TasksController.Details; TasksController.Create; TasksController.Create; TasksController.Done; Answer; the welcome page; the About page; the list; one task, or 404; the empty form; add, then 302 /Tasks; mark done, then 302, or 404}}

Let’s take stock. Here’s every address TaskFlow answers at the end of this chapter, which action answers it, and what comes back. A table like this is a useful thing to keep while you build an application. It’s the app’s map. Two pages from the home controller: the welcome page, and About. The list, and one task’s details, which can answer 404. The add-a-task form, as a GET, and the same address as a POST, which adds and redirects.

And the Done button’s POST. Notice there’s no GET for done: changes always use POST. In Chapter 18, you’ll redesign these addresses, so that they’re shorter and cleaner, without breaking any links, thanks to tag helpers.

## Checking quality {: data-t="5618" }

### axe-core on TaskFlow’s five pages

{{picture 17-104-0 | axe-core on TaskFlow’s five pages. Page First check After the fix; none none /Tasks empty-table-header (minor) none /Tasks/Details/1 none none /Tasks/Create none none; none none}}

In Chapter 14, you learned to check pages with axe core, an automatic accessibility checker. TaskFlow’s pages are now built by the server, but the browser still receives HTML, so the same checks apply. I ran axe core on all five pages, in Chromium. Four pages had no problems. The task list had one: empty table header, impact minor. Table header text should not be empty. The element: the fourth table header. That’s the header above the Done buttons. I had left it empty, because the buttons explain themselves visually.

But a screen reader user moving through the table hears the column headers, and that column had no name. The fix is here. After it, axe found no problems on any of the five pages. As always, remember from Chapter 14: an automatic check finds only some problems. It doesn’t replace trying the pages with a keyboard and a screen reader.

### The fix: a header only screen readers hear

{{picture 17-105-0 | The fix: a header only screen readers hear. TaskFlow/Views/Tasks/Index.cshtml; <table class="table align-middle">; <thead>; </thead>; <tbody>}}

Here’s the fix, on line 28. The fourth header now contains a span, with the word Actions, and Bootstrap’s class visually hidden. That class hides the text on screen, but keeps it for screen readers. You wrote a class like this yourself in Chapter 14. The page looks exactly the same, and the column now has a name.

### html-validate on the HTML TaskFlow sends

{{picture 17-106-0 | html-validate on the HTML TaskFlow sends. Rule First check After What it means; void-style 30 30 <meta a style preference, valid HTML no-trailing-whitespace 15 15 spaces at line ends: style only; no-redundant-role 5 0 <main role="main">: the role repeats itself}}

I also saved the HTML of the same five pages, exactly as curl received it, and checked it with html validate, using the same settings as in Chapter 12. It reported 50 problems, which sounds alarming. But look at which rules they came from. Void style: 30 times. It prefers meta and link and input tags without the /at the end. The template, and the form tag helper, write them with a slash. Both forms are valid HTML, and browsers treat them the same.

This rule is a style preference. No trailing whitespace: 15 times. Spaces at the end of lines, left by Razor where code blocks were. Invisible, and harmless. And no redundant role: 5 times, once per page. The template’s layout writes main, with `role="main"`. The main element already has that role, so the attribute is unnecessary. I removed it from the layout, and the count dropped to zero. The other two rules remain, and I’ve chosen to leave them, because they don’t affect anyone using the site. Learning to tell real problems from style preferences is an important skill: don’t change working code just to silence a tool, but always read what it says.

## Guided exercise 3 {: data-t="5812" }

### Guided exercise 3: adding tasks, and marking them done

{{picture 17-107-0 | Guided exercise 3: adding tasks, and marking them done. Two Create actions, a Create view, a Done action, and Done buttons in the list; Test: a blank title, a real task, refresh after adding, Done, GET /Tasks/Done/1, and a phone-sized window.}}

Guided exercise three. Add the two Create actions, the Create view, the Done action, and the Done forms in the Index view, exactly as you’ve just seen. Use the anti-forgery attribute on both POST actions. Then test six things: a blank title, which should show the red message. A real task, which should appear with the green message. Refresh after adding, which should add nothing. A Done button. Typing `/Tasks/Done/1` in the address bar, which should give a 404.

And your browser’s responsive mode, from Chapter 14, at phone width. If the new task doesn’t appear in the list after adding it, don’t skip ahead to the answer. Stop and think about where the task went. That exact problem is this chapter’s case study.
