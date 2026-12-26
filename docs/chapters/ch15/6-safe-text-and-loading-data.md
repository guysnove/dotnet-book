---
chapter: 15
lesson: 6
---

# Safe text, and loading data

## Safe text {: data-t="4618" }

### SafeText: textContent or innerHTML?

{{code 15/SafeText/script.js 1-14}}

Before we go further, a security lesson that every web developer must know. There are two common ways to put text into an element: `textContent`, which you’ve used, and `innerHTML`. They look similar, but they’re very different. Line 2: imagine a visitor typed this into a review form. It’s text, but it contains HTML: an image tag, with an on error attribute containing some code. Here, the code just calls a harmless function, show warning, to prove that it ran. Line 5 puts the review into the page with `textContent`. Line 8 puts the same review into the page with `innerHTML`.

### The visitor’s code ran

{{picture 15-110-0 | The visitor’s code ran. Screenshot. localhost:5090/SafeText/ Chromium; Reviews; Shown with textContent Great cake! <img src="x.png" onerror="showWarning()"> Shown with innerHTML; Great cake! The visitor's code just ran on this page!}}

The real result. With `textContent`, the review is shown exactly as it was typed, angle brackets and all. It’s just text. Nothing runs. With `innerHTML`, the browser treated the text as HTML. It created a real image element, which I counted: 1. The image failed to load, so its on error code ran. And the warning paragraph now says: The visitor’s code just ran on this page! On a real site, that code could have been anything: reading other visitors’ details, or sending them to a fake login page.

This attack is called cross-site scripting, often written XSS, and it’s one of the most common security problems on the web. So here’s the rule: to show text that came from a person, or from a server, always use `textContent`. Use `innerHTML` only for HTML you wrote yourself. You’ll learn more about this in Chapter 27, on security.

## Loading data {: data-t="4742" }

### FetchMenu: fetch, async and await

{{code 15/FetchMenu/script.js 1-16}}

Now, loading data from a server. This page shows the café’s menu, which is stored in a separate file, `menu.json`, containing an array of four items. The script asks the server for it. Line 4: fetch, with the address of the file. Fetch sends a request to the server, like the browser does for a page, and gives back the response. But that takes time: the server might be on the other side of the world. So fetch doesn’t make the page wait. And the word await means:

<details class="answer" markdown="1"><summary>Show the answer</summary>

Await can only be used inside a function marked async, as on line 1. C# has async and await too, with the same meaning, and you’ll use them in ASP.NET Core. Lines 5 to 7: if the response isn’t ok, for example a 404, not found, throw an error. Line 8: await `response.json` reads the body, and turns the JSON into a JavaScript array.

{{code 15/FetchMenu/script.js 9-24}}

Lines 10 to 16 build the list, with text content, of course. And lines 17 to 20: if anything fails, show a friendly message to the visitor, and the real error in the console, for the developer. And lines 23 and 24: call `loadMenu`, then log a message. Which do you think appears first: the menu, or that message?

</details>

### The menu, from the server

{{picture 15-113-0 | The menu, from the server. Screenshot. localhost:5090/FetchMenu/ Chromium served by ServeHere; Menu; 4 items; Coffee: €2.20; Tea: €1.80; Lemon tart: €3.50 Carrot cake: €3.75}}

Here’s the real page, served by ServeHere. The status says 4 items, and there are the four items, with prices formatted to two decimals. And the console showed only one message: loadMenu() has been called, but the menu has not arrived yet. It was printed straight away, because load menu paused at await, and the rest of the script carried on. The menu arrived a moment later. This waiting without blocking is called asynchronous code, and it’s how the web stays responsive.

### QUICK CHECK

{{picture 15-114-0 | Question: Why does await need the function to be marked async? A) It makes the code run faster. B) So JavaScript knows the function can pause and resume later. C) async downloads the file. D) It doesn't: await works anywhere in a classic script.}}

A quick check. Why does await need the function to be marked async?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 15-114-2 | Question: Why does await need the function to be marked async? A) It makes the code run faster. B) So JavaScript knows the function can pause and resume later. C) async downloads the file. D) It doesn't: await works anywhere in a classic script. Note: async marks a function that can pause at await; it then returns a promise.}}

B. Async tells JavaScript that this function can pause at an await, and carry on later, while the rest of the page keeps running. An async function always gives back a promise. In a classic script, await outside an async function is a syntax error. Inside a module, it’s allowed at the top level.

</details>

### What runs when: the order of events

{{code 15/Timing/timing.js 1-11}}

That order, the message before the menu, can be surprising, so let’s make it really clear with a tiny program. Line 1 logs start. Lines 3 to 5 ask for a function to run after a timer of 0 milliseconds. Lines 7 to 9 ask for a function to run when a promise finishes. A promise is what fetch gives back: a value that will arrive later. This one finishes immediately. And line 11 logs end of the script.

{{picture 15-116-0 | What runs when: the order of events. Terminal real output - Node.js 22.23.4; $ node timing.js; 1. start; 2. end of the script; 53. promise finished; 4. timer finished (after 0 ms!)}}

The real output: start, then end of the script, then promise finished, and only then, the timer, even though it was 0 milliseconds. Here’s why. JavaScript runs one thing at a time. It always finishes the current script first. Only then does it run the functions that are waiting: finished promises first, then timers, then events like clicks. That’s why a click listener never interrupts your code halfway through, and why code after fetch runs before the data arrives. And it’s why a very slow loop freezes the whole page: nothing else can run until it finishes.

### When the file doesn’t exist: a 404

{{picture 15-117-0 | When the file doesn’t exist: a 404. Real output: the browser's console, for FetchMissing (asks for old-menu.json); $ # the page asks for a file that isn't there; LoadMenu() has been called, but the menu has not arrived yet; Failed to load resource: the server responded with a status of 404 (Not Found); Error: The server answered 404; at LoadMenu; $ # the page says; Sorry, the menu could not be loaded.}}

What if the server is running, but the file doesn’t exist? This copy of the menu page asks for `old-menu.json`, which isn’t there. Here’s the real console. The browser’s own message: failed to load resource: the server responded with a status of 404 not found. Then our message, from the throw on line 6: the server answered 404. Here’s an important detail: fetch itself didn’t fail. It received a real answer from the server, a 404 answer. Fetch only fails when there’s no answer at all, like with the file page. That’s why the script checks `response.ok`, which is true only for success codes, in the two hundreds. Without that check, the script would try to read the error page as JSON.

And the visitor saw the same friendly message: sorry, the menu could not be loaded. Always handle both cases: no answer, and a bad answer.

### The same page, opened as a file

{{picture 15-118-0 | The same page, opened as a file. Real output: the browser's console, for FetchMenu/index.html opened with file://; $ # double-clicking index.html instead of using a server; Fetch API cannot load file://../FetchMenu/menu.json. URL scheme "file" is not supported. LoadMenu() has been called, but the menu has not arrived yet; TypeError: Failed to fetch; at LoadMenu (file://../FetchMenu/script.js:4:28); at file://../FetchMenu/script.js:23:1; # the page says; Sorry, the menu could not be Loaded.}}

And here’s why ServeHere exists. I opened the same page by double-clicking the file, so its address started with file colon, not with http. The real console: Fetch API cannot load the file. URL scheme file is not supported. Then type error: failed to fetch. And the page showed its friendly message: sorry, the menu could not be loaded. So the try and catch worked as intended: the visitor saw a polite message, and the developer saw the real reason in the console.

For security, browsers don’t let a page read files from your computer with fetch. It only works with pages from a web server. That’s why I wrote ServeHere: a tiny ASP.NET Core app. In the code folder, run dotnet run, `--project` ServeHere, then open localhost, port 5090, followed by the folder name. Press Control and C to stop it. In Chapter 17, your own ASP.NET Core application will serve its pages and JSON in exactly the same way.

## Modules {: data-t="5154" }

### Modules: splitting code into files

{{code 15/Modules/js/money.js 1-10}}

As scripts grow, you’ll want to split them into files, like classes in separate files in C#. Modern JavaScript does this with modules. Here’s `money.js`, a module with two money functions. Line 2 creates the euro formatter. But it isn’t exported, so it stays private to this file. Lines 4 and 8 start with the word export. Only exported things can be used by other files.

### Using a module: main.js

{{code 15/Modules/js/main.js 1-11}}

And `main.js` uses them. Line 1: import, the names in curly braces, from, and the path to the file, starting with `./`. It’s like a using directive in C#, but naming exactly what you need. Lines 6 to 10 use the imported functions: each price, and the price with 23% VAT, which is the standard rate in Ireland. And line 11 checks whether the private formatter, euros, is visible here. In the HTML, a module is loaded with `type="module"`, in the script element. Module scripts are deferred automatically, so no defer is needed.

### Modules, from a server and from a file

{{picture 15-121-0 | Modules, from a server and from a file. Real output: the page's list, and the browser's console; $ # from ServeHere: the List; Coffee: €2.20 (€2.71 with 23% VAT); Tea: €1.80 (€2.21 with 23% VAT); Lemon tart: €3.50 (€4.31 with 23% VAT); $ # from ServeHere: the console; typeof euros in main.js: undefined; $ # the same page opened as a file; Access to script at 'file://../Modules/js/main.js' from origin 'null' has been blocked by; CORS policy: Cross origin requests are only supported for protocol schemes: chrome, chrome-untrusted, data, http, https. … The picture shows more.}}

The real result, from ServeHere: three prices, with VAT. Two euros 20 is two euros 71 with VAT, rounded to the nearest cent. And the console said: typeof euros in `main.js`: undefined. The private formatter really is private. And opened as a file, the module didn’t load at all: blocked by CORS policy, which is a browser security rule. The list stayed empty. Like fetch, modules need a server. That’s one more reason to always test your pages through a server, even a tiny one like ServeHere.

## Sending data {: data-t="5286" }

### SendOrder: sending a form with fetch

{{code 15/SendOrder/script.js 1-16}}

Fetch can also send data to a server, without leaving the page. This form has a name and a drink. I added a small extra to ServeHere: if something is posted to `/echo`, it prints what it received, and replies with a little JSON. Line 4: the submit listener is an async function, so it can use await. Line 5: `preventDefault`, so the browser doesn’t send the form and load a new page itself. Line 6: `FormData` collects every named field of the form, exactly as the browser would send them, and `Object.fromEntries` turns that into a plain object, with name and drink.

Lines 9 to 13: fetch, with a second argument: the method, POST, a header saying the body is JSON, and the body itself, the object turned into JSON text.

{{code 15/SendOrder/script.js 6-21}}

Then read the JSON reply, show a message, and reset the form. And if anything fails, a polite message for the visitor.

### What the server received, and what the page showed

{{picture 15-124-0 | What the server received, and what the page showed. Real output: ServeHere's terminal, and the page; # ServeHere's terminal, after Send order; POST /echo received: {"name":"Ana","drink":"tea"}; # the page's status line; Sent! The server received 28 characters at 01:49:42. # the address afterwards}}

The browser typed Ana, chose tea, and pressed send order. Here’s what really appeared in ServeHere’s terminal: POST `/echo` received, and the JSON: name Ana, drink tea. The page showed the reply: sent! The server received 28 characters, and the time. Count them: the JSON text is 28 characters long. And the address was still the same page: no reload. This is how most modern web applications talk to their servers. In Chapter 26, you’ll build the server side of this properly, as a web API in ASP.NET Core, which receives JSON, checks it, and saves it.
