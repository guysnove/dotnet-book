---
chapter: 17
lesson: 5
---

# Building TaskFlow

### TaskFlow’s first real pages

{{picture 17-064-0 | TaskFlow’s first real pages. A model, a place to keep tasks, a controller, and three views; - TaskRepository - TasksController - Index, Details and Create views}}

You now know all the pieces. Let’s use them to build TaskFlow’s pages. Here’s the plan. A model class, task item, for one task. A class that keeps the list of tasks, called `TaskRepository`. A tasks controller, with actions for the list, one task’s details, adding a task, and marking a task as done. And three views: Index, Details, and Create. We’ll build them in that order, and run the app after each step.

### The model: Models/TaskItem.cs

{{code 17/TaskFlow/Models/TaskItem.cs 1-16}}

First, the model. Create a file called `TaskItem.cs`, in the Models folder. Line 1: the namespace, `TaskFlow.Models`, matching the folder. Line 4: a public class, `TaskItem`. Lines 6 to 10: five properties, the same information TaskFlow has had since Chapter 11. An Id number. A title, starting as an empty string. A priority, which starts as Medium. A due date, of type date only, with a question mark, so it can be null, meaning no due date.

And Done, true or false. And lines 13 to 16: a method, is overdue. It takes today’s date as a parameter, and returns true if the task isn’t done, has a due date, and that date is before today. Why pass today in, instead of reading the clock inside the method? Because it makes the method easy to test. In Chapter 28, you’ll write automatic tests for it, and choose any date you like for today.

### Keeping the tasks: Services/TaskRepository.cs

{{code 17/TaskFlow/Services/TaskRepository.cs 5-20}}

Next, a class that keeps the tasks. Make a new folder called Services, and in it, `TaskRepository.cs`. A repository is a common name for a class whose job is to store and find data. The controller will ask the repository for tasks, without knowing how they’re stored. Line 9: a private list of task items, where the tasks live, in the server’s memory. As the comment on line 6 says, they’re lost when the app stops.

In Chapter 23 the repository will use a real database instead. The controller won’t need to know any SQL. It will only need small edits, because the methods also become asynchronous. Line 10: a lock. A web server answers many requests at the same time. If two requests changed the list at the very same moment, the list could be damaged. Lock blocks, which you’ll see below, make requests take turns with the list. You don’t need to understand the details yet: just know why it’s there. Lines 12 to 20: the constructor adds four sample tasks. New, followed by empty brackets and curly brackets, creates a task item and sets its properties: C# knows the type, because the list only holds task items. Their due dates are calculated from today: two days ago, tomorrow, in five days, and none. So whenever you run it, the first task is overdue, and the others aren’t.

{{code 17/TaskFlow/Services/TaskRepository.cs 29-44}}

Lines 23 to 31: get all. It returns the tasks sorted: unfinished ones first, then by due date. Tasks with no due date use the biggest possible date, so they go last. These are the LINQ methods, order by and then by, from Chapter 9.

{{code 17/TaskFlow/Services/TaskRepository.cs 53-66}}

Lines 34 to 40: find. It returns the task with that id, or null, if there isn’t one. That’s what the question mark after task item means.

### Registering the repository in Program.cs

{{code 17/TaskFlow/Program.cs 1-11}}

Lines 42 to 51: add. It works out the next id, one more than the biggest, creates the task, adds it, and returns it.

{{code 17/TaskFlow/Program.cs 1-11}}

And lines 54 to 66: mark done. It finds the task, and returns false if there’s no such task. Otherwise, it sets Done to true, and returns true.

{{code 17/TaskFlow/Program.cs 1-11}}

Now, how will the controller get the repository? Through dependency injection, which you met in Chapter 16. First, register it, in `Program.cs`. Line 1: using `TaskFlow.Services`, so `Program.cs` knows the class. And line 9: `builder.Services.AddSingleton`, `TaskRepository`. Singleton means: create one task repository, the first time it’s needed, and give that same object to everyone, for as long as the app runs. That’s exactly what we want: one shared list of tasks. Remember the other choice from Chapter 16: add scoped, which makes a new object for every request. For TaskFlow’s repository, that would be a serious bug. Keep that thought: it’s the subject of this chapter’s case study.

### Why a separate repository?

| The list inside the controller | A registered repository |
| --- | --- |
| A new controller is made for every request | One object, shared by every request |
| So its list would start again every time | Any controller can ask for it |
| Other controllers can’t reach it | The controller doesn’t know how tasks are stored |
| Changing storage means changing every action | Chapter 23 swaps the list for a database |

You might wonder why we don’t simply put the list of tasks inside the controller. It’s a good question, and the answer says something important about controllers. ASP.NET Core creates a new controller object for every single request, and throws it away afterwards. A list stored in an ordinary field of the controller would start again for every request, and anything you added would vanish. Other controllers, like a future projects controller, couldn’t reach it.

And when the tasks move into a database, every action would need rewriting. A separate repository, registered once, fixes all of that. It’s shared by every request, any controller can ask for it in its constructor, and the controller only knows that it can ask for tasks, not how they’re stored. When Chapter 23 moves the tasks into a database, only the repository changes.

### Controllers/TasksController.cs

{{code 17/TaskFlow/Controllers/TasksController.cs 6-21}}

And now the controller. Create `TasksController.cs`, in the Controllers folder. Here’s the finished file. We’ll read the first half now, and the rest when we build the form. Line 6: public class `TasksController`, inheriting from Controller. Because of its name, it answers addresses starting with `/Tasks`. Lines 8 to 14: a private field for the repository, and a constructor with a `TaskRepository` parameter. You never create a controller yourself. For every request, ASP.NET Core creates a new tasks controller, sees that its constructor needs a task repository, and passes in the one registered in `Program.cs`. That’s dependency injection.

The constructor just keeps it in the field, for the actions to use. Lines 17 to 21: Index, for `/Tasks`. Get all the tasks from the repository, and return View, with the list as the model. That’s the whole action. It’s short because the work is shared out: the repository finds the data, the view displays it.

{{code 17/TaskFlow/Controllers/TasksController.cs 20-35}}

Lines 24 to 32: Details, for `/Tasks/details/{id}`. Find the task. If it’s null, return `NotFound`. Otherwise, return View, with the task as the model. Checking for null before using the task is essential: someone can always type an address with an id that doesn’t exist.

### Views/Tasks/Index.cshtml: the task list

{{code 17/TaskFlow/Views/Tasks/Index.cshtml 1-16}}

Now the list view. Create a folder called Tasks, inside Views, matching the controller’s name, and in it, `Index.cshtml`. Line 1: `@model`, list of task item. The controller passed a list, so the view expects a list. Lines 2 to 6: a code block. The title, My tasks. Today’s date. And left: the number of tasks that aren’t done, counted with LINQ. Lines 10 to 13: if there’s a message waiting in something called `TempData`, show it in a green alert box. We’ll fill that in when we add tasks, so ignore it for now.

{{code 17/TaskFlow/Views/Tasks/Index.cshtml 23-38}}

Lines 15 to 18: a sentence, like three of four tasks still to do, and a link to the Create action, styled as a small blue button. Lines 20 to 23: if there are no tasks, say so, instead of showing an empty table. Always think about the empty case.

{{code 17/TaskFlow/Views/Tasks/Index.cshtml 36-51}}

Otherwise, lines 26 to 54: a table, with a row for each task. Line 33: the row gets the class `task-done`, if the task is done. That class is in `site.css`, and makes the text grey, with a line through it. Line 34: the title, as a link to the Details action, with `asp-route` id set to the task’s id. Line 35: the priority.

### Date format codes used in TaskFlow

{{picture 17-078-0 | Date format codes used in TaskFlow. Code Means Example; day of the month, no leading zero 5; ddd dddd short full day name Thu Thursday; MMM MMMM short full month name (capital M: month) Nov November; yyyy four-digit year 2026; "ddd MMM" the list's format Thu 5 Nov; the details page's format Thursday 5 November 2026; yyyy"}}

Lines 36 to 42: the due date. Line 37 formats it, like Thu five Nov. If the date is null, `?.` gives null, and the two question marks replace it with a dash. Then, if the task is overdue, a red badge. And lines 43 to 50: for tasks that aren’t done, a small form, with a Done button. It’s a form, not a link, because it changes data, and changes should always be sent with POST. More on that very soon.

The view used `ToString` with a format, ddd d MMM. These little codes are worth knowing, because you’ll format dates on almost every page you build. A single d is the day of the month, without a leading zero: five, not oh five. Three ds give the short day name, Thu, and four give the full name, Thursday. Capital M is the month. Three give Nov, four give November. Watch the capital: small m means minutes, which is a classic mistake.

And four ys give the year. So ddd d MMM gives Thu five Nov, in the list, and the longer format gives Thursday five November 2026 on the details page. Day and month names come out in the server’s language. This server used English. A server set to French would write jeudi, and novembre. Keep that in mind when you deploy to a server in another country.

### /Tasks: the list, built by the server

{{picture 17-080-0 | /Tasks: the list, built by the server. Screenshot. Chromium TaskFlow, on Saturday 7 November; TaskFlow Home My tasks About; My tasks 4 of 4 tasks still to do. Task Priority Due; Write report High Thu 5 Nov Call supplier High Sun 8 Nov Renew licence Medium Thu 12 Nov Plan team lunch Low; 2026 - TaskFlow - Privacy - built in Chapter 17}}

Run the app, and click My tasks. Here’s the real result, on Saturday, the 7th of November. Four of four tasks still to do. The four sample tasks, in the table. Write report, due two days earlier, has the red overdue badge. Plan team lunch has no due date, so it shows a dash, and it’s last. The address bar says `/Tasks`. The menu, the title in the tab, and the footer came from the layout. And the page arrived complete: there’s no JavaScript involved in showing these tasks.

### One row of the real HTML

{{picture 17-081-0 | One row of the real HTML. Screenshot. Real output .NET SDK 10.0.114 the second row of /Tasks, as Chromium received it; $ the row for task 2, Call supplier; <tr class="">; <td><a href="/Tasks/Details/2">Call; <td>High</td>; <td>; Sun 8 Nov; </td>; <td>; <form method="post" action="/Tasks/Done/2">; <button type="submit" class="btn btn-outline-success btn-sm">Done</button>; <input name="__RequestVerificationToken" type="hidden" (about 150 characters)">; </form>; </td>; </tr>}}

Let’s look at the HTML of one row, as the browser received it. This is the row for Call supplier. The class attribute is empty, because the task isn’t done. The link’s H ref is `/Tasks/Details/2`, written by the tag helper. The date became Sun eight Nov. There’s no badge, because it isn’t overdue. And the form: method post, action `/Tasks/Done/2`. Inside it, after the button, there’s an input you didn’t write: type hidden, name `__RequestVerificationToken`, with a long, random value. I’ve shortened it.

The form tag helper added it automatically. It’s a security measure, and you’ll see what it does at the end of this section.

### Views/Tasks/Details.cshtml: one task

{{code 17/TaskFlow/Views/Tasks/Details.cshtml 1-16}}

Next, the details view, for one task. Line 1: `@model`, `TaskItem`. Just one task this time. Line 3: the page’s title is the task’s own title. Line 7: the title again, as the heading. Lines 9 to 31: a description list, the dl element from Chapter 11, with three pairs: priority, due date, and status. The Bootstrap classes row, col SM two, and col SM ten, put each name and value side by side on wider screens.

{{code 17/TaskFlow/Views/Tasks/Details.cshtml 18-33}}

Line 14 formats the date in full: the day’s name, the date, the month’s name, and the year. And lines 18 to 29 choose the status: Done, Overdue with a red badge, or To do. That’s an if, else if, else, like in Chapter 7, but around HTML.

### /Tasks/Details/1

{{picture 17-084-0 | /Tasks/Details/1. Screenshot. Chromium - after clicking 'Write report'; TaskFlow Home About; Write report Priority High Due Thursday 5 November 2026; Status; Back to my tasks; 2026 - TaskFlow - Privacy - built in Chapter 17}}

Line 33: a link back to the list.

Click Write report in the list, and here’s its details page. The address: `/Tasks/Details/1`. Priority, High. Due, Thursday 5 November 2026. Status: overdue, in red. I also opened `/Tasks/Details/4`, Plan team lunch, which has no due date. Its page said: due, no due date, and status, to do. Both branches of the code work. When you test your own pages, always try the unusual cases too: a missing date, an empty list, a very long title.

### The whole journey of GET /Tasks/Details/1

{{picture 17-086-0 | The whole journey of GET /Tasks/Details/1. Browser Middleware Routing new TasksController GET /Tasks/Details/1 static files? no Tasks - Details - id=1 + the TaskRepository; Response _Layout.cshtml Details.cshtml Details(1) 200 OK, the HTML @RenderBody() @model Find(1) > the task}}

Let’s pause, and follow that one click from start to finish, because now you know every step. The browser sends GET `/Tasks/Details/1`. It passes through the middleware in `Program.cs`. Static assets checks whether it’s a file in wwwroot. It isn’t, so it carries on. Routing matches the default pattern: controller Tasks, action Details, and id one. ASP.NET Core creates a new tasks controller, and passes the singleton task repository into its constructor. It calls Details, with id one. Model binding filled in the one.

The action asks the repository to find task one, and gets it back. The action returns View, with the task. The view, `Details.cshtml`, runs, with the task as its model, and sets the title. The layout runs, and places the view’s HTML `@RenderBody`. And the finished page goes back as the response: 200 OK. Then the browser asks for the stylesheets and scripts, as separate requests. All of that took a few milliseconds. When something goes wrong, this list of steps is your map: which step failed?

### /Tasks/Details/99: a task that doesn’t exist

{{picture 17-087-0 | /Tasks/Details/99: a task that doesn’t exist. A screenshot of the page in the browser. The text of the lesson describes it.}}

And one more unusual case: `/Tasks/details/99`. There’s no task 99, so Find returned null, and the action returned Not Found. Curl confirmed: 404, content length zero. And in the browser, a blank page. That’s the correct status code, and much better than a crash. Without the null check, the view would have tried to read `Model.Title` from null, and the visitor would get a 500 error instead. A friendlier not found page comes in Chapter 18.

## Guided exercise 2 {: data-t="4816" }

### Guided exercise 2: the list and details pages

{{picture 17-088-0 | Guided exercise 2: the list and details pages. Build Taskitem, TaskRepository, TasksController (Index, Details) and two views; Then test: /Tasks, a details page, a task with no due date, and /Tasks/Details/99.}}

Guided exercise two: build everything from this section yourself, in your own TaskFlow project.

<details class="answer" markdown="1"><summary>Show the answer</summary>

The model. The repository, in a Services folder. The registration, in `Program.cs`. The tasks controller, with Index and Details. Then the two views, in `Views/Tasks`. After each step, build with dotnet build, to catch mistakes early, rather than all at the end. Then test four things: the list, a details page, the task with no due date, and an id that doesn’t exist, which should give a blank page with status 404. If you get an error page instead, read its first lines carefully. The most common ones are coming up in the debugging section, with their real messages and fixes.

</details>
