---
chapter: 20
lesson: 2
---

# Templates, layouts and sections

## Partials with settings {: data-t="1120" }

### A partial with settings: view-data

{{picture 20-025-0 | A partial with settings: view-data. Sometimes a partial needs a model and an extra setting A badge needs its text (the model) and a colour (a setting), passed with view-data.}}

Next: a partial can have only one model. But sometimes you want to pass a small setting too. For example, a badge partial: its model is the text, like Vegan, but each page may want a different colour. For that, the partial tag has a `ViewData` attribute. `ViewData` is the dictionary you’ve used since Chapter 17, for the page title. You can pass the partial its own copy, with extra values in it.

### Views/Shared/_Badge.cshtml

{{code 20/UiLab/Views/Shared/_Badge.cshtml 1-6}}

The partial, in `Views/Shared`. Line 1: `@model` string, the badge’s text. Lines 3 to 5: read the colour from `ViewData`. As string converts it, or gives null if it isn’t a string. And the two question marks mean: if it’s null, use secondary, a grey, instead. So the colour is optional. Line 6: a Bootstrap badge, with text bg, and the colour, and the text. One honest note: in a real app, I’d only allow known colour names here, so a typo can’t produce a broken class. For a lab, this keeps the idea visible.

### Views/Lab/Badges.cshtml

{{code 20/UiLab/Views/Lab/Badges.cshtml 1-7}}

And the page that uses it three times. Line 4: the badge New, with no view data, so it gets the default grey. Lines 5 and 6: Vegan and Sold out, each with `ViewData` equals new `ViewDataDictionary`, made from the page’s own view data, with one extra entry: colour equals success, or danger. Copying the page’s view data first means the partial still sees everything else, like the title. The model, at, opening bracket, quotes, is just how you pass a plain piece of text as a model.

### Three badges from one partial

{{picture 20-028-0 | Three badges from one partial. e e UiLab Home Privacy One partial, different settings waDexD © 2026 - UiLab - Privacy}}

And here’s the page in Chromium: New in grey, Vegan in green, Sold out in red. One partial, three settings.

### The HTML of the three badges

{{picture 20-029-0 | The HTML of the three badges. Real output - .NET SDK 10.0.114 - from curl /lab/badges $ # the three spans <span class='badge text-bg-secondary'>New</span> <span class='badge text-bg-success'>Vegan</span> <span class='badge text-bg-danger'>Sold out</span>}}

And the HTML: three spans, text bg secondary, success, and danger. If you find view data getting long, with many settings, that’s a sign the partial wants a small model class of its own, with properties like text and colour, instead. And if it needs data from a service, it’s a view component.

## Display templates {: data-t="1274" }

{{picture 20-030-0 | Display templates. One way to show a type, everywhere: DisplayTemplates/DateOnly.cshtml @Html.DisplayFor(m = ...) looks for a template named after the value's type.}}

One more partial-like tool, built into MVC: `DisplayTemplates`. Think about dates. TaskFlow shows due dates on the list, and on the details page, and it has to format them the same way in both places. Prices on a shop site are the same: every price should look the same. A display template is a partial view, in a folder called `DisplayTemplates`, named after a type, like `DateOnly.cshtml`. Then, whenever a view shows a value with `Html.DisplayFor`, ASP.NET Core looks for a template named after the value’s type, and uses it.

### Views/Shared/DisplayTemplates/DateOnly.cshtml

{{picture 20-031-0 | Views/Shared/DisplayTemplates/DateOnly.cshtml. UiLab/Views/Shared/DispLayTempLates/DateOnly.cshtml ' <time datetime odel.Tostring -MM-dd' odel.ToStrin 'dddd_d MMMM') </time>}}

Here’s UI Lab’s template for dates, in `Views/Shared` `/Display` Templates. Line 1: `@model` Date Only. Line 3: an HTML time element. Its datetime attribute holds the date in the standard year, month, day form, for machines, and its text is friendly, for people: the day name, the day, and the month.

### Views/Shared/DisplayTemplates/Decimal.cshtml

{{picture 20-032-0 | Views/Shared/DisplayTemplates/Decimal.cshtml. UiLab/Vie\ Shared/DisplayTemplates/Decimal. cshtmL @model decimal <span class='price'>€@Model. ToString('0.00')</span>}}

And a template for decimals: a span with class price, a euro sign, and the value with exactly two decimal places. In this small lab, every decimal is a price, so this is safe. In a bigger app, where some decimals are weights or percentages, you’d name the template, say, Price, and choose it with a UI hint attribute on the property instead. I didn’t need that here, so I haven’t tested it in this chapter.

### Views/Lab/Cakes.cshtml

{{code 20/UiLab/Views/Lab/Cakes.cshtml 1-16}}

And the page: a table of cakes. Line 7: a for loop with an index, i, rather than for each. That matters for `DisplayFor`, because it builds the expression, m, arrow, m, index i, `.Price`, the same way `asp-for` does. Lines 11 and 12: `Html.DisplayFor` the price, and `DisplayFor` the baked on date. Nothing on this page says euro or Saturday. The templates decide that.

### Two templates at work

{{picture 20-034-0 | Two templates at work. e e Re eReyeeNE erie Real screenshot - Chromium - UiLab /lab/cakes ) UiLab Home Privacy Today's cakes Cake Price Baked Lemon tart €3.75 Saturday 7 November Carrot cake €3.50 Friday 6 November © 2026 - UiLab - Privacy}}

Here’s the result in Chromium. Lemon tart, three euros 75, Saturday seven November. Carrot cake, three euros 50, Friday six November. The trailing zero in 3.50 is there because the template asked for two decimal places.

### What the templates produced

{{picture 20-035-0 | What the templates produced. Real output - .NET SDK 10.0.114 - from curl /lab/cakes, the price and date cells $ # the cells written by the templates <td><span class='price'>€3.75</span> <td><time datetime='2026-11-07'>Saturday 7 November</time> <td><span class='price'>€3.50</span> <td><time datetime='2026-11-06'>Friday 6 November</time>}}

And the HTML: span class price, and time with datetime equals 2026 11 07. The day names are in English because this app runs with the default culture settings. Showing dates in your visitor’s own language is a topic for Chapter 29. Display templates are found the same way as partials: first in the current controller’s folder, Views `/Lab/Display` Templates, then in `Views/Shared` `/Display` Templates. Change the template, and every date shown with `DisplayFor` changes with it.

### Display template or tag helper, for formatting?

{{picture 20-036-0 | Display template or tag helper, for formatting?. Display template Tag helper a .cshtml file chosen by type, used with a C# class used as an element, like @html.DisplayFor. Good when one type <due-date value=...>. Good when you want always looks the same. options, or logic like ‘today’.}}

You may notice that a display template and a tag helper can both format a value. So which should you use? A display template is Razor, chosen automatically by the value’s type. It’s great when a type should always look the same, like every price on a shop site, and you’re already using `DisplayFor`. A tag helper is C#, placed explicitly as an element, and can have options as attributes, and real logic, like writing today or tomorrow.

You’ll write exactly that, a due date tag helper, in the independent practice. Both are fine. Pick one style per project, so that everyone on the team formats dates the same way.

## Guided exercise 1 {: data-t="1532" }

### Guided exercise 1: one set of form fields

{{picture 20-037-0 | Guided exercise 1: one set of form fields. Move the shared fields into _TaskFields.cshtml Cut them from Create, paste into the partial, add <partial name='_TaskFields' model='Model' /> to both forms, and compare the HTML.}}

Guided exercise one. Before you change anything, save the HTML of `/tasks/new`, with curl, into a file. Then create `_TaskFields.cshtml` in `Views/Tasks`, with `@model` task input. Cut the four field blocks from Create, and paste them into the partial. Replace them in Create, and in Edit, with the partial tag. Then save the HTML again, and compare the two files: in VS Code, right-click one file and choose select for compare, then right-click the other and choose compare with selected. Apart from indentation, they should be identical. Finally, test both forms with JavaScript off.

## Layouts, nested {: data-t="1583" }

### A layout inside a layout

{{picture 20-038-0 | A layout inside a layout. _AdminLayout: the site's frame, plus an admin frame inside it A layout can set its own Layout. Pages choose the inner one; it chooses the outer one.}}

Before tag helpers, two more things about the layout, the oldest reuse tool. First: layouts can be nested. Imagine an admin area: every admin page should have the normal site menu and footer, but also a warning banner and an admin side menu. You could copy the banner and menu into every admin page. Or you can write an admin layout, which itself uses the main layout. Pages choose the inner layout, and the inner layout chooses the outer one.

### Views/Shared/_AdminLayout.cshtml

{{code 20/UiLab/Views/Shared/_AdminLayout.cshtml 1-10}}

Here’s UI Lab’s admin layout. Line 2 is the key: Layout `equals_Layout`. A layout that has a layout. Without this line, the admin pages would lose the site’s menu, its CSS, and its footer, because this file has no HTML head or body of its own. Line 4: the yellow warning. Lines 5 to 10: a Bootstrap row, with the admin menu in a nav element on the left, labelled Admin for screen readers, and line 9: `RenderBody`, where each admin page’s own content goes.

### Views/Admin/Index.cshtml

{{code 20/UiLab/Views/Admin/Index.cshtml 1-6}}

And an admin page. Line 3: `Layout = "_AdminLayout"`. The page only contains its own heading and paragraph.

### Three files, one page

{{picture 20-041-0 | Three files, one page. e e localhost:5293/admin UiLab Home Privacy Admin area: changes here affect every visitor. Menu items Admin Opening hours Choose something to manage. © 2026 - UiLab - Privacy}}

And here’`s/Admin` in Chromium. The outer layout gave the menu bar at the top, and the footer. The admin layout gave the yellow banner, and the side menu with menu items and opening hours. And the page itself gave the heading, Admin, and one sentence. If many pages in one folder share a layout, you can also set it once, in a view start file inside that folder, as you saw in Chapter 17, instead of in each page. Nested layouts are worth it when a whole area of a site shares a frame. For one or two pages, a partial is usually simpler.

## Sections {: data-t="1726" }

### Sections: holes a page can fill

{{picture 20-042-0 | Sections: holes a page can fill. @await RenderSectionAsync('Scripts', required: false) The layout marks a place; each page may (or must) put content there with @section.}}

Second: sections. You met one in Chapter 19. The template’s layout has, near its end, `RenderSectionAsync`, Scripts, required false. It marks a place where a page can add its own scripts, like the validation scripts, `@section` Scripts. Required false means pages may leave it out. But a layout can also say required true: then every page that uses it must fill that section. Let’s see what happens when one doesn’t.

### Views/Shared/_StrictLayout.cshtml

{{code 20/UiLab/Views/Shared/_StrictLayout.cshtml 1-8}}

UI Lab has a small strict layout. Line 5: the main element, with `RenderBody`. Line 6: an aside element, a side panel, with `RenderSectionAsync`, Sidebar, required true. Every page using this layout must provide a sidebar.

### Views/Lab/MissingSection.cshtml: a mistake on purpose

{{code 20/UiLab/Views/Lab/MissingSection.cshtml 1-5}}

And a page that uses it, on line 3, but has no `@section` Sidebar anywhere. It built without errors: the compiler doesn’t check sections across files.

### A required section, missing

{{picture 20-045-0 | A required section, missing. e e F eal screenshot Chromium - Ula fab/missing-section (Developmen An unhandled exception occurred while processing the request. InvalidOperationException: The layout p \/ /Shared/_StrictLayout.cshtml' Sl can 10t find the or ar’ the Ntent p. /Views/Lab/Mi I Sec tion.cshtml Microsoft.AspNetCore.Mvc.Razor.RazorPage.RenderSectionAsyncCore(string sectionName, bool required) Stack Query Cooki…}}

Requesting it gave status 500, and this message: the layout page, strict layout, cannot find the section Sidebar in the content page, Missing Section. Both file paths are named, so you know which layout demands it, and which page forgot. The fix is either to add, in the page, `@section` Sidebar, with braces and some content, or to make the section optional in the layout, with required false. Choose required true only when a page truly makes no sense without that section. Otherwise, required false is kinder to the next person who adds a page.
