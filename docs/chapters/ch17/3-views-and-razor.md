---
chapter: 17
lesson: 3
---

# Views and Razor

## Views {: data-t="2095" }

### How View() finds its file

{{picture 17-037-0 | How View() finds its file. HelloController.Greet() Views/Hello/Greet.cshtml return View(greeting); looked for first if not found Views/Shared/Greet.cshtml looked for next}}

Now, views. When an action says return View, without giving a name, how does ASP.NET Core know which file to use? It uses the names of the controller and the action. For the Greet action, in the hello controller, it first looks for Views, `/Hello`, `/greet` `.cshtml`. The folder is named after the controller, without the word Controller, and the file is named after the action. If that file doesn’t exist, it looks in the Shared folder: `Views/Shared/Greet.cshtml`.

And if it isn’t there either, you get an error, which you’ll see soon. So the folder and file names really matter: they’re how controllers find their views. This idea, where names decide behaviour instead of extra code, is called convention over configuration, and ASP.NET Core uses it a lot.

### A tiny model: Greeting

{{code 17/MvcBasics/Models/Greeting.cs 1-8}}

Here’s the model that Greet hands to its view. It’s a plain C# class, in the Models folder: a name, which starts as an empty string, and a number of times, which starts at one. Nothing about the web, and nothing about HTML. That’s what a model should be: just data.

### The view: Views/Hello/Greet.cshtml

{{code 17/MvcBasics/Views/Hello/Greet.cshtml 1-11}}

And here’s its view. It looks like HTML, with a few lines starting with an at sign. The at sign is how Razor, the view language, switches from HTML to C#. Line 1: `@model`, Greeting. This says what type of model this view expects. Now, inside the view, the word Model, with a capital M, means the greeting object that the controller passed in. A view with an `@model` line is called a strongly typed view.

Your editor knows exactly what’s inside Model, and can suggest names and catch spelling mistakes. Lines 2 to 4: a code block, at, curly brackets. The C# inside runs on the server, and produces no HTML. This one sets the page’s title, in something called `ViewData`. We’ll see where that title goes when we look at the layout. Line 6: an h one, with hello, `@Model.Name`, and an exclamation mark. Razor writes the value of `Model.Name` into the HTML, right there. Razor is clever about where the C# ends: the exclamation mark isn’t part of a C# name, so it stays as HTML.

And lines 8 to 11: an ordinary C# for loop, with an at sign in front. It runs `Model.Times` times, and each time, it writes a paragraph. Inside the loop, the paragraph is HTML again, and at i writes the loop’s counter.

### The same view, two different models

{{picture 17-040-0 | The same view, two different models. MvcBasics MvcBasics Home Privacy Home Privacy Hello, Ana! Hello, Ben! Greeting number 1 Greeting number 1 Greeting number 2 Greeting number 3 © 2026 - MvcBasics - Privacy © 2026 - MvcBasics - Privacy /Hello/Greet?name=Ana /Hello/Greet/3?name=Ben}}

Here are two real results. On the left, `/Hello` `/greet`, question mark, `Name=Ana`. The name came from the query string, and there was no id, so the action used one. Hello, Ana, and one greeting. The page also has the MvcBasics menu bar and footer, which came from the layout, not from `Greet.cshtml`. On the right, `/Hello/Greet/3`, question mark, `name=Ben`. This time, the id, three, came from the route, so the loop ran three times.

One view, two models, two different pages. That’s the whole point of a view: it’s a template, and the model fills it in.

## Razor syntax {: data-t="2341" }

### A tour of Razor: Razor.cshtml

{{code 17/MvcBasics/Views/Hello/Razor.cshtml 1-16}}

Now let’s learn Razor properly, with a view I wrote to show its main features in one place. It’s MvcBasics’ Razor view. Its action doesn’t pass a model, so there’s no `@model` line. Lines 1 to 6: a code block, with three variables: a list of drinks, an hour, set to nine, and a comment that a visitor might have typed. It contains a script tag, which is suspicious. Keep an eye on it. Lines 8 and 9: two kinds of comment. At star, and star at, is a Razor comment: the server removes it, and it’s never sent.

The second line is an ordinary HTML comment, which you met in Chapter 11. That one is sent to the browser, and anyone can read it with view source. So never put secrets or private notes in HTML comments. Line 13: two plus three equals, at, then brackets around two plus three. For anything more than a simple name, put the C# in brackets after the at sign, so Razor knows exactly where it ends. Line 14: at drinks `.Count`, a simple expression, so no brackets needed.

{{code 17/MvcBasics/Views/Hello/Razor.cshtml 16-30}}

Lines 16 to 23: an if and else, written exactly as in C#, but starting with an at sign. Only one of the two paragraphs will be sent. Lines 25 to 30: a list, with `@foreach` inside it. One list item for each drink.

{{code 17/MvcBasics/Views/Hello/Razor.cshtml 20-35}}

Line 32 writes the visitor’s comment, with its script tag. Line 34 is an email address. It contains an at sign, but Razor recognises email addresses and leaves them alone. If you ever need an at sign that Razor would misunderstand, write two at signs. And line 35: a link, but with no H ref. Instead, it has three attributes starting with asp dash: `asp-controller`, `asp-action`, and `asp-route` name. These are tag helpers. Let’s see what all of this produced.

### Razor.cshtml in the browser

{{picture 17-044-0 | Razor.cshtml in the browser. e e localhost:5267/Hello/Razor MvcBasics Home Privacy A tour of Razor 2+3=5 There are 3 drinks. Good morning! * Coffee ° Tea « Hot chocolate A visitor wrote: <script>alert(‘hi')</script> Great cake! Email us: hello@sunnycafe.example Greet Ana}}

Here’s the page in Chromium. Two plus `3=5`. There are three drinks. Good morning, because the hour was nine. The three drinks, in a list. And the email address, untouched. Now look at the visitor’s comment. The browser shows the script tag as text: less than, script, greater than, and so on. It did not run it. I checked: no alert box appeared. Let’s look at the HTML the server really sent, to see why.

### The HTML the browser received

{{picture 17-045-0 | The HTML the browser received. Real output - .NET SDK 10.0.114 - the <main> part of curl /Hello/Razor $ curl http://localhost:5267/Hello/Razor <main b-géhc99xztx role='main' class='pb-3'> <!-- An HTML comment: it IS sent to the browser. --> <hi>A tour of Razor</h1> <p>2 + 3 = 5</p> <p>There are 3 drinks.</p> <p>Good morning!</p> <ul> <Li>Coffee</li> <Li>Tea</li> <li>Hot chocolate</li> </ul> <p>A visitor wrote: &Lt;sc…}}

This is the main part of the real response, from curl. All the C# has gone. The browser only ever receives plain HTML. Razor ran on the server, and its output is what you see here. The Razor comment has disappeared completely, but the HTML comment is there, for anyone to read. Two plus three became five. Only the good morning paragraph was sent. And the loop produced three list items. Now the visitor’s comment. Every less than sign became ampersand, l t, semicolon. Every greater than sign became ampersand, gt, semicolon.

And the quote marks became codes too. This is called HTML encoding. Razor does it automatically for every value you write with an at sign. The browser displays these codes as the characters, but never treats them as tags, so the script can’t run. This protects your site from an attack called cross-site scripting, where someone types a script into a form, hoping it will run in other visitors’ browsers. You’ll study it properly in Chapter 27. Razor has a way to switch encoding off, called `Html.Raw`. Avoid it, especially for anything a visitor could have typed.

And finally, the link. The tag helper turned `asp-controller` hello, `asp-action` greet, and `asp-route` name Ana into a real H ref: `/Hello` `/greet`, question mark, `Name=Ana`. The routing system wrote the address for us.

### Razor in one table

{{picture 17-046-0 | Razor in one table. @Model.Name write a value (HTML-encoded) @(2 + 3) write the result of a longer expression @( var x = 1; ) run C#, write nothing @if (...) ( ... ) @foreach (...) (...) C# decisions and loops around HTML @model Greeting this view's model type @* note *@ a comment that is never sent @@ areal @ sign}}

Here’s Razor in one table. You’ll come back to it often while you practise. At, followed by a name: write that value into the HTML, encoded. At with brackets: write the result of a longer expression. At with curly brackets: a code block, which runs C# but writes nothing. `@if`, `@foreach`, and the other C# statements: decisions and loops, with HTML inside them. `@model`: the type of this view’s model. At star: a Razor comment, never sent. And two at signs: a real at sign, in the rare cases where Razor would misunderstand one.

### Where should the C# go?

{{picture 17-047-0 | Where should the C# go?. Controller Model or service View deciding: which data, rules about the data, like only what's needed to which view, not found or IsOverdue, or how tasks display: loops, ifs, redirect. are sorted. formatting.}}

Razor lets you write almost any C# inside a view. That’s powerful, and a little dangerous. So, where should each kind of code go? The controller decides: which data to get, which view to show, or whether to answer not found, or redirect. Rules about the data belong in the model, or in a service. In TaskFlow, the rule for overdue lives in the task item class, and the sort order lives in the repository.

Then every page uses the same rule. If the overdue rule were written in three different views, sooner or later one would be different from the others. And the view should only contain what it needs to display things: loops, simple ifs, and formatting, like turning a date into Thu five Nov. A good test: if you could explain a line of a view as a business rule, like a task is late when, it probably belongs in the model. Keeping views simple makes them easy to redesign, and keeps the rules in one place, where Chapter 28’s tests can check them.

## Tag helpers {: data-t="2761" }

### Tag helpers: let ASP.NET Core write the addresses

{{picture 17-048-0 | Tag helpers: let ASP.NET Core write the addresses. <a asp-controller='Home' asp-action='Index'> <a href='/'> <a asp-controller='Tasks' asp-action='Index'> <a href='/Tasks'> <a asp-action='Details' asp-route-id='2'> <a href='/Tasks/Details/2'> <a asp-action='Greet' asp-route-name='Ana'> <a href='/Hello/Greet?name=Ana'> <form asp-action='Create' method='post'> <form action='/Tasks/Create'> + a hidden token}}

Tag helpers are attributes, starting with asp dash, that ASP.NET Core turns into ordinary HTML on the server. They’re switched on by one line in a file called view imports, which we’ll look at shortly. Every example on the right is real output from this chapter’s apps. `asp-controller` Home, `asp-action` Index, became H ref equals slash. The routing system knows that Home and Index are the defaults, so it writes the shortest address. Tasks and Index became `/Tasks`.

If you leave out `asp-controller`, the current controller is used. Asp route dash id equals two fills in the route’s id, so you get `/Tasks/Details/2`. But `asp-route` `-name` isn’t part of the route pattern, so it becomes a query string: question mark, `Name=Ana`. And a form with `asp-action` gets its action attribute filled in, plus a hidden security value, which you’ll meet when we build the add-task form. Why not just type the addresses yourself? Because if you ever change the routes, every tag helper link updates automatically, while hand-typed links would silently break. Tag helpers also make spelling mistakes less likely. In the views you write, use tag helpers for links to your own pages.

## Views {: data-t="2862" }

### A mistake on purpose: the missing view

{{picture 17-049-0 | A mistake on purpose: the missing view. e e An unhandled exception occurred while processing the request. InvalidOperationException: The view ‘Missing’ was not found. The following locations were searched /Views/Hello/Missing.cshtml /Views/Shared/Missing.cshtm Microsoft.AspNetCore.Mvc.ViewEngines. ViewEngineResult.EnsureSuccessful(IEnumerable<string> originalLocations) Stack Query Cookies Headers Routing InvalidOpera…}}

Now, the mistake I made on purpose. The Missing action returns View, but I never created a view file called Missing. Here’s what really happened when I opened `/Hello/Missing`. This is the developer exception page, from Chapter 16. It’s shown because the app runs in Development. The heading says: an unhandled exception occurred while processing the request. Then the most useful line: InvalidOperationException. The view Missing was not found. The following locations were searched: `/Views/Hello/Missing.cshtml`, and `/Views/Shared/Missing.cshtml`. These are exactly the two places from the diagram earlier.

This error message is a gift. It tells you exactly which files it looked for. So when you see it, compare those paths with your real files, letter by letter. Common causes: the view is in the wrong folder, the file name doesn’t match the action’s name, or you misspelled the folder, like Task instead of Tasks. And curl showed that the status code was 500, internal server error, because the server couldn’t finish the request.
