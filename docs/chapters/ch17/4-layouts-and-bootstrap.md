---
chapter: 17
lesson: 4
---

# Layouts and Bootstrap

## The layout {: data-t="2949" }

### View + layout = the page

{{picture 17-050-0 | View + layout = the page. The view The layout One complete page Tasks/Index.cshtml: just the middle Shared/_Layout.cshtml: <head>, the view placed where of the page menu, footer @RenderBody() is}}

You’ve seen that every page has the same menu bar and footer, but the Greet view contained only a heading and some paragraphs. Where did the rest come from? From the layout. A view only describes the middle of its page: the part that’s different on every page. The layout is a shared frame: the doctype, the head with the stylesheets, the menu, and the footer. The view runs first, and its HTML is kept aside.

Then the layout runs. Where the layout says `@RenderBody`, the view’s HTML is placed. The result is one complete page. So the menu is written once, in one file, and if you change it, every page changes. Before layouts, people copied the same header into every page, and forgot to update some of them. You may remember doing that with Sunny Café’s four pages in Chapter 11.

### _Layout.cshtml: the head

{{code 17/TaskFlow/Views/Shared/_Layout.cshtml 1-11}}

Here’s the top of the layout, in `Views/Shared/_Layout.cshtml`. Files whose names start with an underscore aren’t pages on their own. They’re used by other views. Line 6: the title. At `ViewData`, title, then dash TaskFlow. The view set `ViewData` title, in its code block, and the layout reads it. That’s why the Greet page’s title was greeting dash MVC Basics, and the home page’s was home page dash TaskFlow. `ViewData` is a simple dictionary, a set of named values, that views and layouts share. Because the view runs first, the value is already there when the layout needs it.

Line 7: a script tag for import maps, a feature for JavaScript modules. This app doesn’t use any, so ASP.NET Core leaves it out of the HTML it sends. You can see that in the real HTML: the line is simply missing. Lines 8 to 10: three stylesheets. Their addresses start with a tilde, the wavy line. In Razor, tilde /means the root of the website, which is wwwroot. The browser receives `/lib/bootstrap`, and so on. `asp-append-version` equals true is a tag helper that adds the question mark v equals version code you saw in the network list, so that browsers always get the newest copy of your CSS after you change it.

### _Layout.cshtml: the body

{{code 17/TaskFlow/Views/Shared/_Layout.cshtml 40-55}}

And here’s the bottom of the layout. Lines 40 to 44: a div with the Bootstrap class container, which keeps the content to a comfortable width, and the main element. The template wrote role equals main on it; I removed that, for a reason you’ll see in the quality checks. Line 42: `@RenderBody`. This is where each view’s HTML goes. Every layout must have exactly one `RenderBody`. Lines 46 to 51: the footer, with a tag helper link to the privacy page. I added the words, built in Chapter 17 to TaskFlow’s footer, and split the line in two, to keep it readable.

Lines 52 to 54: three scripts: jQuery, Bootstrap’s JavaScript, which opens the phone menu, and the site’s own script, which is empty for now. And line 55: `RenderSectionAsync`, scripts, required false. A section is an optional extra slot. A view can fill it with `@section` scripts, curly brackets, to add a script only on that page. Required false means views don’t have to. You’ll use sections in Chapter 19, for form validation.

### Who chooses the layout? _ViewStart.cshtml

{{picture 17-053-0 | Who chooses the layout? _ViewStart.cshtml. TaskFlow/Views/_Viev art.cshtml @t La ut = '_Layout';}}

How does every view know to use this layout? Through `_ViewStart.cshtml`, in the Views folder. Its code runs before every view, and sets Layout equals `_Layout`. That’s the whole file. So every view gets the layout automatically. A single view can choose a different layout, or none at all, by setting Layout itself, in its own code block. For example, Layout equals null gives a page with no layout, which is occasionally useful for something like a printable page.

### Shared using lines: _ViewImports.cshtml

{{picture 17-054-0 | Shared using lines: _ViewImports.cshtml. TaskFlow/Views/_ViewImports.cshtml @using TaskFlow dUS1INg Has KPCoW Models daddTagHelper Microsoft. AspNetCore.Mvc.TagHelpers}}

And `_ViewImports.cshtml`. Its lines apply to every view in the folder, and its subfolders. Lines 1 and 2: `@using` TaskFlow, and `@using` `TaskFlow.Models`. Like using lines in C#, they mean views can write task item, instead of `TaskFlow.Models.TaskItem`. That’s why the Greet view could say `@model` Greeting, without a namespace. And line 3: at add tag helper, star, comma, `Microsoft.ASP`.NET Core dot `Mvc.TagHelpers`. This switches on all the built-in tag helpers. If you ever see asp dash attributes appearing unchanged in your HTML, check that this line is present.

### Three ways to pass data to a view

{{picture 17-055-0 | Three ways to pass data to a view. How Checked by the Use it for compiler? Model return View(task); + @model TaskItem yes the page's main data no: a name in ViewData ViewData['Title'] = 'About'; small extras, like the title quotes ViewBag ViewBag.Title = 'About'; no: dynamic the same as ViewData a message that must TempData TempData['Message'] = '...' no survive a redirect}}

You’ve now seen several ways for a controller, or a view, to pass data along. Let’s compare them, because beginners often mix them up. The model: the controller passes it with View, and the view declares its type with `@model`. The compiler checks every use, as you’ll see in the debugging section. Use the model for the page’s main data. This should be your first choice. `ViewData`: a dictionary of named values. Fine for small extras, like the page’s title.

But the name is just text in quotes, so a spelling mistake isn’t caught: you just get nothing. `ViewBag`: the same storage as `ViewData`, written with a dot instead of square brackets. It’s dynamic, which means the compiler doesn’t check it either. You’ll see it in older examples online. This course uses `ViewData`, because it’s clearer that the values aren’t checked. And `TempData`, which keeps a value until the next request reads it, even across a redirect. You’ll use it in TaskFlow for a success message, shown once, after adding a task.

### The strange b-... attributes

{{picture 17-056-0 | The strange b-... attributes. Real output - .NET SDK 10.0.114 - the start of TaskFlow's <header>, from curl /Tasks $ curl http://Localhost:5135/Tasks <header b-0q78i96033> <nav b-0q78i196033 class='navbar navbar-expand-sm navbar-toggleable-sm navbar-1Li.. <div b-0q78i196033 class='container-fluid'> <a class='navbar-brand' href='/'>TaskFlow</a>}}

If you look at the HTML of any page, you’ll notice odd attributes, like b dash, followed by ten letters and numbers. Here’s the real start of TaskFlow’s header. They come from a feature called CSS isolation. The template includes a file called `_Layout.cshtml.css`, next to the layout. Its rules should apply only to the layout’s elements. So when the app is built, ASP.NET Core gives every element in the layout this extra attribute, and rewrites the CSS rules to match only elements that have it.

The result is the TaskFlow dot `styles.css` file you saw in the network list. You don’t need to do anything with this. It’s just good to know what those attributes are, so they don’t worry you. For TaskFlow, I’ll put my own CSS in `wwwroot/css/site.css`, as you did in Chapter 13.

## Bootstrap {: data-t="3462" }

### Bootstrap classes you’ll see in TaskFlow

{{picture 17-057-0 | Bootstrap classes you’ll see in TaskFlow. container centres the content, with a sensible maximum width navbar ... the menu bar, which folds away on small screens btn btn-primary btn-sm a button (or a link that looks like one): blue, small table a tidy table, with lines between rows alert alert-success a coloured message box (green: success, red: danger) badge text-bg-danger a small coloured label, like 'Overdue' form…}}

The template uses Bootstrap, so TaskFlow will too. Bootstrap is a large CSS file with ready-made classes. You add a class to an element, and it gets a finished look. You wrote all your CSS by hand in Chapters 13 and 14, which is the best way to learn. Bootstrap is a shortcut that many real projects use. Container centres the content. Navbar and its friends make the menu bar. BTN makes a button. BTN primary makes it blue, and BTNSM makes it small.

You can put these classes on a link too, so that it looks like a button. Table gives a tidy table. Alert makes a coloured message box: alert success is green, and alert danger is red. Badge makes a small label. Text BG danger makes it red with white text, which TaskFlow uses for overdue. And form control and form select style form fields, while MB three adds a margin at the bottom. You don’t need to learn Bootstrap by heart. Its documentation, at get `bootstrap.com`, has examples you can copy. The link is in your resources.

## Guided exercise 1 {: data-t="3550" }

### Guided exercise 1: TaskFlow’s menu and About page

{{picture 17-058-0 | Guided exercise 1: TaskFlow’s menu and About page. Add an About page, and put TaskFlow's own links in the menu 1 action (About), 1 view (Views/Home/About.cshtml), and 3 links in _Layout.cshtml: Home, My tasks, About.}}

Time for the first guided exercise.

<details class="answer" markdown="1"><summary>Show the answer</summary>

The finished code is in this chapter’s code folder, in the TaskFlow project. Step one: in home controller, add an action called About, that returns View. Step two: create the view, `Views/Home/About.cshtml`, with a title in `ViewData`, an h one, and a short paragraph about TaskFlow. Step three: in the layout, replace the Privacy link in the menu with two links, My tasks, pointing to the tasks controller’s Index, and About, pointing to the home controller’s About. Use tag helpers, not typed addresses.

Then stop the app, with Control and C, run it again, and test every link. Here’s what I did, and what happened.

</details>

### Step 1: the About action

{{code 17/TaskFlow/Controllers/HomeController.cs 14-23}}

Step one. Here’s the About action, below Privacy. A comment, with the address it answers, which is a helpful habit. Then a public method returning `IActionResult`, which returns View. Because the method is called About, View will look for `Views/Home/About.cshtml`.

### Step 2: Views/Home/About.cshtml

{{code 17/TaskFlow/Views/Home/About.cshtml 1-8}}

Step two: the view. A code block that sets the title to About. An h one. And two paragraphs. Honest ones: at this stage, TaskFlow keeps its tasks in the server’s memory, so they disappear when the app stops. There’s no `@model` line, because this page doesn’t need any data.

### Step 3: the menu in _Layout.cshtml

{{code 17/TaskFlow/Views/Shared/_Layout.cshtml 22-35}}

Step three: the menu, in the layout. Three list items, each with a link. Home: home controller, Index. My tasks: the tasks controller, Index. And About: home controller, About. I put each link’s tag helpers on a second line, to keep the lines short. The template’s links also had `asp-area` equals empty quotes. Areas are a way of splitting very large apps into sections, and empty means no area, which is the normal case, so I removed it from these links. It makes no difference to the result.

### Checking the result: the menu’s real HTML

{{picture 17-062-0 | Checking the result: the menu’s real HTML. Real output - .NET SDK 10.0.114 - the menu, as Chromium received it $ # TaskFlow's menu, after the change <UL b-0q78196033 class='navbar-nav flex-grow-1'> <Li b-0q78196033 class='nav-item'> <a class='nav-Link text-dark' href='/'>Home</a> </li> <Li b-0q78196033 class='nav-item'> <a class='nav-Link text-dark' href='/Tasks'>My tasks</a> </li> <Li b-0q78196033 class='nav-item'> …}}

And here’s the menu’s real HTML, as the browser received it. The tag helpers produced three H refs: slash, `/Tasks`, and `/Home/About`. One warning: tag helpers don’t check that the controller really exists. I tested it: a link with `asp-controller` equals Nope, a controller that doesn’t exist, became H ref equals `/Nope`, with no error at all. Clicking it gives a 404. So after changing the menu, click every link.

### The About page

{{picture 17-063-0 | The About page. e e localhost:5135/Home/About TaskFlow Home My tasks About About TaskFlow TaskFlow is the project we build together in this course. So far it is an ASP.NET Core MVC application that lists, shows and adds tasks. The tasks live in the server's memory, so they disappear when the app stops. © 2026 - TaskFlow - Privacy - built in Chapter 17}}

And the About page, in Chromium. The new menu, with Home, My tasks, and About. The heading and paragraphs from `About.cshtml`. The footer, from the layout. And in the tab, the title: About, dash, TaskFlow. Exercise one is done.
