---
chapter: 20
lesson: 5
---

# Phones, and a badge that broke the list

## Phones {: data-t="3794" }

### The task list on a phone: before and after

{{picture 20-088-0 | The task list on a phone: before and after. Screenshot. TaskFlow; My tasks 4 of tasks still to do. Task Priority Due; High Sun 8 Nov Low Tue 10 Nov Renew licence Medium Thu Nov; Low; High; 2026 - TaskFlow Privacy - built in Chapter 17; TaskFlow; My tasks 4 of 4 tasks still to do. Show: all do Sort by: due date - priority - title; Task Write report; Priority (High); Due Thu 5 Nov; Task Call supplier Priority (high; Sun 8 Nov; Task Priority Due; Done; Task Priority; Due; Real screenshots - Chromium 390 px wide; Chapter 17: Chapter 20: one card per task}}

Finally for TaskFlow, a promise from Chapter 17: the task list on phones. On the left, the list on a phone-sized screen, 390 pixels wide, from Chapter 17. A table, squeezed into a narrow space. It fitted, just, because the titles are short, but there was no room for anything more. On the right, the list now. Each task is a small card, with its own border. Each value has a label in bold: task, priority, due.

And the Done button sits underneath. Nothing about the HTML structure changed: it’s still a table. Only CSS, inside a media query, changes how it looks on narrow screens. I also checked that the page doesn’t scroll sideways: its content width was 390 pixels, exactly the screen’s width.

### The CSS: a table that becomes cards

{{code 20/TaskFlow/wwwroot/css/site.css 77-92}}

Here’s the CSS, all inside one media query, for screens narrower than 576 pixels, Bootstrap’s small breakpoint. You learned media queries in Chapter 14. First, the table’s header row is hidden visually, but not removed from the page, using the same technique as visually hidden, from Chapter 14. Each row becomes a block, with a border and rounded corners: a card.

{{code 20/TaskFlow/wwwroot/css/site.css 85-100}}

Each cell becomes a flex row, without its own border. And the clever part: before each cell’s content, CSS shows the value of its data label attribute, in bold. Attr, data label, reads an attribute from the HTML. That’s why the cells in the list view got data label attributes. One honest caution: changing the display of table parts can change how some screen readers announce a table. Axe core found no violations on the phone layout, but I didn’t test it with a real screen reader, and you should before relying on it.

### The menu on a phone, with the component

{{picture 20-091-0 | The menu on a phone, with the component. Screenshot. Chromium TaskFlow /tasks, 390 px wide; TaskFlow Home My tasks; About; task; My tasks 4 of 4 tasks still to do. Show: all Sort by: due date priority title; Task Write report; Priority High; Due Thu 5 Nov Overdue; Call supplier; Sun 8 Nov; Renew licence; Medium; Thu 12 Nov; Plan team lunch; Menu opened: the overdue link folds with the others}}

And one more phone check: the view component in the menu. On a narrow screen, Bootstrap folds the menu behind the button at the top right. I opened it: home, my tasks, about, and the red link, one overdue task, sits in the menu, like the other links. Below, the task list as cards. That works because the component’s link is inside the part of the menu that Bootstrap folds. Bootstrap only folds what’s inside that collapsing part of the menu. So where you put a component in the layout matters on small screens too.

### Accessibility checks after this chapter

{{picture 20-092-0 | Accessibility checks after this chapter. /tasks 0 /tasks/1 0 /tasks/new 0 /tasks/2/edit 0 /tasks (phone) 0; UiLab /lab/helpers (card + external link)}}

Every change in this chapter touched what visitors see, so I ran axe core again, in Chromium, on each TaskFlow page, including the list at phone width, and on UI Lab’s tag helper page. Here are the real results. No violations on any of them. Remember what that does and doesn’t mean, from Chapter 14: automated tools catch a useful share of problems, like contrast, missing labels, or empty headers, but not all of them. Using the pages with only a keyboard, and with a screen reader, is still worth doing before real visitors depend on them.

### Guided exercise 4: TaskFlow on a phone

{{picture 20-093-0 | Guided exercise 4: TaskFlow on a phone. Add data-label to the cells, the media query to site.css, and test at 390 px; In Chrome or Edge: F12, then the device toolbar (Ctrl+Shift+M), and choose a width of 390.}}

Guided exercise four. Add data label attributes to the first three cells of each row in the list, and the task table class to the table. Then add the media query to `site.css`. To test without a phone, open the developer tools with F12, and turn on the device toolbar, with control, shift, M. Set the width to 390. Check that each task is a card, the labels appear, the menu opens with the overdue link inside, and the page doesn’t scroll sideways. Then make the window wide again: the normal table should come back.

## Case study: the badge that broke the list {: data-t="4065" }

{{picture 20-094-0 | Case study: the badge that broke the list. One attribute missing, and the whole task list crashes; A copy of TaskFlow called CasePartial, with a single change in Index.cshtml.}}

Now this chapter’s case study. It’s about the most common mistake with partial views. I made a copy of TaskFlow, called `CasePartial`, and made one small change in the list view, the kind of change that’s easy to make when you’re copying a partial tag from one page to another. The change: I removed `model="task"` from the status badge’s partial tag. So it just says: `<partial name="_StatusBadge" />`. It built without errors. The details page still worked perfectly: its title was Write report, dash, TaskFlow. Then I opened the list.

Stop and predict. The badge’s partial view expects one task. The list page’s own model is a list of tasks. Which of the two does the partial receive now that `model="task"` is gone?

### Step 1: the symptom

{{picture 20-095-0 | Step 1: the symptom. Screenshot. Chromium CasePartial /tasks; An unhandled exception occurred while processing the request. InvalidOperationException: The model item passed into the ViewDataDictionary is of type but this; ViewDataDictionary instance requires a model item of type; ViewDataDictionary Query Cookies Routing; InvalidOperationException: The model item passed into the ViewDataDictionary is of type; 'System.Collections.Generic.List but this ViewDataDictionary instance requires a model item of type … The picture shows more.}}

Step one: the symptom. The whole list crashed, with the developer exception page. Curl confirmed status 500. The message, word for word: `InvalidOperationException`: The model item passed into the ViewDataDictionary is of type ’list of task item’, but this ViewDataDictionary instance requires a model item of type ’task item’.

### Step 2: reading the message

{{picture 20-096-0 | Step 2: reading the message. 'The model item passed... is of type; ...requires a model item of type Taskitem; what the partial actually received: the what the partial's @model line says it whole page's model. needs: one task.}}

Step two: read the message slowly. It has two halves. The first half says what the partial received: a list of task items. That’s the list page’s own model. When you don’t give a partial a model, it gets the page’s model, automatically. The second half says what the partial needs: one task item, from its `@model` line. A list isn’t a task, so ASP.NET Core refused, rather than guess. And the stack trace on the page points at the partial tag helper, inside the Index view, which tells you which page, and which kind of tag, to look at.

### Step 3: the same error, in the console

{{picture 20-097-0 | Step 3: the same error, in the console. Real output .NET SDK 10.0.114 - CasePartial's console; $ # GET /tasks; fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]; An unhandled exception has occurred while executing the request. The model item passed into the ViewDataDictionary is; of type 'System.Collections.Generic.List 1[TaskFlow.Models.TaskItem]', but this; ViewDataDictionary instance requires a model item of type}}

Step three: the console shows the same error, marked fail, which is where you’d find it in Production, where visitors only see the friendly error page. Step four: the fix is to give the partial the right model: `model="task"`, the current item of the loop. With that one attribute back, the list worked again, as you saw earlier. And the lesson: whenever a partial has an `@model` line, make sure every partial tag that uses it says model equals, with the right thing. It’s the first thing to check when you see this message.

### Step 5: why didn’t the build catch it, and how to catch it next time

{{picture 20-098-0 | Step 5: why didn’t the build catch it, and how to catch it next time. Why the build passed How to catch it; Razor checks a partial's model when the After changing a view, open every page page runs, not when it's built. Leaving out that uses it. In Chapter 28, a test will model= is legal: it means 'use my model'. request every page for you.}}

Step five: a question worth asking after every bug. Why didn’t the build catch it, and how can I catch it next time? The build passed because leaving out `model= is` perfectly legal. It means: give the partial my own model. Whether that model has the right type is only checked when the page runs. The details page worked, because there the page’s model really is one task. So the way to catch it is to request every page that uses the partial, after every change. Doing that by hand is easy to forget.

In Chapter 28, you’ll write automated tests that request TaskFlow’s pages and check their status codes, so a 500 like this one fails a test before anyone sees it.

## Independent practice {: data-t="4282" }

### Independent practice (in your practice materials)

{{picture 20-099-0 | Independent practice (in your practice materials). per priority <due-date>; A view component with a parameter: A tag helper that writes a <time> element: <vc:task-count priority="High"> shows '2 'today', 'tomorrow', a short date, or High'. Use it three times above the list. when there's no date.}}

Two independent exercises. The solution is the Task Flow Practice project, under Solutions, and I ran it. Practice A: a view component that takes a parameter. Its Invoke method has a priority parameter, and you pass it as an attribute: `vc:task` count, `priority="High"`. It shows the number of unfinished tasks with that priority. Use it three times, above the list. Practice B: a tag helper called due date, which writes an HTML time element, with a datetime attribute that machines can read, and friendly text for people: today, tomorrow, a short date, or a dash when there’s no date.

### The solutions, running

{{picture 20-100-0 | The solutions, running. Screenshot. Chromium: TaskFlowPractice; TaskFlow Home My tasks About task; My tasks; Still to do by priority: 2 High Medium 1 Low; 4 of 4 tasks still to do. Show: all Sort by: due date - priority - title; Task Priority Due Write report Thu 5 Nov; Call supplier tomorrow Renew licence Thu 12 Nov Plan team; 2026 - TaskFlow - Privacy - Chapter 20}}

Here’s the solution, running. Above the list: still to do by priority, 2 High , 1 Medium , 1 Low. Three uses of the same view component, with different parameters. And in the due column, call supplier, due the next day, now says tomorrow. In the HTML, it’s a time element, with `datetime="2026-11-08"`. The others show short dates, and plan team lunch still shows a dash.

### Solution A: TaskCountViewComponent.cs

{{code 20/Solutions/TaskFlowPractice/ViewComponents/TaskCountViewComponent.cs 6-21}}

Let’s look at the two solutions. Practice A: the `TaskCountViewComponent`. Lines 11 to 14: the constructor asks for the repository, as before. Line 16: Invoke takes a priority. Line 18 counts the unfinished tasks with that priority. And line 19 returns Content, not View. A view component can return plain text, without a view file at all. The text is encoded, so it’s safe. For a result this small, a whole `Default.cshtml` file would be overkill.

### Solution B: DueDateTagHelper.cs

{{code 20/Solutions/TaskFlowPractice/TagHelpers/DueDateTagHelper.cs 6-21}}

Practice B: the `DueDateTagHelper`. Line 8: Value is a nullable date only, not a string. A tag helper’s properties can have real types. In the view, `value="@task.Due"` passes the date itself. Lines 12 and 13: the element becomes a time element, with start and end tags. Lines 14 to 19: if there’s no date, it becomes a span with a dash instead, and stops, with return.

{{code 20/Solutions/TaskFlowPractice/TagHelpers/DueDateTagHelper.cs 12-27}}

Lines 20 to 25: compare the date with today. Today, tomorrow, or a short date. And the datetime attribute gets the full date, year, month, day, so a program reading the page knows the exact date, whatever the friendly text says. One thing to notice: both solutions use `DateTime.Today` inside them, so they’re hard to test: the answer changes every day. Chapter 28 is about tests, and you’ll see how to pass today in from outside, as is overdue already does.

## Common mistakes {: data-t="4490" }

### Common mistakes, and how to spot them

{{picture 20-104-0 | Common mistakes, and how to spot them. Mistake; Partial without model-... No @addTagHelper YourProject; Partial in the wrong folder; View component view misplaced; Names without the suffix rules; Logic copied into partials; What happens; 'The model item passed... requires a model item of; custom tags sent as-is; nothing shown, no error; 'The partial view was not found', with searched paths; an error listing the paths searched; <priority> not matched; rules drift apart; Fix; model="the right thing"; add it to; Views/<controller> or Views/Shared … The picture shows more.}}

Here are this chapter’s common mistakes. A partial tag without the right model: the error from the case study. A missing `addTagHelper` line: the silent one. Your tags go to the browser untouched. A partial in the wrong folder, or a view component’s view in the wrong place: both give an error listing where ASP.NET Core looked. Compare those paths with your files. Class names that don’t follow the conventions: a tag helper’s name must end in `TagHelper`, and a view component’s in `ViewComponent`, or you must name them some other way.

And putting rules in partials. A partial should display things. Rules, like what overdue means, stay in the model, as is overdue does.

### Four real error messages, and what they mean

{{picture 20-105-0 | Four real error messages, and what they mean. The message starts with... It means; The model item passed into the ViewDataDictionary is of a partial got the wrong model (no type... model=?); typo, or wrong folder: compare the; The partial view '_TaskFeilds' was not found... paths; a required section is missing from the page; The view 'Components/Forgotten/Default' was not the component's Default.cshtml is found... missing; The layout page cannot find the section 'Sidebar'...}}

And here are the four real error messages from this chapter, side by side, so you’ll recognise them. All four built without errors, and only failed when the page was requested. That’s why, after changing views, you should always open every page you touched. The model item passed is of type, something: a partial received the wrong model. The partial view was not found: a typo or the wrong folder. The layout cannot find the section: a required section is missing.

And the view Components `/name/Default` was not found: a view component without its view. And remember the fifth mistake, the silent one: a missing add `TagHelper` line gives no message at all.

### Naming rules at a glance

{{picture 20-106-0 | Naming rules at a glance. You write; _TaskFields.cshtml; class PriorityTagHelper; class DueDateTagHelper; class OverdueSummaryViewComponent; Views/Shared/DisplayTemplates/DateOnly.cshtml; Razor looks for uses; <partial name="_TaskFields"; <priority>; <due-date>; <vc:overdue-summary>, view in Components/OverdueSummary/; @html.DisplayFor(...) of any DateOnly}}

Most mistakes in this chapter are about names, so here are the naming rules together. A partial’s file name is exactly what goes in name equals, without `.cshtml`. A `TagHelper` class minus `TagHelper` gives the element name. `PriorityTagHelper` handles priority. And capital letters inside the name become dashes: `DueDateTagHelper` handles `due-date`. A view component class minus View Component gives the vc tag name, with dashes, and the folder for its view, without dashes. And a display template is named after the type it shows.
