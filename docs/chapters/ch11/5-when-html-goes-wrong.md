---
chapter: 11
lesson: 5
---

# When HTML goes wrong

### A page full of mistakes

{{code 11/Forgiving/index.html 1-16}}

What happens when HTML has mistakes? C# would refuse to build. Browsers are different. Here’s a page called Forgiving, with four mistakes I’ve made on purpose. Can you spot them?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/Forgiving/index.html 1-16}}

{{code 11/Forgiving/index.html 1-16}}

Line 8: the h1 is never closed. Line 9: the strong is never closed. Line 10: the tags close in the wrong order: strong closes before em, but em was opened last. And lines 12 and 13: the list items have no closing tags. That last one is actually allowed by the HTML rules, but it’s easy to get wrong, so it’s best to always close them.

</details>

### The browser guesses

{{picture 11-059-0 | The browser guesses. e e file:///.../Forgiving/index.html Menu Coffee is hot. Tea is cheap. e Cake e Scone}}

The real screenshot. There’s no error message. The browser never refuses a page. Instead, it guesses what you meant. But look at the result: everything is huge and bold. Because the h1 was never closed, the browser decided that all the rest of the page was inside the heading.

### What the browser actually built

{{picture 11-060-0 | What the browser actually built. Real output - document.body.innerHTML from Chromium (blank lines removed) $ # the DOM the browser built from the page, read back with JavaScript <h1>Menu <p>Coffee is <strong>hot.</strong></p><strong> </strong><p><strong>Tea is <em>cheap</em></strong>.</p> <uL> <Li>Cake </Li><Li>Scone </li></ul> </h1>}}

We can ask the browser what tree it actually built, by reading back the page’s HTML from the DOM. This is real output from Chromium. Look at the end: the closing h1 is at the very bottom. Everything is inside the heading. The browser also invented closing tags: a closing strong after hot, and extra empty strong elements to repair the wrong order. It even closed the list items for you. Browsers all follow the same official repair rules, so they guess consistently.

But the guess is rarely what you wanted. This is why HTML mistakes are sneaky. Nothing tells you something is wrong. The page just looks odd, or worse, looks fine to you, but is confusing for a screen reader or a search engine. So you need a tool that tells you about mistakes, like the C# compiler does.

### A validator finds the mistakes

{{picture 11-061-0 | A validator finds the mistakes. Real output - html-validate 9.7.1 (path shortened, help links omitted) $ html-validate index.html 8:4 error Unclosed element '<h1>' close-order 9:4 error <p> element is not permitted as content under <h1> eLement-permitted-content 9:17 error Unclosed element '<strong>' close-order 10:14 error Unclosed element '<em>' close-order 10:23 error End tag '</strong>' seen but there were open e…}}

A validator is a program that checks HTML against the rules. This is a free one called html validate, which you can install with npm, the JavaScript package tool you’ll meet in Chapter 15. Here’s its real output for the Forgiving page. I’ve left out seven of the 14 lines, which are knock-on effects of the same mistakes, to make it readable. Line 8, column four: unclosed element h1. Line 9: a p isn’t allowed inside an h1, and the strong is unclosed.

Line 10: the em is unclosed, and strong was closed while other elements were still open. And 12 and 13: list items closed implicitly, meaning without a closing tag. This validator is strict about that by default, which is a good habit to follow. You don’t have to install anything to validate a page, though. The W3C, the organisation that looks after web standards, has a free online checker at validator dot `w3.org`, where you can upload a file or paste your HTML. Validate every page you write, at least until the rules feel natural.

### The fixed page

{{picture 11-062-0 | The fixed page. e e file:///.../ForgivingFixed/index.html Menu Coffee is hot. Tea is cheap. + Cake + Scone}}

And here’s the fixed version, ForgivingFixed, with every element closed in the right order. The validator now reports no problems, and the page looks as intended: one heading, two paragraphs, and a list. The rule to remember: every element you open, you close, in reverse order. Last opened, first closed.

### Seeing a page’s HTML in the browser

{{picture 11-063-0 | Seeing a page’s HTML in the browser. View source right-click the page > View page source (Ctrl+U): the HTML exactly as the file was sent Inspect right-click an element > Inspect (F12): the developer tools open Elements panel the live DOM tree the browser built; click to expand elements Hover hovering over an element in the tree highlights it on the page Try changes double-click text to edit it; changes vanish on refr…}}

Every desktop browser has built-in tools to look at a page’s HTML. This screen describes them in Chrome and Edge; Firefox and Safari have the same ideas with slightly different names. View page source, with a right-click or Control and U, shows the HTML exactly as it arrived. You can do this on any website, which is a great way to learn. Inspect, with a right-click on any element, or F12 opens the developer tools.

The Elements panel shows the live DOM: the tree the browser actually built, including its repairs, just like the output you saw a moment ago. Hovering over an element in that tree highlights it on the page, which is a quick way to see where something is. And you can even double-click text, or attributes, to change them and see the effect immediately. The changes only exist in your browser, and disappear when you refresh. You’ll use these tools constantly from now on, especially with CSS and JavaScript.

### Questions beginners often ask

{{picture 11-064-0 | Questions beginners often ask. Lowercase: <p>, not <P>. Both work, but lowercase is Upper or lower case tags? the convention Do attributes need quotes? Not always, but always use double quotes anyway <br> or <br />? Both are valid. This course uses <br> Why does my page look so plain? That's normal: looks come from CSS, in Chapter 13 Not for HTML files. ASP.NET Core will be your server Do! need a server? from Chapter…}}

Here are some questions beginners often ask at this point. Upper or lower case tags? Browsers accept both, but the convention is lowercase, so use lowercase. Do attribute values need quotes? Not always, technically. But values with spaces break without them, so always use double quotes, and you’ll never have to think about it. Br, or br with a /before the greater-than sign? Both are valid in modern HTML. The /is an older style you’ll see in many pages.

This course leaves it out. Why does my page look so plain? That’s completely normal. The browser’s default style is deliberately simple. The look comes from CSS, in Chapter 13. And do I need a web server? Not for plain HTML files: the browser opens them from your disk. From Chapter 16 ASP.NET Core will be your web server, and it will create pages for you.

## Guided exercise 1 {: data-t="3295" }

### Exercise 1: an About me page

{{picture 11-065-0 | Exercise 1: an About me page. Skeleton doctype, html lang, head with charset, viewport and title, body Heading an hi with your name, and a paragraph with two strong words Lists an h2 and a ul of things you like; an h2 and an ol of goals Link a paragraph with a link to a website you find useful Check open it in a browser, and validate it}}

Guided exercise one: an About me page. You can use your real details, or invent a character. Start with the full skeleton: doctype, html with lang, a head with charset, viewport, and a title, and a body. Try writing it from memory first. Add an h1 with your name, and a paragraph that uses strong for two important words. Then an h2 called Things I like, with an unordered list. And another h2, My goals this year, with an ordered list. End with a paragraph containing a link to a website you find useful, with good link text. Open it in a browser, and if you can, validate it.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/AboutMe/index.html 9-24}}

Here’s one answer, for an invented learner called Sam. The heading and the paragraph, with C# and ASP.NET Core marked as strong. An unordered list of likes, and an ordered list of goals, each under an h2.

{{code 11/AboutMe/index.html 13-28}}

And a link to MDN, whose link text says exactly where it goes. The validator reports no problems for this file.

</details>

### Exercise 1, in the browser

{{picture 11-068-0 | Exercise 1, in the browser. e e file:///.../AboutMe/index.html Hi, I'm Sam I'm learning to build web applications with C# and ASP.NET Core. Things I like + Hiking + Board games + Good coffee My goals this year 1. Finish this course 2. Build TaskFlow 3. Publish my first website Find out more about the web at MDN Web Docs}}

And the real screenshot. If yours looks similar, with a big heading, bullets, and numbers, you’ve written a complete, valid web page from scratch.

## Guided exercise 2 {: data-t="3408" }

### Exercise 2: a recipe page

{{picture 11-069-0 | Exercise 2: a recipe page. Heading and picture an h1 with the recipe's name, and an img with good alt text Summary a paragraph: how many it serves, and how long it takes (in strong) an h2 andaul Ingredients Method an h2 and an ol, one step per li Image file put the picture in an images folder next to the page}}

Guided exercise two: a recipe page. Choose any recipe you like. An h1 with the recipe’s name, and an image with good alt text. You can use the cake picture from this chapter’s code, or any picture you’re allowed to use. A paragraph saying how many it serves, and how long it takes. An Ingredients heading, with an unordered list, because the order of ingredients doesn’t matter. And a Method heading, with an ordered list, because the steps do have an order. Put the image in a folder called images, next to the page, and use a relative path.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 11/Recipe/index.html 3-18}}

Here’s one answer: a simple sponge cake. The image, with its relative path into the images folder, its size, and alt text that describes the picture.

{{code 11/Recipe/index.html 13-28}}

The ingredients as a ul, and the method as an ol. Notice the non-breaking space in 180 degrees, so the number and the unit stay together.

</details>

### Exercise 2, in the browser

{{picture 11-072-0 | Exercise 2, in the browser. e e file:///.../Recipe/index.html l =a Serves 8 - Takes about 45 minutes. Ingredients . 200 g flour . 200 g sugar . 200 g butter . 4 eggs Method 1. Heat the oven to 180 °C. 2. Beat the butter and sugar until pale. 3. Add the eggs one at a time, then fold in the flour. 4. Bake for 25 minutes.}}

The real screenshot, scrolled down a little to show the lists. The ingredients have bullets, and the method’s four steps are numbered.

## Guided exercise 3 {: data-t="3510" }

### Exercise 3: TaskFlow’s task list, as a page

{{picture 11-073-0 | Exercise 3: TaskFlow’s task list, as a page. Header TaskFlow as the h1, and a nav with three links Main an h2, My tasks, and a table with a caption Columns Done, Title, Priority, Due, as th with scope='col' Rows the four open tasks from Chapter 10's TaskQueries output Footer a small note}}

Guided exercise three: a first look at a TaskFlow page. In Chapter 10 the TaskQueries program printed four open tasks in the terminal. Now, write them as a web page, by hand. A header, with TaskFlow as the h1, and a nav with links for My tasks, Projects, and Sign out. A main element, with an h2 called My tasks, and a table with a caption. Four columns: Done, Title, Priority, and Due. One row for each of the four open tasks. Mark the overdue dates with the mark element. And a footer with a small note.

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The header and nav. Only the first link goes anywhere yet. The others use a hash on its own, which is a common placeholder for links that don’t have a page yet.

{{code 11/TaskListPage/index.html 5-20}}

The table: a caption, header cells with scope, and one row per task.

{{code 11/TaskListPage/index.html 34-49}}

And each overdue date is wrapped in mark.

</details>

### Exercise 3, in the browser

{{picture 11-077-0 | Exercise 3, in the browser. e e file:///.../TaskListPage/index.html TaskFlow M My tasks | Projects | Sign out y_ tasks | Projects | Sign out My tasks 4 open tasks, 2 overdue Done Title Due |Priority 0 |Write report High (02 Nov (overdue) 0 ‘Call supplier High 05 Nov (1 [Renew licence [Medium (03 Nov (overdue) U no due date Plan team lunch |Low TaskFlow - a static preview, built in Chapter 11}}

The real screenshot: TaskFlow’s first web page. The four tasks, with the overdue dates highlighted in yellow. There’s an obvious problem, though: this list is typed by hand. If a task changes, someone has to edit the HTML. In Chapter 17, your C# code will create this HTML automatically, from TaskItem objects like the ones in Chapter 10. ASP.NET Core takes a template, very much like this page, and fills in the rows. That’s what a web application is: a program that writes HTML.

### From hand-written HTML to TaskFlow

{{picture 11-078-0 | From hand-written HTML to TaskFlow. fillin oduc: Finished HTML TaskItem objects A pagetemplate p sent to the browser C#, from Chapter 10 HTML with gaps for the data}}

Here’s that idea as a picture, because it’s the core of everything from Chapter 16 onwards. On the left, TaskItem objects in C#, like the ones you built in Chapter 10. Later, they’ll come from a database. In the middle, a template: the HTML you just wrote, but with gaps where the task data goes. ASP.NET Core’s templates are called Razor pages and views. And on the right, the finished HTML, with a real row for every task, which is sent to the browser.

The browser never sees any C#. It only ever receives HTML, exactly like the pages in this chapter. That’s why learning HTML properly matters so much for a C# web developer.
