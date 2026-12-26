---
chapter: 20
lesson: 4
---

# View components

{{picture 20-069-0 | View components. A piece of the page that can think for itself; lts own C# class, its own services through dependency injection, and its own small view.}}

Now, view components. Imagine you want TaskFlow’s menu to show how many tasks are overdue, on every page. The menu is in the layout. But the layout has no model of its own, and the home page, the About page, and the error page don’t have any tasks. Where would the number come from? A partial can’t help: it only shows the data it’s given. A view component can. It’s like a tiny controller and view, for one piece of a page.

It has its own C# class, which can ask for services, like the task repository, through dependency injection, and do its own work. Then it renders its own small view, wherever you place it.

### ViewComponents/OverdueSummaryViewComponent.cs

{{code 20/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 7-22}}

Here’s TaskFlow’s view component, in a new folder called `ViewComponents`. Line 7: public class, `OverdueSummaryViewComponent`, inheriting from `ViewComponent`. As with controllers and tag helpers, the name matters: without the words `ViewComponent`, it’s called overdue summary. Lines 9 to 14: a constructor that asks for the task repository, exactly like the tasks controller. Dependency injection passes in the same singleton. Lines 16 to 21: Invoke, which runs each time the component is placed on a page. It counts the overdue tasks, and returns View, with the count as the model. The comment says where that view lives.

### Its view: Components/OverdueSummary/Default.cshtml

{{code 20/TaskFlow/Views/Shared/Components/OverdueSummary/Default.cshtml 1-10}}

The view component’s view lives in a special place: `Views/Shared` `/Components`, then a folder named after the component, overdue summary, and a file called `Default.cshtml`. That’s where View, with no name, looks. Line 1: `@model`, int: just the count. If it’s zero, a short green message: no overdue tasks. Otherwise, a red link, with the count, and task or tasks, to the list, showing the tasks still to do, sorted by due date. One overdue task, or two overdue tasks: small details like that make an app feel careful.

### Placing it in the layout

{{picture 20-072-0 | Placing it in the layout. Text in a terminal window. The text of the lesson describes it.}}

And it’s placed in the layout, on line 36, right after the menu’s list of links: vc, colon, overdue summary. Vc stands for view component, and the name is written in small letters with dashes. This is a tag helper too, which is why it also depends on the add tag helper line for TaskFlow, as you just saw. There’s an older way to write the same thing, which you’ll see in tutorials: at await `component.InvokeAsync`, with the name in quotes. Both work. The tag helper form is easier to read, and your editor can check its name.

### The same component, two different moments

{{picture 20-073-0 | The same component, two different moments. Screenshot. Real screenshots - Chromium - TaskFlow; TaskFlow Home My tasks About task TaskFlow Home About No overdue tasks; My tasks About TaskFlow; 4 of 4 tasks; TaskFlow is the project we build together in this course. Show: all still Sort by: due date priority - title So far it is an ASP.NET Core MVC application that lists, shows and adds tasks. The tasks live in the server's memory, so they disappear when the app stops. Task Priority Due New here? Add your first task. … The picture shows more.}}

Here it is working. On the left, the task list, with 1 overdue task in the menu. Then I clicked Done on write report. The menu immediately said no overdue tasks. And on the right, I opened the About page, which has nothing to do with tasks. The menu there says no overdue tasks too, in green. The about view didn’t change at all: the component did its own work, on every page.

## View components, further {: data-t="3150" }

### View components with parameters

{{picture 20-074-0 | View components with parameters. <vc:weather town="Brighton"></vc:weather>; Invoke(string town): each attribute becomes an argument.}}

TaskFlow’s view component takes no parameters. Many do. In UI Lab, a weather component shows a line about one town, and the page chooses the town with an attribute. The rule is simple: each parameter of Invoke becomes an attribute of the vc tag, with the same name, in small letters with dashes.

### ViewComponents/WeatherViewComponent.cs

{{code 20/UiLab/ViewComponents/WeatherViewComponent.cs 6-21}}

Line 8: Invoke, with a string parameter called town. Lines 10 to 12, honestly: the weather is made up. It’s chosen from a list, using the length of the town’s name. A real app would ask a weather service, which would be passed in through the constructor, like TaskFlow’s repository. For this lab, the point is the parameter, not the weather. Line 13: return View, with a tuple, a pair of values, town and sky, as the model.

Lines 17 to 21: a second component, called forgotten, which I left without a view on purpose. You’ll see it fail in a moment.

### Views/Home/Index.cshtml

{{code 20/UiLab/Views/Home/Index.cshtml 1-13}}

On the home page, lines 11 and 12: `vc:weather`, `town="Brighton"`, and again with `town="Leeds"`. Two separate calls to Invoke, with two different arguments.

### Two towns, one component

{{picture 20-077-0 | Two towns, one component. Screenshot. localhost:5293/ Chromium - UiLab; UiLab Home Privacy; Welcome; Learn about building Web apps with ASP.NET Core. In Brighton today: rainy. In Leeds today: rainy. 2026 - UiLab - Privacy}}

Here’s the result: in Brighton today, rainy. In Leeds today, rainy. Both rainy, because both names happen to give the same position in the list. Made-up data can surprise you too. The lines are in italics and blue, from a CSS file next to the component’s view: `Default.cshtml.css`. CSS isolation, from Chapter 17, works for view components’ views too. The HTML got its own b dash attribute, as you’ll see next, so those styles only touch this component.

### Without a view component: the ViewBag trap

{{picture 20-078-0 | Without a view component: the ViewBag trap. The trap; Every action sets ViewBag.OverdueCount = So the layout can show it. Forget one action, and that page shows nothing, or; crashes. The view component way; The layout asks the component; the component asks the repository. No action has to remember anything.}}

Here’s why view components exist, by showing what people do without them. It’s a pattern you’ll meet in older projects. The trap: every controller action puts the overdue count into view bag, so the layout can display it. Home, About, the task list, the details page, each action needs the same line. Add a new page, forget that line, and the menu is empty on that page, or worse, it crashes. With a view component, the layout asks the component, and the component asks the repository. No action has to remember anything, and a new page gets the count automatically. When you notice the same line being copied into many actions, just to feed the layout, think of a view component.

### A view component on its own, from a controller

{{picture 20-079-0 | A view component on its own, from a controller. UiLab/Controllers/LabController.cs; // A view component's HTML on its own: for JavaScript to fetch. [HttpGet("weather")]}}

A view component can also be returned directly by a controller action. Line 35: return View Component, weather, with an anonymous object holding the town. The response is just the component’s HTML, with no layout around it. Why would you want that? So JavaScript on a page can fetch a fresh copy of one piece, and replace it, without reloading the whole page. The same component draws the piece the first time, and every time after. Here’s what that address returns.

### GET /lab/weather: just the fragment

{{picture 20-080-0 | GET /lab/weather: just the fragment. Real output - .NET SDK 10.0.114 curl /lab/weather (UiLab); $ curl -s Localhost:5293/Lab/weather; <p b-moolybx25x class="weather">In Brighton today: rainy.</p>}}

Status 200 OK, and one single line of HTML: a paragraph, with the CSS isolation attribute, and class weather. No doctype, no head, no menu. Fetching and swapping pieces of a page with JavaScript is beyond this chapter, but now you know the server side of it.

### A view component without its view

{{picture 20-081-0 | A view component without its view. Screenshot. Chromium UiLab /lab/missing-component-view (Development); An unhandled exception occurred while processing the request. InvalidOperationException: The view 'Components/Forgotten/Default' was not found. The following locations were searched: /Views/Shared/Components/Forgotten/Default.cshtm; Query Cookies Headers Routing; InvalidOperationException: The view 'Components/Forgotten/Default' was not found. … The picture shows more.}}

Finally, the forgotten component, placed on a page with `vc:forgotten`. Its class exists, so the tag helper matched, and the project built. But it has no Default view. Status 500. The message: the view `Components/Forgotten/Default` was not found. The following locations were searched: `Views/Lab/Components/Forgotten`, and `Views/Shared` `/Components/Forgotten`. So view components’ views are looked for in the current controller’s folder first, then in Shared, inside Components, inside a folder named after the component. Create the file in one of those places, and it works.

## View components {: data-t="3455" }

### Partial view, tag helper or view component?

{{picture 20-082-0 | Partial view, tag helper or view component? Written in; Gets its data; Good for; In TaskFlow; Partial view; Razor (.cshtml); from the page (model); chunks of markup; _TaskFields, _StatusBadge; Tag helper; C# only; from attributes; small, repeated elements; <priority>; View component; C# + a Razor view; itself, via services; independent widgets; the overdue summary}}

So which tool should you use? Here’s a simple guide. A partial view is written in Razor. A tag helper is pure C#. A view component is both: a C# class, and a Razor view. The biggest difference is where the data comes from. A partial only shows the model the page gives it. A tag helper gets its data from attributes. A view component fetches its own data, with services. So: partials for chunks of markup, like form fields. Tag helpers for small elements repeated everywhere, like labels and badges. View components for independent widgets that need their own data, like a menu count, a shopping basket, or a list of recent items.

## View components, further {: data-t="3509" }

### When not to make something reusable

{{picture 20-083-0 | When not to make something reusable. Twice, and changing together; Used once Similar, not the same; If every use needs a different option, the 'shared' piece fills with ifs. Keep two simple copies. This is the moment to share: like the add and edit form fields. Leave it in the page. A partial with one user is just one more file to open.}}

One word of balance, before you turn every three lines into a partial. Reuse has a cost: the reader has to open another file to see the whole page. If something is used once, leave it in the page. If two pieces look similar, but each use needs something different, a shared piece quickly fills up with if statements and settings, and becomes harder to understand than two simple copies. The right moment is when the same piece appears in two or more places, and must change together, like TaskFlow’s form fields, where forgetting one copy would be a bug.

A common rule of thumb: write it once, copy it a second time if you must, and share it when it appears the third time, or as soon as a missed copy would cause a bug.

## View components {: data-t="3567" }

### How one TaskFlow page is put together

{{picture 20-084-0 | How one TaskFlow page is put together. TasksController.Index Index.cshtml _Layout.cshtml; gets the tasks, returns the page: a table of tasks menu and footer around it; <partial> __StatusBadge <priority> tag helper <vc:overdue-summary>; once per row, model = task once per row, value = in the layout: asks the repository itself}}

Let’s put the pieces together, and follow one request for `/tasks`. The tasks controller’s Index action gets the tasks, and returns the Index view, with the list as its model. The Index view draws the table. For each row, it places the status badge partial, giving it that row’s task. And the priority tag helper, which turns each priority element into a coloured span. Then the layout wraps the page, with the menu and footer.

And inside the layout, the view component runs, asks the repository for the overdue count by itself, and draws its link. The controller only ever dealt with the list. Every other piece took care of itself.

### Which tool? Five situations (pause and decide)

{{picture 20-085-0 | Which tool? Five situations (pause and decide). 1. A 'last updated' line on several pages, given a date by each page; a partial (or a display template for the date); 2. Every <img> with an 'avatar' attribute should get round corners and a size; a tag helper on img, with; 3. The menu shows the number of unread messages, from a service; a view component; 4. The same header, menu and footer on every page; the layout; 5. form on the blog post page only; nothing: leave it in the page}}

Let’s practise choosing. For each situation, pause, and decide which tool you’d use. Then listen to my answer. One: a last updated line on several pages, where each page gives the date. The data comes from the page, so a partial. Or, if it’s only about formatting the date, a display template. Two: every image with an avatar attribute should get round corners and a fixed size. That’s changing an existing element, so a tag helper targeting img, with the `HtmlTargetElement` attribute. Three: the menu shows the number of unread messages, which comes from a service.

The page doesn’t have that data, so a view component. Four: the same header, menu and footer on every page. The layout, which you already have. And five: a comment form, used only on the blog post page. Nothing at all. It’s used once, so it stays in the page. If you got that one right, you’ve understood the most important rule of reuse.

## Guided exercise 2 {: data-t="3698" }

### Guided exercise 2: a badge, a label and a widget

{{picture 20-086-0 | Guided exercise 2: a badge, a label and a widget. _StatusBadge, the <priority> tag helper, and the overdue summary; Then test: the list, a details page, marking a task done, the About page, and removing the @addTagHelper line once.}}

Guided exercise two. Create the status badge partial in `Views/Shared`, and use it in the list and on the details page. Write the priority tag helper, register it in view imports, and add the CSS. Then build the overdue summary view component, its Default view, and place it in the layout. Test: the list shows labels and badges. A details page shows its status. Mark the overdue task done, and watch the menu change, on every page.

And try the experiment: remove the `addTagHelper` line for TaskFlow, view the source, and find your own tags, untouched. Then put it back.

### Where TaskFlow stands now

{{picture 20-087-0 | Where TaskFlow stands now. Add and edit forms share one partial: _TaskFields; List and details share one badge: _StatusBadge; Every priority is drawn by <priority>; Every page's menu shows the overdue count, by itself; Same HTML for the forms as in Chapter 19 (checked); Still to do: phones, and the case study}}

Let’s pause, and take stock of where TaskFlow stands. The add and edit forms share one set of fields. The list and the details page share one status badge. Every priority is drawn by one tag helper, so every label looks the same. And every page’s menu shows the number of overdue tasks, without any controller having to supply it. And we checked that the forms’ HTML didn’t change, so nothing broke along the way. Two things remain: making the list readable on phones, and a case study about the most common mistake with partials. Phones first.
