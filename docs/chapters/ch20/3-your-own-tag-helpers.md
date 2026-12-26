---
chapter: 20
lesson: 3
---

# Your own tag helpers

## A shared partial {: data-t="1845" }

### Views/Shared/_StatusBadge.cshtml

{{code 20/TaskFlow/Views/Shared/_StatusBadge.cshtml 1-13}}

TaskFlow’s second partial is a status badge. The list and the details page both decided, in their own code, whether a task is done or overdue, and which badge to show. Now that decision lives in one place: `_StatusBadge`, in `Views/Shared`, because more than one controller might want it. Line 1: `@model`, `TaskItem`: one task. Lines 3 to 5: today’s date. Lines 6 to 13: if the task is done, a grey Done badge. Otherwise, if it’s overdue, the red Overdue badge.

And if it’s simply to do, nothing at all, because a To do badge on every row of the list would just be noise. Each page decides what to show for that case.

### Using it in the list, once per row

{{code 20/TaskFlow/Views/Tasks/Index.cshtml 49-57}}

In the list, line 56: partial, `name="_StatusBadge"`, `model="task"`. Inside the for each loop, model is the current task, so each row’s badge is about its own task. That’s an important difference from the form fields. There, `model="Model"`, with a capital M: the page’s own model. Here, `model="task"`: one item from the page’s list. The partial expects one task item, so that’s what it must receive. Remember this: it’s the subject of this chapter’s case study.

### Details.cshtml uses the same badge

{{code 20/TaskFlow/Views/Tasks/Details.cshtml 15-30}}

And the details page. Line 23: the same partial, but here `model="Model"`, because this page’s model is already one task item. Lines 24 to 27: the one case the badge leaves empty, a task that’s simply to do. On the details page, an empty status would look like a mistake, so this page adds the words To do itself. That’s the kind of difference that should stay in the page, not in the shared piece. And line 16 uses the priority tag helper, which is coming next.

### The details page

{{picture 20-049-0 | The details page. Screenshot. Chromium - TaskFlow /tasks/1; TaskFlow Home My tasks About task; Write report Priority; Due Thursday 5 November 2026 Status Notes; Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 20}}

Here’s write report’s details page: priority, a red High label, due Thursday five November, and status, the red Overdue badge, from the same partial as the list. If you ever want to change how Overdue looks, there’s one file to change.

### One row, as the browser received it

{{picture 20-050-0 | One row, as the browser received it. Screenshot. Real output - .NET SDK 10.0.114 the first row of /tasks (Chromium), without the Done form; # the row for task 1, Write report; <tr class="">; <td data-Label="Task"><a href="/tasks/1">Write report</a></td>; <td data-Label="Priority"><span class="priority priority-high">High</span></td>; <td data-label="Due">; Thu 5 Nov; <span class="badge text-bg-danger">Overdue</span>; </td>; <td>; </td>; </tr>}}

Here’s the first row, as the browser received it. Look at the third cell: the date, Thu five Nov, and then the badge from the partial, span class badge text bg danger, Overdue. The partial’s output was placed exactly where the partial tag was. The browser can’t tell that it came from another file. And the second cell, with data label Priority, contains span class priority `priority-high`, with the text High. That came from a tag helper I wrote, which is next. The data label attributes are for the phone layout, at the end of the chapter.

## Your own tag helper {: data-t="2050" }

{{picture 20-051-0 | Your own tag helper. <priority value="High" > <span class="priority priority-high">High</span>; A C# class, named ...TagHelper, that rewrites a custom element into the HTML you want.}}

You’ve used tag helpers since Chapter 17: `asp-action`, `asp-for`, partial. Now you’ll write one. The goal: anywhere TaskFlow shows a priority, write priority, `value="High"`, and get a consistent, coloured label. A tag helper is a C# class. Its name, minus the words `TagHelper`, decides which element it handles. Its properties become the element’s attributes. And one method, Process, decides what HTML comes out.

### TagHelpers/PriorityTagHelper.cs

{{code 20/TaskFlow/TagHelpers/PriorityTagHelper.cs 1-16}}

Here it is, in a new folder called `TagHelpers`. Line 1: using `Microsoft.ASP`.NET Core dot `Razor.TagHelpers`. Line 6: public class `PriorityTagHelper`, inheriting from `TagHelper`. Because of its name, it handles elements called priority. Line 8: a property called Value. It becomes an attribute called value, in small letters. A property called something like Show Icon would become show dash icon: the words are separated with dashes, which is the usual style for HTML attributes.

{{code 20/TaskFlow/TagHelpers/PriorityTagHelper.cs 3-18}}

Lines 10 to 17: Process. It receives the output, which starts as a priority element, and changes it. Line 13: the `TagName` becomes span. Line 14: write both a start tag and an end tag, even though we wrote the element as self-closing. Line 15: set its class to priority, and priority dash the value, in small letters. And line 16: set its content to the text.

### Registering it: ViewImports.cshtml

{{code 20/TaskFlow/Views/_ViewImports.cshtml 1-4}}

One more step, which is easy to forget. Tag helpers are only active where they’re registered. Line 3, from the template, registers ASP.NET Core’s built-in ones. Line 4 is new: at `addTagHelper`, star, comma, TaskFlow. Star means all of them, and TaskFlow is the name of our project’s assembly, the compiled program. Without this line, nothing in this section works, and as you’ll see, nothing tells you so.

### Text or C#? How attribute values reach a tag helper

{{picture 20-055-0 | Text or C#? How attribute values reach a tag helper. string property other types (int, DateOnly?, bool...); value="High" is text. value="@task.Priority" runs C# and passes the result. the value is read as C#: value="@task.Due" or count="3" pass a real date or number.}}

A detail that explains a lot of Razor: how does a value get from an attribute into a tag helper’s property? If the property is a string, like Value in the priority tag helper, the attribute is plain text, unless it starts with an at sign. `value="High"` passes the word High. `value="@task.Priority"` runs that C#, and passes the result. If the property has another type, like a number, a true or false, or a date, Razor reads the attribute as C# code. That’s why `asp-for="Title"` works without an at sign: `asp-for`’s property isn’t a string, so Title is read as code, meaning the model’s Title property. You’ll use this in Practice B, where the due date tag helper’s Value is a date.

### Colours for each priority, in site.css

{{code 20/TaskFlow/wwwroot/css/site.css 65-74}}

And a few CSS rules for the labels: a small rounded outline, in the text’s own colour, which is what current colour means. Then one dark colour for each priority: red for high, brown for medium, and blue for low. I chose dark shades on purpose, so the text has enough contrast against the white background. Axe core, run on the list, the details page, and both forms, found no contrast problems, and no other violations.

And the words themselves, High, Medium, Low, carry the meaning, so nobody has to rely on colour alone, as you learned in Chapter 14.

### The list, with priority labels and status badges

{{picture 20-057-0 | The list, with priority labels and status badges. Screenshot. Chromium TaskFlow /tasks; TaskFlow Home About; My tasks 4 of 4 tasks still to do. Show: all Sort by: due date - priority - title; Task Priority Due Write report Thu 5 Nov; Call supplier Sun 8 Nov Renew licence Thu 12 Nov Plan team lunch; 2026 - TaskFlow - Privacy - Chapter 20; Done; 1overdue task}}

And here’s the result in Chromium. Every priority is now a small, coloured label: two highs in red, a medium in brown, and a low in blue. Write report still has its overdue badge, now from the partial. And at the top right of the menu, in red, a link: one overdue task. That’s the view component, which we’ll build after one more lesson about tag helpers: what happens when the registration line is missing.

### A mistake on purpose: no @addTagHelper

{{picture 20-058-0 | A mistake on purpose: no @addTagHelper. Screenshot. Chromium - (line 4 of removed); TaskFlow Home About; My tasks 4 of 4 tasks still to do. Show: all Sort by: due date - priority - title; Task Priority Due; Write report Thu 5 Nov Call supplier Sun 8 Nov Done Renew licence Thu 12 Nov Done; Plan team lunch; 2026 - TaskFlow - Privacy - Chapter 20}}

I made a copy of TaskFlow, called Case No Import, and removed just the `addTagHelper` line for TaskFlow. It built without any errors or warnings. Here’s the list. The priority column is empty. And the overdue link in the menu has disappeared too. No error page, no message in the console. The page just quietly lost two features.

### Where did this HTML come from? Three clues

{{picture 20-059-0 | Where did this HTML come from? Three clues. Your own tag, unchanged A attribute A Razor comment; never reaches the browser. Use an HTML comment — while debugging, then remove it. a tag helper didn't run: the element came from a check @addTagHelper and .cshtml file that has a the class name. .cshtml.css file next to it.}}

With pages now built from many files, a practical question comes up: when you look at the HTML in the browser, how do you know which file produced a piece of it? Three clues. First: if you see your own custom tag, unchanged, a tag helper didn’t run, as in this example. Second: the b dash attributes from CSS isolation. Every file with its own `.cshtml.css` file gets a different code. The layout’s elements all share one, and the weather component you’ll see later has another. Elements without one came from a file without its own CSS file, or from a tag helper’s output.

Third: Razor comments never reach the browser, so they won’t help here. While debugging, you can add a temporary HTML comment, like start of task fields, to a partial, and search for it in the page source. Remove it afterwards.

### What the browser received instead

{{picture 20-060-0 | What the browser received instead. Real output - .NET SDK 10.0.114 from curl /tasks on CaseNoImport; $ # the custom tags, untouched; <vc:overdue-summary b-0q78i96033></vc:overdue-summary>; <td data-label="Priority"><priority value="High" /></td>; <td data-label="Priority"><priority value="@task.Priority" /></td>; <td data-Label="Priority"><priority value="Low" /></td>}}

Curl shows why. The custom tags were sent to the browser exactly as written: `vc:overdue` summary, and priority `value="High"`. Razor didn’t recognise them as tag helpers, so it treated them as ordinary, unknown HTML elements, and passed them through. Browsers ignore elements they don’t know, so nothing appeared. Notice one funny detail: the vc tag even got the b dash attribute for CSS isolation, because Razor thought it was a normal element of the layout.

So if a custom element disappears, view the source. If you see your own tag there, unchanged, check the add tag helper line in view imports, and that the class name ends in Tag Helper.

## More tag helpers {: data-t="2497" }

### Tag helpers can also change ordinary HTML

{{picture 20-061-0 | Tag helpers can also change ordinary HTML. <a href="..." external>map</a> > safe link that opens a new tab; [HtmlTargetElement("a", Attributes = "external")]: target any <a> with that attribute.}}

Your priority tag helper created a brand new element. But tag helpers can also change ordinary HTML elements. That’s exactly what the built-in ones do: `asp-action` changes an a element, `asp-for` changes an input. Here’s a useful one. Links to other websites that open in a new tab need two extra things to be safe and clear. I’ll write a tag helper so that any link with an attribute called external gets them automatically.

### TagHelpers/ExternalLinkTagHelper.cs

{{code 20/UiLab/TagHelpers/ExternalLinkTagHelper.cs 1-16}}

Line 6 is new: an attribute, `HtmlTargetElement`, a, `Attributes = "external"`. It tells Razor: this tag helper handles a elements, but only those that have an attribute called external. Without it, the class name, External Link, would make Razor look for an element called external link. Line 11: remove the external attribute itself. It was only a signal for us; the browser doesn’t need it. Line 12: `target="_blank"`, which opens the link in a new tab.

Line 13: `rel="noopener noreferrer"`. `noopener` stops the new page from controlling your page through JavaScript. No referrer stops the browser from telling the other site which page the visitor came from. Modern browsers already apply no opener to new-tab links by default, but writing it costs nothing and protects older ones. Line 14: `PostContent`. A tag helper’s output has four places to add HTML: pre element, before the tag; pre content, just inside it; post content, just before the closing tag; and post element, after it.

Here, post content adds a visually hidden span, saying opens in a new tab. Sighted visitors usually notice a new tab, but screen reader users need to be told.

### Views/Lab/Helpers.cshtml

{{code 20/UiLab/Views/Lab/Helpers.cshtml 1-6}}

Here’s the page that uses it. Line 5: a normal link, to Open Street Map, with just one extra word: external. That’s all the author of a page has to remember. And lines 3 to 6 use a second tag helper, called card, which wraps other content. Let’s look at it.

### TagHelpers/CardTagHelper.cs

{{code 20/UiLab/TagHelpers/CardTagHelper.cs 3-18}}

The `CardTagHelper` handles card elements, by its name. Line 8: a Title property, so the element takes a title attribute. Line 10: this time the method is `ProcessAsync`, the asynchronous version, because line 12 has to await something: `GetChildContentAsync`. That gives you the HTML between the opening card tag and the closing one, after Razor and other tag helpers have processed it. That’s how the external link inside the card still works. Lines 13 and 14: the card becomes a section element, with Bootstrap’s card classes.

Lines 15 and 16: its content becomes a card body, an h2 with the title, and then the inner HTML. Notice the title goes through `HtmlEncode`, on line 16. `SetHtmlContent` inserts HTML as it is, without escaping. So any text that could come from somewhere else must be encoded first, or a title containing a less than sign could inject HTML into the page. Chapter 27 covers this kind of attack, called cross-site scripting. The inner content doesn’t need encoding: Razor already encoded it, safely, while processing it.

### What both tag helpers produced

{{picture 20-065-0 | What both tag helpers produced. Screenshot. Real output the card's HTML, read from the page in Chromium (UiLab /lab/helpers); $ # document. <section class="card mb-3"><div class="card-body"><h2 class="card-title h5">Opening hours</h2>; <p>Monday to Saturday, 8:00 to 17:00.</p>; <p>Find us on the <a href="https://www.openstreetmap.org" target="_blank" rel="noopener; noreferrer">map<span (opens in a new tab)</span></a>.</p>; </div></section>}}

Here’s the real HTML, read from the page in Chromium. The card became a section with class card, a card body, and an h2, Opening hours. Inside, the two paragraphs, untouched. And the link: href, target `_blank`, rel no opener no referrer, the word map, and the hidden span. The external attribute is gone. Axe core found no violations on this page.

### The card on the page

{{picture 20-066-0 | The card on the page. Screenshot. Chromium UiLab /lab/helpers; UiLab Home Privacy; Tag helpers that change or wrap HTML; Opening hours Monday to Saturday, 8:00 to 17:00. Find us on the map. 2026 - UiLab - Privacy}}

And on the page: a bordered card, with its title, and the map link. The hidden text isn’t visible, as intended. One detail I caught while checking this screenshot: my first version put a space before the hidden span, outside it, and Chromium drew it as an underlined gap after the word map. Moving the space inside the hidden span fixed it. It’s the kind of thing you only find by looking at the result.

### What a tag helper can change

{{picture 20-067-0 | What a tag helper can change. In Process ProcessAsync; output.TagName = "span"; output.Attributes.SetAttribute(...); output.Content.SetContent(...); output.PreContent PostContent; await output.GetChildContentAsync(); output.SuppressOutput(); What it does; rename the element (null removes the tag, keeps the content); add, change or remove attributes; replace what's inside (text is encoded; HTML isn't) add just inside the start end tag; read what the page wrote inside the element; write nothing at all}}

Here’s a summary of what a tag helper can do with its output. You’ve now seen most of these. Change the tag name. Setting it to null removes the tag itself, but keeps what’s inside. Add, change, or remove attributes. Replace the content. `SetContent` encodes text safely. `SetHtmlContent` doesn’t, so encode anything that isn’t your own fixed HTML. Add HTML just inside the start or end tag. Read the child content, the HTML the page wrote inside.

And suppress output: write nothing. That’s useful for a tag helper that only shows its content under some condition, for example only to signed-in users, which you’ll meet in Chapter 25.

## Guided exercise 3 {: data-t="2867" }

### Guided exercise 3: two tag helpers in UI Lab

{{picture 20-068-0 | Guided exercise 3: two tag helpers in UI Lab. Write <a external> and <card title="...">, then read the HTML they produce; Check: target, rel, the hidden text, no attribute left; the card's title is encoded.}}

Guided exercise three, in the UI Lab project, or in a new MVC project of your own. Write the external link tag helper, with Html Target Element, and the `CardTagHelper`, with `GetChildContentAsync`. Make sure view imports has add `TagHelper` for your project. Then check the HTML in the browser’s developer tools: the link has target and rel, the hidden text is inside the link, and the external attribute is gone. Finally, try a card whose title is a less than sign, b, greater than sign, bold. With `HtmlEncode`, you should see those characters as text, not bold text. Then remove `HtmlEncode`, and see the difference for yourself. Put it back afterwards.
