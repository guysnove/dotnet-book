---
chapter: 20
lesson: 1
---

# Partial views

## Why this matters {: data-t="168" }

### How different are the add and edit forms?

{{picture 20-003-0 | How different are the add and edit forms? Real output - diff, comparing the two forms from Chapter 19; $ diff <(the form in Create.cshtml) <(the form in Edit.cshtml); <form asp-action="Create" method="post" class="task-form" novalidate>; <form asp-action="Edit" asp-route-id="@id" method="post" class="task-form" novalidate>; 26 27; <button type="submit" class="btn btn-primary">Add task</button>; <a asp-action="Index" class="btn btn-link">Cancel</a>; <button type="submit" class="btn btn-primary">Save</button> … The picture shows more.}}

Let’s measure the problem, instead of guessing. I used a tool called diff, which compares two pieces of text, and shows only the lines that differ. I compared the form in `Create.cshtml` with the form in `Edit.cshtml`, from the end of Chapter 19. Here’s its real output. Only three places differ. Line 1: the form’s opening tag, Create or Edit. And lines 26 and 27: the button’s text, and where cancel goes. Everything in between, 24 lines with every field, its label, and its message, is identical in both files. 24 identical lines might not sound like much.

But imagine adding a new field, like a project, to tasks. You’d have to add it in two places, and if you forgot one, the edit page would quietly lose that field. This is the problem we’ll solve first.

### Four ways to reuse a piece of the interface

{{picture 20-004-0 | Four ways to reuse a piece of the interface. Tool What it is; Layout the frame around every page (Chapter 17); a piece of Razor, given a model, placed in; Partial view another view; a C# class that turns a custom tag into; Tag helper HTML; a piece of page with its own C# logic and; View component services; In TaskFlow; _Layout.cshtml; _TaskFields, _StatusBadge; <priority value="High"; the overdue count in the menu}}

ASP.NET Core gives you four main tools for reuse. You already know the first. The layout: the frame around every page, from Chapter 17. A partial view: a piece of Razor markup, in its own file, given a model, and placed inside other views. TaskFlow will get two: the shared form fields, and a status badge. A tag helper: you’ve used many, like `asp-for`. Now you’ll write your own: a C# class that turns a custom tag, like priority `value="High"`, into HTML.

And a view component: a piece of a page with its own C# logic, which can use services, like the task repository. TaskFlow’s menu will show how many tasks are overdue, on every page. Let’s take them one at a time.

### Look at any real website: it’s made of repeated pieces

{{picture 20-005-0 | Look at any real website: it’s made of repeated pieces. The same frame on every page; logo, menu, footer > a layout; A small element used everywhere; a price, a status label, a safe external link > helper; The same chunk of markup in several pages; an address form, a product card > a partial view A widget that finds its own data; basket count, 'recently viewed', unread messages > a view component}}

Here’s a way to see these four tools in any website you use. Open a shop website, and look at it as a set of pieces. The frame: the logo, the menu, the footer. The same on every page. That’s what a layout is for. Chunks of markup that appear on several pages: an address form at checkout and in your account settings, or a product card in search results and on the home page. Those are partial views. Small elements used everywhere: every price formatted the same way, every status shown with the same label, every link to another website opening safely in a new tab. Those are tag helpers.

And widgets that find their own data, wherever they’re placed: the number of items in your basket, a list of recently viewed products, a count of unread messages. Those are view components. By the end of this chapter, you’ll have built at least one of each.

## Partial views {: data-t="368" }

{{picture 20-006-0 | Partial views. A piece of Razor in its own file, placed into other views; Name it with an underscore, give it a model, and place it with <partial name="..." model="..."}}

First, partial views. A partial view is an ordinary Razor file, but it isn’t a page on its own. It’s a piece, meant to be placed inside other views. By convention, its name starts with an underscore, like `_Layout`, so you can tell at a glance that it isn’t a page. It can have its own `@model` line. And you place it with the partial tag helper: partial, name equals, the file’s name, and model equals, the data to give it.

### Views/Tasks/_TaskFields.cshtml

{{code 20/TaskFlow/Views/Tasks/_TaskFields.cshtml 1-16}}

Here’s TaskFlow’s first partial view, `_TaskFields`, in the `Views/Tasks` folder. Line 1: `@model`, `TaskInput`, the same model as both forms. Line 2: a Razor comment saying what it’s for, and how to use it. Partial views are used from other files, so a comment like this saves the next person from searching.

{{code 20/TaskFlow/Views/Tasks/_TaskFields.cshtml 4-27}}

And the rest is exactly the four field blocks that were copied in both forms: title, priority, due date, and notes. I cut them from Create, and pasted them here, without changing a single character. No form tag, no buttons: those differ between the two pages, so they stay in each page.

### Create.cshtml, now

{{code 20/TaskFlow/Views/Tasks/Create.cshtml 3-18}}

And here’s `Create.cshtml` now. Look at line 11: one line, partial, `name="_TaskFields"`, `model="Model"`. That’s where the 24 lines used to be. The form tag, the button, and the cancel link stay here, because they’re what makes this page different from the edit page. `Edit.cshtml` got exactly the same change. Now a new field is added in one place, and both forms get it.

### Edit.cshtml, now

{{code 20/TaskFlow/Views/Tasks/Edit.cshtml 1-15}}

And `Edit.cshtml`. Line 12: the very same partial tag. Above it, the things that belong only to editing: line 3 reads the task’s id from `ViewData`, and line 11 posts the form back to that task’s address.

{{code 20/TaskFlow/Views/Tasks/Edit.cshtml 4-19}}

Lines 17 to 19: the Scripts section with the validation scripts, as in Chapter 19. Those stayed in the page, because a partial can’t add to a layout’s section. That’s a real limitation: put section blocks in pages, not in partials. Counting lines: `Create.cshtml` went from 41 lines to 18, and `Edit.cshtml` from 42 to 19. The partial itself has 27. The total is smaller, but that isn’t the point. The point is that each field now exists exactly once.

### The edit page, through the partial

{{picture 20-012-0 | The edit page, through the partial. Screenshot. Chromium - TaskFlow /tasks/2/edit; TaskFlow Home My tasks About task; Edit task; Title; Call supplier Priority; High Due date (optional); 11/08/2026 6; Notes (optional)}}

And the edit page in Chromium, for call supplier. The title, the priority, high, the due date, and the notes are all filled in from the task, through the partial, exactly as before. The partial doesn’t care whether it’s inside an add form or an edit form: it just draws fields for the model it’s given.

### Did the HTML change?

{{picture 20-013-0 | Did the HTML change? Real comparison GET /tasks/new, Chapter 19 vs Chapter 20, ignoring indentation; $ # every Line that differs (+ new, - old); +<a class="navbar-text small text-danger fw-semibold" href="/tasks?show=open&amp;sort=due">1 overdue task</a>; -<a href="/Home/Privacy">Privacy</a> - Chapter 19; +<a href="/Home/Privacy">Privacy</a> - Chapter 20}}

A refactoring like this, changing how code is organised without changing what it does, should produce the same result. So I checked. I compared the HTML of `/tasks/new`, as curl received it in Chapter 19 with the HTML now, ignoring indentation. Here are all the lines that differ. Only three. A new link in the menu, one overdue task, which you’ll build later in this chapter. And the footer, which now says Chapter 20. The form itself, every label, input, rule and message, is exactly the same. That’s how you know a refactoring is safe: compare the output before and after.

### Validation still works through the partial

{{picture 20-014-0 | Validation still works through the partial. Screenshot. localhost:51; Chromium, JavaScript off title; TaskFlow Home My tasks About task; Add a task; needs 3 to 80 characters. Title; A title needs 3 to 80 characters. Priority; Medium Due date (optional); mm/dd/yyyy; Notes (optional)}}

And a functional check. With JavaScript off, I sent a title of two letters. The server’s message appeared in the summary, and under the field, with the red border. Validation messages work inside a partial, because the partial receives the same model, and the same model state, as the page.

### Where ASP.NET Core looks for a partial

{{picture 20-015-0 | Where ASP.NET Core looks for a partial. Order Location For; 1 Views/<the current controller>/_TaskFields.cshtml pieces used by one controller; 2 Views/Shared/_TaskFields.cshtml pieces used everywhere; or a full path: <partial name="~/Views/Tasks/_TaskFields.cshtml"}}

Where does ASP.NET Core look for a partial named `_TaskFields`? The same way it looks for views, in Chapter 17. First, in the current controller’s folder. The tasks controller’s views look in `Views/Tasks`. That’s right for `_TaskFields`, which only the tasks pages use. Then in `Views/Shared`, for pieces used by many controllers. The status badge, coming next, goes there. Or you can give a full path, starting with a tilde. If a partial isn’t found, you get an error listing the places it searched, just like a missing view.

### When a partial isn’t found

{{picture 20-016-0 | When a partial isn’t found. Screenshot. Chromium - UiLab /lab/missing-partial (Development); An unhandled exception occurred while processing the request. InvalidOperationException: The partial view '_TaskFeilds' was not found. The following locations were searched: /Views/Shared/_TaskFeilds.cshtml; Microsoft.AspNetCore.Mvc.TagHelpers.PartialTagHelper.ProcessAsync(TagHelperContext context, TagHelperOutput output); Query Cookies Headers Routing; InvalidOperationException: The partial view '_TaskFeilds' was not found. … The picture shows more.}}

To try out the rest of this chapter’s ideas without touching TaskFlow, I built a small playground project called UI Lab. It’s in your code folder. Its first page has a mistake on purpose: a partial tag that asks for `_TaskFeilds`, with the E and the I swapped. A very ordinary typo. The project built without any error, because the partial’s name is just a piece of text.

The compiler can’t know whether a file with that name exists. The mistake only shows up when the page is requested, and then the whole page fails, with status 500. Read the message: the partial view `_TaskFeilds` was not found. The following locations were searched: `Views/Lab`, then `Views/Shared`. Exactly the search order from the table you just saw. So when you get this error, compare the paths in the message with your real file names, letter by letter. The difference is usually a typo, or a file in the wrong folder.

## Partials with a prefix {: data-t="788" }

### One partial, used twice on the same page

{{picture 20-017-0 | One partial, used twice on the same page. A delivery form with a home address work address; Same fields twice, but each set must send different names, or the server can't tell them apart.}}

Here’s a problem that partials solve, with one extra attribute. Imagine an order form with two addresses: home, and work. Each address has the same fields: street and town. Clearly, one partial should draw those fields. But there’s a catch. If both copies of the partial wrote inputs called Street and Town, the browser would send two values called Street, and model binding couldn’t know which was home and which was work. Each set needs its own prefix: `Home.Street`, and `Work.Street`. Let’s see how.

### The model: Models/LabModels.cs

{{code 20/UiLab/Models/LabModels.cs 1-15}}

First, the model. Lines 3 to 7: an address, with a street and a town. Both are nullable strings, because this little example has no validation rules. Lines 9 to 15: a delivery, with a name, and two addresses, home and work. Each starts as a new, empty address, thanks to `= new()`, so the views never meet a null address.

### Views/Lab/_AddressFields.cshtml

{{code 20/UiLab/Views/Lab/_AddressFields.cshtml 1-9}}

The partial, `_AddressFields`. Line 1: `@model` Address. It knows nothing about deliveries, or about home and work. It just draws a label and an input for the street, and for the town, with `asp-for`, exactly as you learned in Chapter 19.

### Views/Lab/Addresses.cshtml

{{code 20/UiLab/Views/Lab/Addresses.cshtml 1-14}}

And the page. Line 1: `@model` Delivery. Then two field sets, each with a legend, Home and Work. Field set and legend are the proper HTML way to group related fields, and screen readers announce the legend with each field inside. Look at lines 7 and 11. Instead of model equals, they say `for="Home"`, and `for="Work"`. For works like `asp-for`: it names a property of the page’s model. The partial receives that property, the home address or the work address, as its model. And it also receives a prefix: Home, or Work, which `asp-for` adds to every field name inside.

### The field names the browser received

{{picture 20-021-0 | The field names the browser received. Real output - .NET SDK 10.0.114 - from curl /lab/addresses (UiLab), the four inputs; $ # the inputs, as received; <input class="form-control" type="text" id="Home_Street" name="Home.Street" value="">; <input class="form-control" type="text" id="Home_Town" name="Home. Town" value="">; <input class="form-control" type="text" id="Work_Street" name="Work.Street" value="">; <input class="form-control" type="text" id="Work_Town" value="">}}

Here are the four inputs, as curl received them. The first two: id `Home_Street`, name `Home.Street`, and `Home.Town`. The last two: `Work.Street` and `Work.Town`. The same partial, but the names are different, because of the prefix. Notice the ids too: `Home_Street`, with an underscore, because a dot in an id would be awkward for CSS and JavaScript. And the labels’ for attributes matched those ids, so clicking the label Street under Work puts the cursor in the right box.

If you’d used `model="Model.Home"` instead of `for`, the names would have been plain Street and Town, twice. That’s the difference between model and for.

### Does model binding understand the names?

{{picture 20-022-0 | Does model binding understand the names? Screenshot. Real result - Chromium filled the form and submitted it (UiLab); $ # Home: 1 Sea Road, Brighton - Work: 5 Mill Lane, Hove; Home: 1 Sea Road, Brighton; Work: 5 Mill Lane, Hove}}

And the test that matters: I filled the form in Chromium, with one sea road, Brighton, for home, and five mill lane, Hove, for work, and submitted it. The post action simply writes back what it received. Here’s the real result. Every value arrived in the right place. Model binding read `Home.Street`, found the delivery’s home property, and set its street, exactly like the nested order example in Chapter 19. So the rule is: when a partial draws form fields for a part of the page’s model, use for, not model, and the names will bind back correctly.

### model=“...” or for=“...”?

{{picture 20-023-0 | model=“...” or for=“...”? The partial's model; Field names inside; Binds back to Delivery? Use it for; model="Model.Home" for="Home"; the home address the home address Street, Town Home.Street, no: the names don't say 'Home' yes; showing data, like a badge form fields for part of the model}}

Here’s the difference in a table, because it confuses many people. Both give the partial the same model: the home address. But only for adds the prefix, so the field names become `Home.Street`, instead of plain Street. Which means only for produces names that bind back to the delivery’s home address. So use model for partials that only show data, like TaskFlow’s status badge. And use for when a partial draws inputs for one part of a bigger model. TaskFlow’s task fields partial used `model="Model"`, which is fine, because it draws fields for the whole model, with no prefix needed.

### Quick check: predict the name

{{picture 20-024-0 | Quick check: predict the name. Address gets a new property, Postcode. With for="Work", what is its input's name? Answer: Work.Postcode, with the id Work_Postcode.}}

A quick check, to make sure the idea of prefixes has landed. Suppose you add a property called Postcode to the address class, and a label and input for it in the partial. In the work address, with `for="Work"`, what will the input’s name be?

<details class="answer" markdown="1"><summary>Show the answer</summary>

`Work.Postcode`, and its id will be `Work_Postcode`. You didn’t have to change the page at all: the partial gets the new field, both addresses show it, and model binding fills it in.

</details>
