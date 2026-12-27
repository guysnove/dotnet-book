---
chapter: 17
lesson: 7
---

# Debugging a web app

## Debugging {: data-t="5872" }

### Error 1: forgetting to register the service

{{picture 17-108-0 | Screenshot: the developer exception page. “InvalidOperationException: Unable to resolve service for type ‘TaskFlow.Services.TaskRepository’ while attempting to activate ‘TaskFlow.Controllers.TasksController’.”}}

Now, debugging. Here are three mistakes that almost everyone makes while building their first MVC app, and the real messages they produce. Mistake one: I made a copy of TaskFlow, and deleted the `AddSingleton` line from `Program.cs`. It built without any errors. Then I opened `/Tasks`. The error is an `InvalidOperationException`: it couldn’t resolve a service of type `TaskFlow.Services.TaskRepository` while activating `TaskFlow.Controllers.TasksController`. Let’s translate. Activate means create. ASP.NET Core tried to create a tasks controller.

Its constructor needs a task repository. But nobody registered one, so there was nothing to pass in. The fix is the line we deleted: `builder.Services.AddSingleton<TaskRepository>()`. Notice what didn’t fail: the home page still worked perfectly, because the home controller doesn’t need a repository. This error only appears when you visit a page whose controller needs the missing service. So after adding a service, visit a page that uses it.

### The same error, in the console

```text
# dotnet run, then open /Tasks
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: Unable to resolve service for type
        'TaskFlow.Services.TaskRepository' while attempting to activate
        'TaskFlow.Controllers.TasksController'.
```

The same error also appears in the terminal where `dotnet run` is running, marked `fail`, followed by a long stack trace, which I’ve left out. The console is especially useful when the page itself doesn’t show details, for example in Production, or when the error happened during a form post. Get into the habit of glancing at the console whenever something goes wrong.

### Reading the developer exception page

| Part of the page | What it tells you |
| --- | --- |
| The first lines | the exception’s type and message: read these first, slowly |
| Stack | the methods that were running; look for your own files and line numbers |
| Query, Cookies, Headers | what the request contained |
| Routing | which route and endpoint matched, and the route values |

You see this page only in Development. Visitors in Production see a plain error page instead. The console shows the same error, marked `fail`.

You’ve now seen the developer exception page twice. Here’s how to read it, rather than panic at it. Start with the first lines: the type of exception, and its message. Read them slowly, word by word. Most of the time, the answer is already there, as in both errors you’ve seen. The Stack tab lists the methods that were running when the error happened. Most belong to ASP.NET Core itself. Look for lines that mention your own files, with a line number.

The Query, Cookies, and Headers tabs show what the request contained. They’re useful when the problem depends on what was sent. The Routing tab shows which route matched, and the values it found, like the controller, the action, and the id. Remember that this page only appears in Development, because it reveals your code. And the console shows the same information, which is often easier to copy into a search engine.

### Error 2: a typo in a view

```text
$ dotnet build
TaskFlow/Views/Tasks/Index.cshtml(34,79): error CS1061: 'TaskItem' does not contain a
  definition for 'Titel' and no accessible extension method 'Titel' accepting a first
  argument of type 'TaskItem' could be found (are you missing a using directive or an
  assembly reference?)
    0 Warning(s)
    1 Error(s)
```

Mistake two: a spelling mistake inside a view. In a copy of TaskFlow, I changed `@task.Title` to `@task.Titel`, and ran `dotnet build`. Here’s the real result. Build failed. The error gives the file, `Views/Tasks/Index.cshtml`, and in brackets, line 34, column 79. Then the error code, CS1061, and the message, which says that `TaskItem` has no definition for `Titel`. This is good news. Because the view is strongly typed, with `@model`, the compiler checks every property name in the view, just like in ordinary C#.

The mistake is caught before the app even starts. Views without `@model` can’t be checked like this, which is one more reason to always declare the model.

### Error 3: one extra curly bracket

```text
$ dotnet build
TaskFlow/Views/Tasks/Index.cshtml(24,1): error RZ1006: The else block is missing a
  closing "}" character.  Make sure you have a matching "}" character for all the "{"
  characters within this block, and that none of the "}" characters are being
  interpreted as markup.
TaskFlow/Views/Tasks/Index.cshtml(26,6): error RZ1025: The "table" element was not
  closed.  All elements must be either self-closing or have a matching end tag.
TaskFlow/Views/Tasks/Index.cshtml(33,18): error RZ1025: The "tr" element was not closed.
  All elements must be either self-closing or have a matching end tag.
…
    10 Error(s)
```

Mistake three is trickier. On line 39 of the Index view, after `@if (task.IsOverdue(…))`, I typed two opening curly brackets instead of one. Just one extra character. The build reported 10 errors. Here are the first three, and the count. The first error doesn’t even point at line 39. It says line 24: the else block is missing a closing curly bracket. And then: the table element was not closed, the tr element was not closed.

Some of the later errors point into a generated file, in the obj folder, that you never wrote. Here’s what happened. The extra bracket opened a block that was never closed. So Razor thought the else block, which starts on line 24, never ended, and everything after it became confused. Errors like this report where the damage was noticed, not where the mistake is. Two rules help. First: fix the first error, then build again, because one mistake often causes many errors.

Second: when the message mentions a missing bracket or an unclosed element, look at the brackets inside that block, line by line. Your editor helps too: put the cursor next to a bracket, and it highlights the matching one. And building after every small change, as in the guided exercises, means the mistake is always in the last few lines you wrote.

### Error 4: a field name that doesn’t match

{{picture 17-113-0 | Screenshot: the form in the project NameMismatch, after typing “Order new cups” and sending it. It says “Please give the task a title.”, and the title box is empty.}}

Mistake four produces no error message at all, which makes it sneaky. In another copy of TaskFlow, called `NameMismatch`, I changed one attribute in the form: the title box’s name became `taskTitle`, instead of `title`. Everything built. Then I typed “Order new cups”, and clicked Add task. The real result was the red message asking for a title. But I did give it a title! What happened? The form sent a field called `taskTitle`.

The action has a parameter called `title`. Nothing matched, so model binding left `title` as `null`, and the action’s check did its job, correctly. When a value seems to disappear between the form and the action, compare the field’s name attribute with the parameter’s name, letter by letter. Capital letters don’t matter here, but every other character does. The browser’s developer tools help: on the Network tab, click the POST request, and look at the form data, to see the exact names that were sent.

### Error 5: changing a view while the app runs

| What I did | The About page’s heading |
| --- | --- |
| Started TaskFlow, opened `/Home/About` | About TaskFlow |
| Changed the `<h1>` in About.cshtml, saved, refreshed | About TaskFlow |
| Stopped the app, ran it again, refreshed | About TaskFlow (edited) |

And mistake five is about expectations. Many beginners think that views, being mostly HTML, update as soon as you save them. I tested it, with a copy of TaskFlow. I started the app, and opened the About page. The heading said: About TaskFlow. Then, with the app still running, I changed the heading in `About.cshtml` to “About TaskFlow (edited)”, saved the file, waited, and refreshed. The heading still said: About TaskFlow. The running app didn’t notice. Only after stopping the app, and running it again, did the page show: About TaskFlow (edited). That’s because views are compiled into the app when it’s built, just like your C#.

So the rule is the same for every file: stop, and run again. Tools like `dotnet watch`, and Visual Studio’s hot reload, can apply some changes automatically, but on the computer I used for this book, `dotnet watch` didn’t detect changes, as I mentioned in Chapter 16, so I can’t show it to you working.
