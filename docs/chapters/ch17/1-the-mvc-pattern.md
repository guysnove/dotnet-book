---
chapter: 17
lesson: 1
---

# The MVC pattern

## Why this matters {: data-t="154" }

### Where we’re heading: TaskFlow, built by the server

{{picture 17-002-0 | Screenshot: TaskFlow at the end of this chapter. A green message, Added “Order new cups”, then “5 of 5 tasks still to do”, a blue “Add a task” button, and a table with five tasks. Write report has a red Overdue badge, and every row has a Done button.}}

Here’s where we’re heading. This is TaskFlow at the end of this chapter, running on my computer. It has a menu at the top, a list of tasks in a table, a button for adding a task, and a Done button on every row. The first task is late, so it has a red overdue badge. It looks a little like the TaskFlow page from Chapter 16, but it works completely differently. In Chapter 16, the server sent a fixed HTML file, and then JavaScript in the browser asked for the tasks as JSON, and built the list itself.

Here, the server builds the whole page in C#, with the tasks already inside the HTML, and sends it ready to display. The green message at the top says: added, order new cups. I had just filled in the add a task form, and the server added the task, and sent me back to the list. By the end of this chapter, you’ll have built every part of this yourself.

### Two ways to make a page with data in it

| Chapter 16: built in the browser | Chapter 17: built on the server (MVC) |
| --- | --- |
| The server sends a fixed HTML file | The browser asks for `/Tasks` |
| JavaScript fetches the data as JSON | C# gets the data, and a view fills in the HTML |
| JavaScript builds the list in the page | The browser receives a finished page |
| Without JavaScript: an empty list | Works even with JavaScript turned off |

Let’s compare the two approaches, because both are common, and you’ll use both in this book. On the left, Chapter 16’s way. The server sends a fixed HTML file. JavaScript, running in the browser, fetches the data as JSON, and builds the list. If JavaScript fails, or is turned off, the visitor sees an empty list. On the right, this chapter’s way, called server-side rendering. The browser asks for `/Tasks`. C# code on the server gets the data, and a view, which is a template of HTML, fills it in.

The browser receives a finished page, ready to display. Search engines can read it, and it works even without JavaScript. Neither way is always better. Server-built pages are simpler to write, and they’re a great place to start. Data sent as JSON is what you’ll use for web APIs, in Chapter 26, and for pages that update without reloading. Many real applications mix both.

## The MVC pattern {: data-t="299" }

### Model, View, Controller

{{picture 17-004-0 | A request, GET /Tasks, goes to the controller, which receives it and decides what to do. The controller gets the model, the data: a list of tasks. It hands the model to the view, an HTML template that is filled with the model. The response is a finished HTML page.}}

Now the big idea of this chapter: the model, view, controller pattern, usually shortened to MVC. It splits the work of answering a request into three parts, each with one job. A request arrives: for example, get `/Tasks`. It goes to a controller. A controller is a C# class that receives requests and decides what to do with them. It’s the part in charge. The controller gets the data it needs. That data is the model: here, a list of tasks. Models are plain C# classes, like the task item class you’ll write soon. They know nothing about HTML or web pages.

Then the controller hands the model to a view. A view is a template: a file of HTML with small pieces of C# inside it, that fill in the data. The view knows how to display a list of tasks, but it doesn’t know where they came from. And the view’s finished HTML is sent back as the response. Why split things up like this? Because each part can change without breaking the others. You can redesign the page, by editing only the view.

You can move the tasks into a database, by changing only how the controller gets the model. And when something goes wrong, you know where to look.

### An everyday picture: a café

| In MVC | In a café | What it does |
| --- | --- | --- |
| Controller | the waiter | takes your order, asks the kitchen, brings back the plate; doesn’t cook |
| Model | the food | the actual thing you ordered: just the data, with no plate or decoration |
| View | the plate | how the food is presented; the same food can be served on different plates |

If that’s a little abstract, here’s an everyday picture, using Sunny Café. The controller is the waiter. The waiter takes your order, asks the kitchen for what you wanted, and brings it back. But the waiter doesn’t cook, and doesn’t decide how the plate looks. The model is the food itself: the data. A slice of cake is a slice of cake, however it’s served. And the view is the plate, the presentation. The same cake could be served on a plate, in a box to take away, or described on the menu board.

In the same way, the same list of tasks could be shown as a table, as cards on a phone, or sent as JSON. Like every comparison, this one isn’t perfect, but it captures the idea: each part has one job.

### MVC is everywhere

| Framework | Language | About it |
| --- | --- | --- |
| ASP.NET Core MVC | C# | what you’re learning now |
| Spring MVC, Laravel | Java, PHP | controllers and views, with the same idea |
| Ruby on Rails | Ruby | made the pattern popular for web apps in the 2000s |
| Django | Python | the same split, under different names |

One reason MVC is worth learning well is that you’ll meet it far beyond ASP.NET Core. The pattern is older than the web itself: it was first described in the late 1970s, for desktop programs. You’re learning ASP.NET Core MVC, in C#. Spring MVC, for Java, and Laravel, for PHP, use controllers and views in a very similar way. Ruby on Rails, for the Ruby language, made the pattern popular for web applications in the two thousands.

And Django, for Python, uses the same split of responsibilities, although it gives the parts different names. So the ideas in this chapter will transfer, if you ever work in another language. The details change, but the thinking is the same: keep the data, the decisions, and the display apart.

{{ask ch17-mvc}}

## Creating the project {: data-t="518" }

### dotnet new mvc: creating TaskFlow

```text
$ dotnet new mvc -n TaskFlow
The template "ASP.NET Core Web App (Model-View-Controller)" was created successfully.
This template contains technologies from parties other than Microsoft, see
  https://aka.ms/aspnetcore/10.0-third-party-notices for details.

Processing post-creation actions...
Restoring /home/you/projects/TaskFlow/TaskFlow.csproj:
  Determining projects to restore...
  Restored /home/you/projects/TaskFlow/TaskFlow.csproj (in 147 ms).
Restore succeeded.
```

Let’s create TaskFlow. Open a terminal in the folder where you keep your projects, and type: dotnet new MVC, `-n`, TaskFlow. Here’s the real output. The template is called ASP.NET Core Web App, Model View Controller. Dash n TaskFlow gives the project its name, and creates a folder called TaskFlow for it. The second line says the template contains technologies from parties other than Microsoft. That’s Bootstrap, a popular CSS framework, and jQuery, an older JavaScript library. They’re included so that the starting pages look tidy.

The link explains their licences, which allow you to use them freely. Then dotnet restores the project: it checks that everything the project needs is available. Restore succeeded. The project is ready to run. On Windows, you can also create the same project in Visual Studio, by choosing the template called ASP.NET Core Web App, Model View Controller. The files are the same.

### What the template created

```text
TaskFlow/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   └── ErrorViewModel.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _Layout.cshtml.css
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/   (css, js, lib, favicon.ico)
├── Properties/launchSettings.json
├── appsettings.json, appsettings.Development.json
├── Program.cs
└── TaskFlow.csproj
```

Here’s what the template created. It’s more than the empty web project from Chapter 16, so let’s go through it calmly. You don’t need to memorise this: you’ll get to know every file by using it. Three folders match the three letters of MVC. Controllers, with one controller called home controller. Models, with one small model called error view model. And Views, with the pages. Inside Views, there’s a folder for each controller: Home holds the views for the home controller, Index and Privacy. Shared holds things used by many pages: the layout, which is the frame around every page, and the error page.

The files ending in `.cshtml` are Razor views: HTML, with C# inside. And two special files whose names start with an underscore: `_ViewImports` and `_ViewStart`. You’ll see what they do in a moment. The rest you know from Chapter 16. wwwroot holds the public files: CSS, JavaScript, and a lib folder with Bootstrap and jQuery. Properties holds `launchSettings.json`, with the port. The app settings files hold settings. `Program.cs` is where the app starts. And TaskFlow `.csproj` describes the project.

### Each folder, and its job

| Folder or file | What goes there | In TaskFlow, later |
| --- | --- | --- |
| `Controllers/` | classes that receive requests (`…Controller.cs`) | `TasksController.cs` |
| `Models/` | plain C# classes for your data | `TaskItem.cs` |
| `Views/Home/`, `Views/Tasks/` | one `.cshtml` file for each page, in a folder for each controller | Index, Details, Create |
| `Views/Shared/` | the layout, and pieces used by many pages | `_Layout.cshtml` |
| `wwwroot/` | public files: CSS, JavaScript, images | `css/site.css` |
| `Program.cs` | starts the app: services and pipeline | registers TaskRepository |

Here’s the same information as a table, with what each folder will hold in TaskFlow by the end of the chapter. Controllers: classes whose names end in Controller. You’ll add `TasksController`. Models: plain C# classes for the data. You’ll add task item. Views: one folder per controller, and one file per page. You’ll add a Tasks folder, with three views. Shared: the layout, which you’ll change to add TaskFlow’s menu. wwwroot: public files, like your CSS.

And `Program.cs`, where you’ll register a service that stores the tasks. These folder names aren’t just a tidy habit. ASP.NET Core really looks for views in the Views folder, using the controller’s name, as you’ll see very soon.

### The template’s Program.cs

{{code 17/TaskFlow_0_Template/Program.cs 2-17}}

Let’s open `Program.cs`, exactly as the template wrote it. Its shape is the same as in Chapter 16: create a builder, add services, build the app, set up the pipeline, and run. Line 4: add controllers with views. This registers everything MVC needs: controllers, Razor views, and the tag helpers you’ll meet soon. Without this line, none of this chapter would work. Lines 9 to 14 run only when the app is not in Development, so on a real server. Use exception handler sends visitors to a friendly error page, `/Home/Error`, instead of the developer error page.

And use HSTS tells browsers to always use the secure HTTPS address in future. You’ll look at both properly in Chapter 27, on security. Line 16: use HTTPS redirection. If a request arrives on the plain, insecure HTTP address, this middleware redirects it to HTTPS. Remember this line: it will explain a warning in the console in a moment.

{{code 17/TaskFlow_0_Template/Program.cs 14-29}}

Line 17: use routing, which matches each request’s address to a piece of code. And line 19: use authorization, which checks permissions. TaskFlow has no logins yet; they arrive in Chapter 25. Line 21: `MapStaticAssets`. This is a newer, faster version of the use static files you met in Chapter 16. It serves the public files from wwwroot, and adds some clever caching. And lines 23 to 26: `MapControllerRoute`. This is the most important part for this chapter.

It sets up the default route, a pattern that turns an address into a controller and an action. We’ll take it apart in a moment. Finally, line 29: `app.Run`.

## Running it {: data-t="901" }

### dotnet run: the template’s first start

```text
$ cd TaskFlow
$ dotnet run
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5135
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /home/you/projects/TaskFlow_0_Template
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
```

Now let’s run it. Change into the TaskFlow folder, with cd TaskFlow, and type dotnet run. Here’s the real console output. Now listening on: HTTP, localhost, colon 5135. The template picked this port at random when it created the project, so your number will almost certainly be different. Always read this line, and use your own number. Application started. Hosting environment: Development. And the content root path: the project’s folder. I’ve shortened the start of that path.

The folder is called `TaskFlow_0_Template`, because I kept an untouched copy of the fresh project, so that you can compare it with the finished TaskFlow. It’s in this chapter’s code folder. And then a warning, in yellow on most terminals: failed to determine the HTTPS port for redirect. This comes from the HTTPS redirection line in `Program.cs`. `dotnet run` used the HTTP launch profile, which only has an HTTP address. So the middleware has nowhere to redirect to.

It logs this warning once, and lets the request continue on HTTP. For learning on your own computer, this warning is harmless, and you can ignore it. If you’d like it to go away, run with the HTTPS profile, with dotnet run `--launch` profile HTTPS, as you saw in Chapter 16. In this chapter, I’ll keep using plain HTTP, because it makes the requests easier to read.

### The template’s home page

{{picture 17-013-0 | Screenshot: TaskFlow, fresh from the template. A menu with Home and Privacy, the word Welcome, and a footer.}}

Open the address in a browser, and here’s the home page, exactly as the template made it. A white bar at the top, with the name TaskFlow, and two links: Home and Privacy. A big welcome heading. And a footer, at the bottom. The browser tab shows the page’s title: home page, dash, TaskFlow. Remember that dash TaskFlow: you’ll see exactly where it comes from, when we look at the layout. Click Privacy, and you get a second page, with the same bar and the same footer. That’s the layout at work: one frame, shared by every page.

### The view behind it: Views/Home/Index.cshtml

{{code 17/TaskFlow_0_Template/Views/Home/Index.cshtml 1-8}}

Let’s peek at the view behind that page, so you can see how little it contains. It’s Views, `/home`, `/Index` `.cshtml`, from the fresh template. Lines 1 to 3: a code block that sets the title to home page. That’s where the first half of the tab’s title came from. And lines 5 to 8: a div with Bootstrap’s text center class, a big heading, and a paragraph with a link. That’s all. No doctype, no head, no menu, no footer.

The view describes only the middle of the page. Everything around it comes from somewhere else, which we’ll explore in the layout section. Later in the chapter, you’ll replace this welcome text with TaskFlow’s own.

### Starting, stopping and restarting

1. **Start:** `dotnet run` builds the project, then starts it.
2. **Stop:** press Ctrl+C in the same terminal.
3. **Restart:** did you change a `.cs` or `.cshtml` file? Press Ctrl+C, then `dotnet run` again.
4. **“Address already in use”?** Another copy is still running. Stop it first.

A quick reminder of the routine you’ll repeat many times in this chapter, because it trips up almost every beginner. `dotnet run` builds the project, which compiles your C# and your views, and then starts it. Control and C, in the same terminal, stops it. The console says: application is shutting down. After changing a C# file, or a view, stop the app, and run it again. A running app doesn’t notice your changes. I tested this for views too, and you’ll see the real result in the debugging section.

And if dotnet run says the address is already in use, an earlier copy is still running, maybe in another terminal window. Stop that one first.

### On a phone: the menu folds away

{{picture 17-016-0 | Two screenshots of the start page on a phone, 390 pixels wide. In the first, the menu is folded behind a button. In the second, after a tap on that button, the links Home and Privacy are visible.}}

The template’s pages are responsive, thanks to Bootstrap. Here’s the same page on a phone-sized screen, 390 pixels wide. The two links have disappeared, and there’s a button with three lines, often called a hamburger button. Tap it, and the menu opens, with Home and Privacy. That’s done by Bootstrap’s CSS and JavaScript, which are in the `wwwroot/lib` folder. You built the same kind of behaviour by hand in Chapter 14. Here, it comes for free.

### One page, seven requests

| Method | Path | Status |
| --- | --- | --- |
| GET | `/` | 200 |
| GET | `/css/site.css?v=…` | 200 |
| GET | `/lib/jquery/dist/jquery.min.js` | 200 |
| GET | `/js/site.js?v=…` | 200 |
| GET | `/TaskFlow.styles.css?v=…` | 200 |
| GET | `/lib/bootstrap/dist/css/bootstrap.min.css` | 200 |
| GET | `/lib/bootstrap/dist/js/bootstrap.bundle.min.js` | 200 |

As you learned in Chapter 16, one page usually means many requests. I recorded what Chromium really asked for when it opened the home page. Seven requests. First, get `/`: the page itself, answered by the home controller. Status 200. Then three stylesheets: Bootstrap’s CSS, the site’s own CSS, and one called TaskFlow dot `styles.css`, which we’ll come back to. The `?v=`, followed by a long code, is a version code, added by ASP.NET Core.

It changes whenever the file changes, so browsers never use an old copy of your CSS. And three JavaScript files: the site’s own script, Bootstrap’s script, and jQuery. All 200 all served from wwwroot. Only the first request reached a controller. The other six were answered by the static assets middleware, before routing even started.
