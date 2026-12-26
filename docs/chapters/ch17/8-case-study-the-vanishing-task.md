---
chapter: 17
lesson: 8
---

# Case study: the vanishing task

{{picture 17-115-0 | Case study: the vanishing task. "Added new cups'" but the task isn't in the list; A real bug, built on purpose in a copy of TaskFlow called CaseScoped.}}

Now, this chapter’s case study: a bug that’s common, confusing, and teaches something important about how ASP.NET Core works. I built it on purpose, in a copy of TaskFlow called `CaseScoped`, so that you can run it yourself. Here’s the symptom. You fill in the add a task form, and click Add task. The green message says: added, order new cups. But the task isn’t in the list. No error. No crash. Just a missing task. Let’s investigate the way a professional would: observe, form a theory, test it, fix, and check.

### Step 1: observe exactly what happens

{{picture 17-116-0 | Step 1: observe exactly what happens. Screenshot. Chromium CaseScoped, after adding a task; TaskFlow Home My tasks About; My tasks; Added "Order new cups". 4 of 4 tasks still to do. Task Priority Due; Write report High Thu 5 Nov Call supplier High Sun 8 Nov Renew licence Medium Thu 12 Nov Plan team lunch Low =; - TaskFlow - Privacy - in Chanter 17}}

Step one: observe carefully, and write down exactly what you see. Here’s the real page after adding order new cups. The message is there. But the count says: 4 of 4 tasks still to do. Only the four sample tasks are listed. I tried more. I clicked Done on write report. The page came back, and write report was still not done, still with its overdue badge: 4 of 4 tasks still to do. Nothing I change seems to stick.

But no error message anywhere. So what do we know? The POST action ran, because it set the message, and the message only appears after a successful add. The add method ran without an exception. But the list we see afterwards doesn’t contain the task. So either the task was added somewhere else, or it was removed.

### Step 2: a theory, and a way to test it

{{code 17/CaseScoped/Services/TaskRepository.cs 12-17}}

Step two: a theory. Added somewhere else would happen if there were more than one list. And each `TaskRepository` object has its own list. So my theory: there’s more than one task repository. How can we test that? Make each repository announce itself when it’s created. I added a static counter, which belongs to the class itself, so it’s shared by all task repository objects. And the constructor now takes an I logger, from dependency injection. Every time a repository is created, it adds one to the counter, and logs: `TaskRepository` number, and the number. Logging is better than guessing.

### Step 3: the evidence

{{picture 17-118-0 | Step 3: the evidence. Real output - .NET SDK 10.0.114 - CaseScoped's console, during the test; $ # open /Tasks, click Add a task, send the form, refresh, click Done; TaskRepository number 1 created; TaskRepository number 2 created; TaskRepository number 3 created; TaskRepository number 4 created; TaskRepository number 5 created; TaskRepository number 6 created; TaskRepository number 7 created}}

Step three: run the same test again, and watch the console. Here are the real log lines. Seven repositories! For 7 requests: the list, the empty form, the POST, the redirected list, the refresh, the Done POST, and the list again. So every request got a brand new task repository, with a brand new list containing only the four sample tasks. The POST added order new cups to repository number three. Then the redirect created repository number four, which had never heard of it. The task wasn’t removed. It was added to a list that was thrown away when the request ended.

### Step 4: the cause, in Program.cs

{{picture 17-119-0 | Step 4: the cause, in Program.cs. CaseScoped (the bug) builder.Services.AddScoped<TaskRepository>(); anew repository for every request; each one starts with the 4 sample tasks; changes vanish when the request ends; TaskFlow (the fix); builder.Services.AddSingleton<TaskRepository>(); one repository for the whole app every request sees the same list; changes stay until the app stops}}

Step four: find the cause. The log points straight at how the repository is registered. And there it is, in `Program.cs`. `CaseScoped` used add scoped: one object per request, as you learned in Chapter 16. For a class that stores data in its own memory, that’s wrong. The fix is one word: add singleton, one object for the whole app. Why would anyone write add scoped here? Because it’s often the right choice. Later, when TaskFlow uses a database, the repository won’t keep data in its own list.

It will use a database connection, and those are normally scoped, one per request, while the data itself lives safely in the database. Copying that registration before there’s a database causes exactly this bug. The lesson: the right lifetime depends on where the data lives.

### Step 5: check the fix

{{picture 17-120-0 | Step 5: check the fix. Real output - .NET SDK 10.0.114 - CaseFixed (AddSingleton), the same test; $ # the same steps, with AddSingleton; TaskRepository number 1 created; # what the page showed: # after adding: 5 of 5 tasks still to do. # after refresh: 5 of 5 tasks still to do. # after Done: 4 of 5 tasks still to do.}}

Step five: fix, and check with the same test. `CaseFixed` is identical, except for add singleton. The real console: `TaskRepository` number one created. Just one, for the whole test. And the pages behaved correctly. After adding: five of five tasks still to do. After refreshing: still five, nothing added twice. After Done: four of five. The bug is fixed, and we know why. The method is worth more than this particular bug. Observe exactly. Form a theory. Collect evidence, here with logging, instead of guessing. Find the cause. And test the fix the same way you found the problem. You’ll use this method in every chapter from now on.

### TaskFlow’s finished Program.cs

{{code 17/TaskFlow/Program.cs 1-16}}

To finish the case study, here’s TaskFlow’s complete `Program.cs` at the end of this chapter, with the fix in place. Compared with the template, only three lines changed. Line 1: using `TaskFlow.Services`. And lines 8 and 9: a comment, and the singleton registration. Comments like this one, explaining why, are worth writing. They stop a future you, or a colleague, from changing singleton to scoped without thinking. Everything else is the template’s pipeline, unchanged. Keep this file as it is: Chapter 18 starts from here.

## Independent practice {: data-t="6736" }

### Independent practice (in your practice materials)

{{picture 17-122-0 | Independent practice (in your practice materials). Sunny Café's menu, in MVC High-priority tasks; A new MVC project, CafeMvc: a A new action, /Tasks/High, that shows only model, a MenuController with Index and High tasks, reusing the Index view with Details, two views, and a Menu link. View("Index", tasks).}}

And two independent exercises, without step-by-step help. The solutions are in this chapter’s code folder, under Solutions, and I ran both. Practice A: Sunny Café’s menu, as an MVC app. A new project called Cafe MVC, with a menu item model, a menu controller with Index and Details, two views, and a Menu link in the layout. Details must return 404 for an id that doesn’t exist. Practice B: in TaskFlow, a new action, `/Tasks/High`, that shows only the high priority tasks.

The twist: don’t write a new view. Reuse the Index view, by writing return View, with two arguments: the name Index, and the filtered list. And change the heading, so that the page says what it’s showing.

### Hints, if you get stuck

{{picture 17-123-0 | Hints, if you get stuck. A: start with dotnet new mvc -n CafeMvc, then the model, then the controller; A: keep the items in a static list inside MenuController: the menu never changes; A: Views/Menu/Index.cshtml (@model and Details.cshtml (@model MenuItem); B: filter with LINQ: .Where(t > t.Priority "High").ToList(); B: View("Index", tasks) chooses the view by name; B: pass the heading in ViewData, and use it in the view with a default}}

Try both exercises on your own first. If you get stuck for more than ten minutes, here are some hints, without giving the whole answer. For practice A: create the project, then write the model, then the controller, building after each step. The menu items never change while the app runs, so a static list inside the menu controller is fine here. Static means the list belongs to the class, so it isn’t recreated for each new controller. That’s different from TaskFlow, whose tasks change, and need a shared repository.

Then two views, in `Views/Menu`: Index, whose model is a list of menu items, and Details, whose model is one menu item. Format prices with To String, 0.00, so that 2.2 shows as 2.20. For practice B: get all the tasks from the repository, and filter them with LINQ’s Where, keeping only those whose priority is High. Return View, with the view’s name, Index, as the first argument, and the filtered list as the second.

That tells ASP.NET Core which view to use, instead of looking for High `.cshtml`. And to change the heading, put it in `ViewData` in the High action. In the view, read it, and use My tasks when there isn’t one. The two question marks operator, from Chapter 6, is perfect for that.

### The solutions, running

{{picture 17-124-0 | The solutions, running. Screenshot. Chromium; CafeMvc Home Privacy Menu TaskFlow Home My tasks About; Menu High-priority tasks; Item Size Price; Coffee (V) 250 €2.20 2 of 2 tasks; Tea (V) 300 €1.80 Task Priority Due; Cake (V) one slice €3.75 Write report High Thu 5 Nov Ham sandwich one round €4.50 Call supplier High Sun 8 Nov; (V) means vegetarian. 2026 CafeMvc Privacy 2026 - TaskFlow - Privacy - built in Chapter 17; CafeMvc: /Menu TaskFlowHigh: /Tasks/High}}

Here are the real solutions. On the left, Cafe MVC’s menu, with the café’s four items, prices, and the vegetarian marks. Clicking cake opened `/Menu/Details/3`, which said: one slice, 3.75 euros, vegetarian. And curl showed that `/Menu/Details/9` returns 404. On the right, `/Tasks/High`: only write report and call supplier, two of two still to do, with the heading high-priority tasks, and links to switch between all tasks and high priority only. The tab’s title was High-priority tasks, dash, TaskFlow. The solution passes the heading through View Data, so the same view works for both pages.

## Common mistakes {: data-t="6960" }

### Common mistakes, and how to spot them

{{picture 17-125-0 | Common mistakes, and how to spot them. Mistake; View in the wrong folder, or misspelled Service not registered AddScoped for data kept in memory A link or GET that changes data POST that returns a page; Form field name parameter name; No null check before using a found item; What happens; view was not found', with the searched paths; 'Unable to resolve service for type changes vanish after each request anyone (or any robot) can trigger it refresh sends the form again the value arrives as null or; 500 error for a bad id; Fix … The picture shows more.}}

Let’s collect this chapter’s common mistakes. A view in the wrong folder, or with a misspelled name: the error lists every path it searched. Compare them with your files. A service that isn’t registered: unable to resolve service. Register it in `Program.cs`. Add scoped for a class that keeps data in its own memory: changes vanish. Use add singleton until there’s a database. A link, or any GET, that changes data. Use a form with method post.

A POST action that returns a page directly: refreshing sends the form again. Redirect after the POST. A form field whose name doesn’t match the action’s parameter: the value arrives as null, or zero, without any error. Check the spelling of both. And using an item without checking for null: a wrong id gives a 500 error, instead of a 404.

### A page doesn’t appear? Check in this order

{{picture 17-126-0 | A page doesn’t appear? Check in this order. Is the app running, and is this the right port? Status code: 404 (no route) or 500 (an exception)? 404: controller and action names, [HttpGet]/[HttpPost], the id; 500: read the first lines of the error page, or the console; Old behaviour? Stop the app and run it again; Still stuck? Build, and fix the first error first}}

When a page doesn’t appear as you expected, it’s easy to change things at random. Instead, check in this order. It turns a frustrating problem into a short list of questions. One: is the app running, and are you using the port from the now listening on line? Two: what’s the status code? Use curl `-i`, or the Network tab in the browser’s developer tools. 404 and 500 mean very different things. Three: for a 404 check the controller’s name, the action’s name, whether the action accepts this method, GET or POST, and whether your own code returned Not Found, for example for a missing id. Four: for a 500 read the first lines of the error page, or the fail message in the console.

Five: if the page shows old content, stop the app, and run it again. And six: if it still won’t work, run dotnet build, and fix the first error first. Most problems are found by question three.
