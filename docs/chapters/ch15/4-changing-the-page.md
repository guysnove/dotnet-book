---
chapter: 15
lesson: 4
---

# Changing the page

## Errors {: data-t="3023" }

### Errors: throw, try and catch

{{code 15/Errors/errors.js 1-16}}

Errors work very much like exceptions in C#. Lines 2 to 8: a function that converts text to a quantity. `Number.isInteger` checks for a whole number. If the value isn’t a whole number of at least one, throw new Error, with a message. Exactly like throwing an exception in C#. And lines 10 to 16 try three inputs. Try, and catch, which receives the error. `error.message` is the text.

{{picture 15-072-0 | Errors: throw, try and catch. Terminal real output - Node.js 22.23.4; $ node errors.js; Quantity: 2; Problem: "zero" is not a valid quantity; Problem: "1.5" is not a valid quantity}}

The real output: quantity two. Then, zero, written as a word, is not a valid quantity. And 1.5 is not a valid quantity either. Notice that catch in JavaScript has no exception types to choose from: it catches every error, so you check the error yourself, if you need to.

### Reading real error messages

{{picture 15-073-0 | Reading real error messages. Real output - Node.js 22.23.4; $ node typeerror.js; undefined; Errors/typeerror.js:3; console.log(order.size.toUpperCase()); TypeError: Cannot read properties of undefined (reading 'toUpperCase'); at Object.<anonymous> (Errors/typeerror.js:3:24); (7 more Lines inside Node.js itself)}}

When an error isn’t caught, the program stops and prints a message. Learning to read these quickly is one of the most useful skills in JavaScript. Here are the two you’ll meet most often, for real. The first program reads `order.size`, which doesn’t exist. That printed undefined, with no error. Then it called `toUpperCase` on it. Type error: cannot read properties of undefined, reading to upper case. In plain words: you tried to use something on a value that was undefined. Read it from the end: the problem happened while reading to upper case, and the thing before the dot, `order.size`, was undefined. The file and line, `typeerror.js`, line 3, are on the first line of the message.

{{picture 15-074-0 | Reading real error messages. Real output - Node.js 22.23.4; $ node referenceerror.js; Errors/referenceerror.js:2; console.log(totl); ReferenceError: totl is not defined; at Object.<anonymous> (Errors/referenceerror.js:2:13); (7 more Lines inside Node.js itself)}}

The second: `ReferenceError`: totl is not defined. A typing mistake: the variable is called total. In C#, the compiler would have caught this immediately. Here, it’s only found when the line runs. Every error message has the same parts: the type of error, a description, and where it happened. The rest of the lines, which I’ve shortened here, point inside Node itself, and you can usually ignore them. The same messages appear in the browser’s console, in red, when a page’s script fails.

### Three more messages you’ll meet

{{picture 15-075-0 | Three more messages you’ll meet. Real output - Node.js 22.23.4; $ node not-a-function.js; ErrorZoo/not-a-function.js:2; menu.add("Cake"); TypeError: menu.add is not a function; at Object.<anonymous> (ErrorZoo/not-a-function.js:2:6); (7 more Lines inside Node.js itself)}}

Three more error messages that every beginner meets, all really produced. `menu.add` is not a function. The array has no method called add: in JavaScript, it’s push. Not a function usually means a misspelled method name, or a method from another language. C#’s List has Add, so this one is very likely for you.

{{picture 15-076-0 | Three more messages you’ll meet. Real output - Node.js 22.23.4; $ node no-document.js; ErrorZoo/no-document.js:2; const title = document.querySelector("h1"); ReferenceError: document is not defined; at Object.<anonymous> (ErrorZoo/no-document.js:2:15); (7 more Lines inside Node.js itself)}}

Syntax error: unexpected end of input. This file is missing a closing curly brace, so the file ended while Node was still inside the function. A syntax error is found before any line runs, and nothing at all runs. VS Code shows these with a red underline as you type, so look for it.

### Your JavaScript toolbox so far

{{picture 15-077-0 | Your JavaScript toolbox so far. const and let; number, string, boolean, null, undefined; arrays and Values objects; and if, else, switch; for, for...of, while; truthy and falsy; and Logic}}

And document is not defined. The line is perfectly fine in a browser, but Node has no web page, so there’s no document. If you see this, you’re running browser code in the wrong place.

{{picture 15-078-0 | Your JavaScript toolbox so far. Values; Logic; Functions; Data; Errors; const and let; number, string, boolean, null, undefined; arrays and objects; and if, else, switch; for, for...of, while; truthy and falsy; and; function name() arrow functions, defaults, functions passed as values; map, filter, find, reduce, sort; spread destructuring; JSON; Date; throw, try, catch; reading TypeError, ReferenceError and}}

Before we move into the browser, here’s your JavaScript toolbox so far. That’s the whole core of the language. Values: const and let, the basic types, arrays, and objects. Logic: `===`, if, switch, the loops, truthy and falsy, and the two operators for missing values. Functions, in both styles, with defaults, and passed around as values. Working with data: the array methods, spread, destructuring, JSON, and dates. And errors: throwing, catching, and reading the messages. Everything else in this chapter uses these tools, to work with web pages.

## Check yourself {: data-t="3300" }

### PREDICT THE OUTPUT - 10F 3

{{picture 15-079-0 | PREDICT THE OUTPUT - 10F 3. What does console.log("3" + 4 + 5) print? 12 345 "39" An error}}

Let’s check your understanding, with three predictions. All of them were really run, in `predict.js`, in your code folder. First: what does the text three, plus four, plus five print?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 15-079-1 | PREDICT THE OUTPUT -10F 3. 12; "39"; What does console.log("3" + 4 + 5) print? An error; Left to right: "3" + 4is "34" (text), then "34" + 5 is "345".}}

{{picture 15-079-2 | PREDICT THE OUTPUT - 2 OF 3. A picture. The text of the lesson describes it.}}

B: three, four, five. Plus is worked out from left to right. The text three plus four is the text 34. Then the text 34 plus five is 345. The real output was 345.

</details>

### PREDICT THE OUTPUT - 2 OF 3

{{picture 15-080-0 | PREDICT THE OUTPUT - 2 OF 3. A picture. The text of the lesson describes it.}}

Second: three, plus four, plus the text five. Same three values, in a different order. C: 75. This time three plus four are both numbers, so that’s seven. Then seven plus the text five joins them: 75. The real output: 75. The order matters.

### PREDICT THE OUTPUT - 3 OF 3

{{picture 15-081-0 | PREDICT THE OUTPUT - 3 OF 3. A picture. The text of the lesson describes it.}}

{{picture 15-081-2 | PREDICT THE OUTPUT - 3 OF 3. const list = [3, 1, 10, 2]; list.sort(); What is list now? 10] 3, 2,11; [1, 10, 2, 3] An error: sort needs a function; With no function, sort compares the items as text: "10" comes before "2". Use list.sort((a, b) for numbers.}}

And third. An array with three, one, ten, and two. Sort it. What’s in it now? C. One, ten, two, three. That surprises almost everyone. Without a function, sort compares the items as text, and as text, one zero comes before two, just as a word starting with b comes before one starting with c. To sort numbers, pass a comparing function: a, b, arrow, a minus b. There are more predictions in `predict.js`, and their real answers are in your practice materials.

!!! tip "A good place to pause"
    You now know the JavaScript language itself. From here on, you use it to change web pages, which is a new subject. This is a good moment to end today’s study session.

## JavaScript in the page {: data-t="3414" }

### FirstScript: index.html

{{code 15/FirstScript/index.html 1-16}}

Now, JavaScript in a web page, which is what it was made for. Here’s a small page, with one new line. Line 8: a script element. Src gives the path to the JavaScript file, like href for a stylesheet. And the word defer, which is very important. It means: download the script now, but don’t run it until the whole page has been read. You’ll see what happens without it in a moment. Line 12: a paragraph with the id greeting. The script will change its text.

### FirstScript: script.js

{{code 15/FirstScript/script.js 1-12}}

And here’s `script.js`. Line 3: new Date creates an object for the current date and time, and get hours gives the hour, from 0 to 23, on the visitor’s own clock. Line 4 is the key to everything in this half of the chapter. Document is the web page. Query selector finds the first element that matches a CSS selector: here, `#greeting`, the element with the id greeting. You know selectors from Chapter 13, so you already know how to find any element.

Lines 6 to 10: if it’s before 12 set the paragraph’s text content to a morning message. Otherwise, an afternoon message. `textContent` is the text inside an element, and changing it changes the page, immediately. And lines 1 and 12 log messages to the console.

### The page, with its script

{{picture 15-084-0 | The page, with its script. Screenshot. localhost:5090/FirstScript/ Chromium; Sunny Café; Good morning! Fresh croissants are ready.}}

Here’s the real result. The HTML says good day, but the page shows: Good morning! Fresh croissants are ready. When I took this screenshot, the computer’s clock said 1 o’clock, on the 24-hour clock. That’s before 12, so the script chose the morning message. The two console messages, which visitors never see, were: The script is running. And: It is 1 o’clock, so the greeting is: Good morning! Fresh croissants are ready.. This kind of message is how you follow what your code is doing.

### Without defer: the script runs too early

{{picture 15-085-0 | Without defer: the script runs too early. Real output: the browser's console, for TooEarly/index.html; $ # the same script, in the head, without defer; The script is running; Uncaught TypeError: Cannot set properties of null (setting ''textContent'); $ # the paragraph still says; Good day!}}

Now the same script, in the same place in the head, but without the word defer. Here’s what the console really showed: the first message, the script is running. Then an error: cannot set properties of null, setting text content. And the paragraph still said: good day. What happened? Without defer, the browser runs the script the moment it reaches the script element, in the head, before it has read the body. So query selector looked for hash greeting, found nothing, and returned null.

And you can’t set the text of null. This is one of the most common JavaScript mistakes of all. The fix is to add defer, or to put the script element at the very end of the body. Defer is the modern choice. And notice the error message: null, setting text content. Whenever you see null near query selector, check two things: does the element exist yet, and is the selector spelled correctly?

## The DOM {: data-t="3625" }

### The DOM: the page as objects

{{picture 15-086-0 | The DOM: the page as objects. A picture. The text of the lesson describes it.}}

When the browser reads your HTML, it builds a tree of objects in memory, one for each element. This is called the DOM: the Document Object Model. Each element becomes an object, with properties and methods. JavaScript changes the page by changing these objects, and the browser redraws the screen to match. The HTML file itself never changes. Here are the operations you’ll use most. Query selector and query selector all find elements. `textContent` reads or changes their text. `classList` adds and removes classes, which lets CSS do the styling. Create element makes a new element, and append puts it into the page. Let’s see them all at once.

### Dom: script.js

{{code 15/Dom/script.js 2-16}}

This page has a heading, a note, an empty list with the id cakes, and an empty paragraph with the id count. The script fills them in. Lines 4 and 5 find the list, by its id, and the note, by its class, with `.note`. Lines 8 to 12: for each cake, create a new li element, set its text, and append it to the list. Line 15 fills the count paragraph. And line 16 adds the class highlight to the note.

The stylesheet already has a highlight rule, with a background and a coloured border, so the note’s look changes without any styles in the JavaScript. That’s the clean way: JavaScript changes classes, and CSS decides how they look.

### The result

{{picture 15-088-0 | The result. Screenshot. localhost:5090/Dom/ Chromium; Today's cakes; Baked fresh this morning. Sponge Lemon tart Carrot cake; 3 cakes today}}

{{picture 15-088-1 | Question: Which finds the element <p id="total">? A) document.querySelector("total"). B) document.querySelector("#total"). C) document.querySelector(".total"). D) document.getElement(total).}}

The real page: the note has the highlight style, the list has three cakes, and the count says three cakes today. None of those words were in the HTML’s list. Afterwards, I asked the browser for the HTML of the main element, as it is now, in the DOM. The list now contains three li elements, and the note’s class attribute says note highlight. The console showed: 3 li elements added, and note highlight. In the developer tools’ Elements panel, you can watch these changes happen live: the DOM, not the original file.

### QUICK CHECK - 10F 2

{{picture 15-089-0 | Question: Which finds the element <p id="total">? A) document.querySelector("total"). B) document.querySelector("#total"). C) document.querySelector(".total"). D) document.getElement(total). Note: querySelector takes a CSS selector: # for an id,. for a class.}}

A quick check on the DOM. Which line finds the paragraph with the id total?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. Hash total. `querySelector` takes a CSS selector, so an id needs a hash, and a class needs a dot. A would look for an element called total, and return null.

</details>

### QUICK CHECK - 2 OF 2

{{picture 15-090-0 | Question: Your script runs list.append(item) but the page doesn't change. The console shows no error. What's most likely? A) append doesn't exist. B) item was created with createElement but given no text. C) The browser needs a refresh after every change. D) JavaScript can't change lists. Note: An empty li is added, but it's invisible. Log it, or look in the Elements panel.}}

And a debugging question. Your script appends an item to a list, but the page doesn’t seem to change, and there’s no error. What’s most likely? B. The item was created but never given any text, so an empty li was added, which you can’t see. Check with `console.log`, or look in the Elements panel, where the empty li would be visible. The page never needs a refresh to show DOM changes.
