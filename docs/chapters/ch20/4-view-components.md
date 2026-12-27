---
chapter: 20
lesson: 4
---

# View components

> **A piece of the page that can think for itself**
>
> Its own C# class, its own services through dependency injection, and its own small view.

Now, view components. Imagine you want TaskFlow’s menu to show how many tasks are overdue, on every page. The menu is in the layout. But the layout has no model of its own, and the home page, the About page, and the error page don’t have any tasks. Where would the number come from? A partial can’t help: it only shows the data it’s given. A view component can. It’s like a tiny controller and view, for one piece of a page.

It has its own C# class, which can ask for services, like the task repository, through dependency injection, and do its own work. Then it renders its own small view, wherever you place it.

### ViewComponents/OverdueSummaryViewComponent.cs

{{code 20/TaskFlow/ViewComponents/OverdueSummaryViewComponent.cs 7-22}}

Here’s TaskFlow’s view component, in a new folder called `ViewComponents`. Line 7: a public class, `OverdueSummaryViewComponent`, inheriting from `ViewComponent`. As with controllers and tag helpers, the name matters: without the words `ViewComponent`, it’s called `OverdueSummary`. Lines 9 to 14: a constructor that asks for the task repository, exactly like the tasks controller. Dependency injection passes in the same singleton. Lines 16 to 21: `Invoke`, which runs each time the component is placed on a page. It counts the overdue tasks, and returns `View`, with the count as the model. The comment says where that view lives.

### Its view: Components/OverdueSummary/Default.cshtml

{{code 20/TaskFlow/Views/Shared/Components/OverdueSummary/Default.cshtml 1-10}}

The view component’s view lives in a special place: `Views/Shared/Components`, then a folder named after the component, `OverdueSummary`, and a file called `Default.cshtml`. That’s where `View`, with no name, looks. Line 1: `@model int`: just the count. If it’s zero, a short green message: no overdue tasks. Otherwise, a red link, with the count, and task or tasks, to the list, showing the tasks still to do, sorted by due date. One overdue task, or two overdue tasks: small details like that make an app feel careful.

### Placing it in the layout

{{code 20/TaskFlow/Views/Shared/_Layout.cshtml 35-37}}

And it’s placed in the layout, on line 36, right after the menu’s list of links: `<vc:overdue-summary />`. The letters `vc` stand for view component, and the name is written in small letters with dashes. This is a tag helper too, which is why it also depends on the `@addTagHelper` line for TaskFlow, as you just saw. There’s an older way to write the same thing, which you’ll see in tutorials: `@await Component.InvokeAsync`, with the name in quotes. Both work. The tag helper form is easier to read, and your editor can check its name.

### The same component, two different moments

{{picture 20-073-0 | Two screenshots. Before: My tasks, with the red link “1 overdue task” in the menu. After Done, on the page About TaskFlow: “No overdue tasks” in green.}}

Here it is working. On the left, the task list, with 1 overdue task in the menu. Then I clicked Done on “Write report”. The menu immediately said that there were no overdue tasks. And on the right, I opened the About page, which has nothing to do with tasks. The menu there says no overdue tasks too, in green. The about view didn’t change at all: the component did its own work, on every page.

## View components, further {: data-t="3150" }

### View components with parameters

> **`<vc:weather town="Brighton"></vc:weather>`**
>
> `Invoke(string town)`: each attribute becomes an argument.

TaskFlow’s view component takes no parameters. Many do. In `UiLab`, a weather component shows a line about one town, and the page chooses the town with an attribute. The rule is simple: each parameter of `Invoke` becomes an attribute of the `vc` tag, with the same name, in small letters with dashes.

### ViewComponents/WeatherViewComponent.cs

{{code 20/UiLab/ViewComponents/WeatherViewComponent.cs 6-21}}

Line 8: `Invoke`, with a string parameter called `town`. Lines 10 to 12, honestly: the weather is made up. It’s chosen from a list, using the length of the town’s name. A real app would ask a weather service, which would be passed in through the constructor, like TaskFlow’s repository. For this lab, the point is the parameter, not the weather. Line 13: return `View`, with a tuple, a pair of values, `town` and `sky`, as the model.

Lines 17 to 21: a second component, called `Forgotten`, which I left without a view on purpose. You’ll see it fail in a moment.

### Views/Home/Index.cshtml

{{code 20/UiLab/Views/Home/Index.cshtml 1-13}}

On the home page, lines 11 and 12: `vc:weather`, `town="Brighton"`, and again with `town="Leeds"`. Two separate calls to `Invoke`, with two different arguments.

### Two towns, one component

{{picture 20-077-0 | Screenshot of UiLab’s home page, with two lines from the same component: “In Brighton today: rainy.” and “In Leeds today: rainy.”}}

Here’s the result: in Brighton today, rainy. In Leeds today, rainy. Both rainy, because both names happen to give the same position in the list. Made-up data can surprise you too. The lines are in italics and blue, from a CSS file next to the component’s view: `Default.cshtml.css`. CSS isolation, from Chapter 17, works for view components’ views too. The HTML got its own `b-` attribute, as you’ll see next, so those styles only touch this component.

### Without a view component: the ViewBag trap

| The trap | The view component way |
| --- | --- |
| Every action sets `ViewBag.OverdueCount = …`, so the layout can show it. | The layout asks the component; the component asks the repository. |
| Forget one action, and that page shows nothing, or crashes. | No action has to remember anything. |

Here’s why view components exist, by showing what people do without them. It’s a pattern you’ll meet in older projects. The trap: every controller action puts the overdue count into `ViewBag`, so the layout can display it. Home, About, the task list, the details page, each action needs the same line. Add a new page, forget that line, and the menu is empty on that page, or worse, it crashes. With a view component, the layout asks the component, and the component asks the repository. No action has to remember anything, and a new page gets the count automatically. When you notice the same line being copied into many actions, just to feed the layout, think of a view component.

### A view component on its own, from a controller

{{code 20/UiLab/Controllers/LabController.cs 33-35}}

A view component can also be returned directly by a controller action. Line 35: return `ViewComponent`, with the name “Weather”, and an anonymous object holding the town. The response is just the component’s HTML, with no layout around it. Why would you want that? So JavaScript on a page can fetch a fresh copy of one piece, and replace it, without reloading the whole page. The same component draws the piece the first time, and every time after. Here’s what that address returns.

### GET /lab/weather: just the fragment

```text
$ curl -s localhost:5293/lab/weather
<p b-moo1ybx25x class="weather">In Brighton today: rainy.</p>
```

Status 200 OK, and one single line of HTML: a paragraph, with the CSS isolation attribute, and the class `weather`. No doctype, no head, no menu. Fetching and swapping pieces of a page with JavaScript is beyond this chapter, but now you know the server side of it.

### A view component without its view

{{picture 20-081-0 | Screenshot of the developer exception page. “InvalidOperationException: The view 'Components/Forgotten/Default' was not found. The following locations were searched: /Views/Lab/Components/Forgotten/Default.cshtml, /Views/Shared/Components/Forgotten/Default.cshtml”.}}

Finally, the forgotten component, placed on a page with `vc:forgotten`. Its class exists, so the tag helper matched, and the project built. But it has no `Default` view. The status is 500. The message says that the view `Components/Forgotten/Default` was not found, and lists where it searched: `Views/Lab/Components/Forgotten`, and `Views/Shared/Components/Forgotten`. So view components’ views are looked for in the current controller’s folder first, then in `Shared`, inside `Components`, inside a folder named after the component. Create the file in one of those places, and it works.

## View components {: data-t="3455" }

### Partial view, tag helper or view component?

| What to compare | Partial view | Tag helper | View component |
| --- | --- | --- | --- |
| Written in | Razor (.cshtml) | C# only | C# + a Razor view |
| Gets its data | from the page (model) | from attributes | itself, via services |
| Good for | chunks of markup | small, repeated elements | independent widgets |
| In TaskFlow | `_TaskFields`, `_StatusBadge` | `<priority>` | the overdue summary |

So which tool should you use? Here’s a simple guide. A partial view is written in Razor. A tag helper is pure C#. A view component is both: a C# class, and a Razor view. The biggest difference is where the data comes from. A partial only shows the model the page gives it. A tag helper gets its data from attributes. A view component fetches its own data, with services. So: partials for chunks of markup, like form fields. Tag helpers for small elements repeated everywhere, like labels and badges. View components for independent widgets that need their own data, like a menu count, a shopping basket, or a list of recent items.

## View components, further {: data-t="3509" }

### When not to make something reusable

- **Used once:** leave it in the page. A partial with one user is just one more file to open.
- **Similar, not the same:** if every use needs a different option, the “shared” piece fills with ifs. Keep two simple copies.
- **Twice, and changing together:** this is the moment to share, like the add and edit form fields.

One word of balance, before you turn every three lines into a partial. Reuse has a cost: the reader has to open another file to see the whole page. If something is used once, leave it in the page. If two pieces look similar, but each use needs something different, a shared piece quickly fills up with if statements and settings, and becomes harder to understand than two simple copies. The right moment is when the same piece appears in two or more places, and must change together, like TaskFlow’s form fields, where forgetting one copy would be a bug.

A common rule of thumb: write it once, copy it a second time if you must, and share it when it appears the third time, or as soon as a missed copy would cause a bug.

## View components {: data-t="3567" }

### How one TaskFlow page is put together

{{picture 20-084-0 | A diagram. TasksController.Index gets the tasks and returns View(list). Index.cshtml is the page, a table of tasks. For each row it uses the partial _StatusBadge and the priority tag helper. _Layout.cshtml puts the menu and footer around it, and its overdue summary asks the repository itself.}}

Let’s put the pieces together, and follow one request for `/tasks`. The tasks controller’s Index action gets the tasks, and returns the Index view, with the list as its model. The Index view draws the table. For each row, it places the status badge partial, giving it that row’s task. And the priority tag helper, which turns each priority element into a coloured span. Then the layout wraps the page, with the menu and footer.

And inside the layout, the view component runs, asks the repository for the overdue count by itself, and draws its link. The controller only ever dealt with the list. Every other piece took care of itself.

### Which tool? Five situations

For each situation, decide which tool you would use.

{{ask ch20-tool}}

If you got the last one right, you’ve understood the most important rule of reuse.

## Guided exercise 2 {: data-t="3698" }

### Guided exercise 2: a badge, a label and a widget

> **`_StatusBadge`, the `<priority>` tag helper, and the overdue summary**
>
> Then test: the list, a details page, marking a task done, the About page, and removing the `@addTagHelper` line once.

Guided exercise two. Create the status badge partial in `Views/Shared`, and use it in the list and on the details page. Write the priority tag helper, register it in `_ViewImports.cshtml`, and add the CSS. Then build the overdue summary view component, its `Default` view, and place it in the layout. Test: the list shows labels and badges. A details page shows its status. Mark the overdue task done, and watch the menu change, on every page.

And try the experiment: remove the `addTagHelper` line for TaskFlow, view the source, and find your own tags, untouched. Then put it back.

### Where TaskFlow stands now

- Add and edit forms share one partial: `_TaskFields`.
- List and details share one badge: `_StatusBadge`.
- Every priority is drawn by `<priority>`.
- Every page’s menu shows the overdue count, by itself.
- Same HTML for the forms as in Chapter 19 (checked).
- Still to do: phones, and the case study.

Let’s pause, and take stock of where TaskFlow stands. The add and edit forms share one set of fields. The list and the details page share one status badge. Every priority is drawn by one tag helper, so every label looks the same. And every page’s menu shows the number of overdue tasks, without any controller having to supply it. And we checked that the forms’ HTML didn’t change, so nothing broke along the way. Two things remain: making the list readable on phones, and a case study about the most common mistake with partials. Phones first.
