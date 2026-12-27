---
chapter: 15
lesson: 1
---

# First steps in JavaScript

## Why JavaScript? {: data-t="154" }

### Where we’re heading: a live total

{{picture 15-002-0 | Where we’re heading: a live total. Screenshot. localhost:5090/SunnyCafe/order.html Your drink; Drink Coffee (€2.20); Small Large (+€0.50); Chromium the form's first part, and its total; Oat milk (+€0.30) Extra shot (+€0.60) How many? Total: €2.80}}

Here’s where we’re heading. This is Sunny Café’s order form, from the last three chapters, with about 50 lines of JavaScript added. Every time the customer changes something, the total updates immediately. Here, a small coffee with an extra shot: €2.80. I tested it with several orders, by really choosing the options in the browser. A large coffee with oat milk, three times: €9.00. Three small teas: €5.40. And if the quantity box is emptied, the page says “check the quantity”, instead of a nonsense number. Getting those numbers exactly right is harder than you might think, and later in the chapter, you’ll see the two real bugs that appeared on the way.

### ...and TaskFlow, working in the browser

{{picture 15-003-0 | ...and TaskFlow, working in the browser. Screenshot. localhost:5090/TaskList/ Chromium; TaskFlow; My tasks Projects Sign out; My tasks; New task Priority [Medium Due mm/dd/yyyy; Show only open tasks; 4 open tasks, 1 overdue; due 2026-11-02 Call supplier (High) due 2026-11-05; Renew licence (Medium) due 2026-11-03, overdue; Plan team lunch (Low); Order new cups (Low) due 2026-11-20; TaskFlow - a browser-only preview, built in Chapter 15}}

And here’s TaskFlow’s task list, which until now was a static page. Now you can type a new task and add it, tick tasks off, and show only open tasks. The summary line, four open tasks, one overdue, is calculated by JavaScript, from today’s date. It even remembers your tasks when you refresh the page, by saving them in the browser. From Chapter 17, TaskFlow gets a real server, written in C#, and later a database.

But the JavaScript skills from this chapter stay useful, because even with a server, small things like live totals and instant form checks are done in the browser.

### Three languages, three jobs

| Language | Its job |
| --- | --- |
| HTML | What things are: headings, paragraphs, forms, buttons. The content and its meaning. |
| CSS | How things look: colours, fonts, spacing, layout, dark mode. |
| JavaScript | What things do: react to clicks and typing, calculate, change the page, talk to servers. |

Every page in the browser is built from three languages, each with its own job. HTML says what things are: this is a heading, this is a form, this is a button. CSS says how things look. And JavaScript says what things do: what happens when someone clicks the button, or types in the box. Keeping them in separate files keeps each one simple. And there’s an important rule for accessibility: build the page so that its content and links work with HTML first, and use JavaScript to improve it. Then the page doesn’t fall apart completely if a script fails to load, on a slow train connection, for example.

### A short history, and an unfortunate name

- **1995:** created at Netscape, for their web browser, in a very short time.
- **Not Java:** the name was chosen for marketing. The two languages are unrelated.
- **ECMAScript:** the official standard; a new edition is published every year.
- **Everywhere:** every browser runs it, and Node.js runs it outside the browser.

A little history helps explain some of JavaScript’s odd corners. JavaScript was created in 1995 at a company called Netscape, which made one of the first popular web browsers. It was designed very quickly, and some early decisions, which you’ll meet today, couldn’t be changed later, because millions of web pages depended on them. Despite the name, JavaScript has nothing to do with the Java programming language. The name was chosen for marketing, because Java was fashionable at the time. Developers often joke that Java is to JavaScript what car is to carpet.

The language is officially standardised as ECMAScript, and a new edition comes out every year. Modern JavaScript, which is what you’ll learn, has added many improvements, like let, const, and arrow functions, that make it much nicer to write than in the early days. And today it runs everywhere: in every web browser, on phones and computers, and also outside the browser, thanks to a program called `Node.js`, which you’ll use in a moment.

### JavaScript compared with C#

|  | C# | JavaScript |
| --- | --- | --- |
| Runs | compiled with dotnet build, then run | read and run directly by the browser or Node |
| Types | declared: int, string, decimal… | not declared: the value decides |
| Variables | `int cups = 3; var cups = 3;` | `let cups = 3; const name = "Ana";` |
| Numbers | int, double, decimal | one number type (decimals are like double) |
| Equality | `==` | `===` (and a risky `==`) |
| Mistakes found | mostly when you build | mostly when the line runs |
| Same idea | if, for, while, switch, try/catch, { } and ; | if, for, while, switch, try/catch, { } and ; |

Here’s a first comparison with C#. Don’t try to remember it all now: each line comes back later in the chapter. C# is compiled: `dotnet build` checks the whole program and turns it into something the computer can run. JavaScript files are read and run directly, by the browser or by Node. In C#, every variable has a declared type. In JavaScript, you never write a type: the value decides it, and the same variable can hold a number now and text later. JavaScript has just one number type, which works like C#’s double.

That matters for money, as you’ll see. JavaScript has two equality operators. You’ll use the one with three equals signs, `===`, and learn why. And this is the biggest practical difference. The C# compiler finds many mistakes before the program even starts. JavaScript usually finds them only when the faulty line actually runs, which might be when a customer clicks a button. That’s why testing, the browser’s console, and a checking tool are so important. But much is the same: if, for, while, switch, try and catch, curly braces, and semicolons. You’ll feel at home quickly.

### The same job in C#...

{{code 15/CSharpTotal/Program.cs 1-15}}

To make the comparison concrete, here’s one small job written in both languages: the total for three large coffees with oat milk. First, C#, the way you’d write it after Chapter 9.

{{output 15/CSharpTotal}}

A dictionary of decimal prices, an array of the order’s parts, a quantity, a foreach loop that adds the prices, and an interpolated string with `F2` for two decimals. The real output: a total of nine euros.

### ...-and in JavaScript

{{code 15/JsTotal/total.js 1-11}}

And the same job in JavaScript. Line 2: an object instead of a dictionary, with prices in cents, because JavaScript has no decimal type. Line 3: an array, in square brackets. Line 4: no int, just const. Lines 6 to 9: `let` instead of `decimal`, and `for (const part of order)` instead of `foreach`. Square brackets look up a property by its name, like a dictionary. And line 11: a template literal with backticks, instead of a C# `$` string, and `toFixed(2)` instead of `F2`. The real output: exactly the same. Same idea, slightly different words. That’s most of what this chapter is about.

## Getting set up {: data-t="572" }

### What you need

| What you need | Why |
| --- | --- |
| A browser | Chrome, Edge or Firefox: each has a JavaScript console in its developer tools |
| VS Code | You already have it; it understands JavaScript with no extensions |
| Node.js (optional) | From nodejs.org: choose the LTS version. Runs .js files in a terminal |
| ServeHere | A tiny C# program in this chapter’s code folder that serves pages at localhost:5090 |

Here’s what you need for this chapter. A browser. Every desktop browser has a JavaScript console in its developer tools, where you can type JavaScript and see messages from your pages. VS Code, which you already have. It colours JavaScript, suggests names as you type, and underlines some mistakes, with no extensions needed. `Node.js`, which is optional. It’s a free program that runs JavaScript files in a terminal, just like `dotnet run` runs C#. I’ll use it for the first half of the chapter, because it lets us focus on the language, with clear output. Download it from `nodejs.org`, and choose the version marked LTS, which means long term support. I used version 22.

If you’d rather not install it, you can paste the same examples into the browser’s console instead. And ServeHere: a tiny C# web application, about 20 lines, in this chapter’s code folder. Some JavaScript features only work when a page comes from a web server, not from a file. ServeHere serves the chapter’s files at localhost, port 5090. You’ll see why it’s needed, and how to run it, later.

### The plan for this chapter

{{picture 15-011-0 | The plan for this chapter. The language Functions and data The DOM; variables, types, decisions, loops arrays, objects, JSON, errors finding and changing elements; Events Servers Real projects clicks, typing, forms, keys fetch, async, await, modules café total, TaskFlow, contact form}}

Here’s the plan. It’s a long chapter, so take breaks, and do the small try-it-yourself tasks as you go. First, the language itself, run with Node: variables, types, decisions, and loops, with the traps clearly marked. Then functions, arrays, objects, JSON, and errors. Then the browser: the DOM, to find and change elements. Events, to react to people. Servers: fetching and sending data, and splitting code into modules. And finally, real projects: the café’s live total, TaskFlow’s task list, a contact form, and a dark mode switch, plus a case study, and a debugging challenge.

## First steps {: data-t="716" }

### Your first JavaScript program

{{code 15/Hello/hello.js 1-3}}

Let’s write your first JavaScript program. In VS Code, make a folder, and a file called `hello.js`. Here it is: a comment, and two lines. Line 2: `console.log`. It’s JavaScript’s version of `Console.WriteLine`: it prints a message. Notice the lower case c. JavaScript names usually start with a lower case letter, unlike C#’s methods. Line 3 passes two things to `console.log`, separated by a comma: some text, and a calculation. `console.log` prints them both, with a space in between. To run it, open a terminal in that folder, and type `node hello.js`.

There’s no build step. Node reads the file and runs it, from top to bottom. And here’s the real output: a greeting from JavaScript, and the answer to two plus three, which is 5. That’s it: no class, no Main method, no project file. A JavaScript file just runs its lines in order.

### The browser’s console: JavaScript without any files

1. **Open it:** F12, then the Console tab (or Ctrl+Shift+J; Cmd+Option+J on a Mac).
2. **Type and press Enter:** `2 + 3` shows 5 at once. It’s a quick place to experiment.
3. **Your page’s messages:** console.log from a page’s script appears here.
4. **Errors appear here too:** in red, with the file name and line number.

There’s a second place to run JavaScript, which you already have: the browser’s console. Open the developer tools with F12, and click the Console tab. In Chrome and Edge, Control, Shift, and J opens it directly. On a Mac, Command, Option, and J. You can type JavaScript at the prompt, and press Enter. Type `2 + 3`, and it shows 5, immediately. It’s a perfect place to try a small idea, like the examples in this chapter.

When a page’s script calls `console.log`, the message appears here. Visitors never see it: it’s only for developers. And when a script fails, the error appears here, in red, with the file name and the line number. Whenever a page doesn’t do what you expect, the console is the first place to look. You’ll see real examples later.

## Variables {: data-t="857" }

### Variables: let and const

{{code 15/Variables/variables.js 1-16}}

Now variables. Here’s a file with the two ways to create a variable in modern JavaScript. Line 2: `let cups = 3`. The word `let` creates a variable whose value can change, and line 3 changes it: `cups = cups + 1`. Notice there’s no type: no `int`. JavaScript works out the type from the value. Line 7: `const cafeName`. The word `const` creates a name that can never be given a new value. It’s like readonly in C#.

Line 10 is commented out, because it would try to change it. And lines 13 to 16 show something C# would never allow. `price` starts as a number, 2.2. `typeof`, a JavaScript operator, says `number`. Then the same variable is given text, and `typeof` says `string`. The variable has no fixed type: only the value inside it does.

{{picture 15-015-0 | Variables: let and const. Terminal real output - Node.js 22.23.4; $ node variables.js; Cups sold: 4; Welcome to Sunny Café; 5 number; string}}

Here’s the real output: cups sold, four. Welcome to Sunny Café. Number. String.

### What happens if you change a const

{{picture 15-016-0 | What happens if you change a const. Real output - Node.js 22.23.4; $ node const-error.js; Variables/const-error.js:2; cafeName = "Rainy Café"; TypeError: Assignment to constant variable. at Object.<anonymous> (Variables/const-error.js:2:10); (7 more Lines inside Node.js itself)}}

And here’s what happens if you really try to change a const. This tiny file makes `cafeName` a const, then gives it a new value on line 2. The real output is an error: `TypeError: Assignment to constant variable.` Node shows the file and line number, line 2, and even points at the problem with a little arrow. Notice when the error happened: while the program was running, when Node reached line 2. In C#, the compiler would have refused to build the program.

In JavaScript, a mistake like this can sit unnoticed in a file until that line runs. Which is why the advice for beginners is simple: use const by default, for anything that doesn’t need to change, and let when it must. And don’t use var: it’s the old way of creating variables, before 2015, and it has confusing rules. You’ll still see it in older code and tutorials.

### Where a variable exists: blocks

{{code 15/Scope/scope.js 1-14}}

One more thing about let and const: where they exist. This is called scope. Lines 3 to 6: a const called message, created inside the curly braces of an if. It only exists inside that block, exactly like a variable inside a block in C#. Line 7 is commented out, because using message there would be a reference error. Lines 10 and 11 show one reason to avoid var. A var created in a for loop’s brackets still exists after the loop. Lines 13 and 14 do the same with let.

{{picture 15-018-0 | Where a variable exists: blocks. Terminal real output Node.js 22.23.4; $ node scope.js; We have coffee; var i after the Loop: 3; typeof j after the Loop: undefined}}

In the real output, `i`, made with `var`, is still 3 after the loop: it leaked out of the loop. And `typeof j` after the loop is `undefined`, because `j`, made with let, only existed inside the loop. Let and const behave like C# variables. Var doesn’t, and that’s why modern JavaScript avoids it.

## Types {: data-t="1069" }

### JavaScript’s types

{{code 15/Types/types.js 1-16}}

Here are JavaScript’s main types, printed with `typeof`. Lines 1 and 2: 42 and 2.2. In C#, these are an int and a double. In JavaScript, they’re both just number. There’s only one number type for ordinary maths. Then string, boolean, for true and false, and undefined: the value of something that hasn’t been given a value. Line 6 is a famous oddity: `typeof null` says `object`. Null means deliberately empty, like in C#. Saying object is a mistake from 1995 that can never be fixed, because so many websites depend on it.

And lines 7 and 8: arrays and objects are both of type object. Lines 10 and 11: a variable created with let, but never given a value. It’s undefined. C# would refuse to compile code that reads it. And lines 13 to 16 are some number surprises. Let’s look at the output.

{{picture 15-020-0 | JavaScript’s types. Terminal real output Node.js 22.23.4; $ node types.js; 5 number; 5 number; string; boolean; undefined; object; object; object; undefined; Infinity; NaN}}

Number, number, string, boolean, undefined, object, object, object, undefined. Then 0.1 plus 0.2 gives 0.3, followed by many zeros, and a four. Seven divided by two is 3.5: there’s no whole number division like C#’s integers. Ten divided by zero is Infinity, not an exception. And coffee times two is NaN, which means not a number. JavaScript rarely stops with an error for maths. It carries on with a strange value instead.

### Why 0.1 + 0.2 isn’t exactly 0.3

- **Binary fractions:** computers store numbers in binary; 0.1 can’t be stored exactly, just as ⅓ can’t be written exactly in decimals.
- **Same in C#:** C#’s double does exactly the same; C# also has decimal, for money.
- **For money in JavaScript:** count whole cents (220, not 2.20), and divide by 100 only to show the result.
- **For display:** toFixed(2) or Intl.NumberFormat round the number for people to read.

That 0.3, with a four at the end, deserves an explanation, because it will matter for the café’s total. Computers store numbers in binary, using only zeros and ones. Most decimal fractions, like 0.1, can’t be stored exactly in binary, in the same way that one third can’t be written exactly in decimals: 0.333…, forever. So the computer stores the nearest possible value, and tiny differences can appear when you add them. This isn’t a JavaScript bug. C#’s double type does exactly the same thing.

But C# also has the decimal type, for money, which you used in Chapter 6. JavaScript doesn’t have one built in. So for money in JavaScript, a common, reliable approach is to count whole cents. €2.20 is 220 cents. Whole numbers are always exact, so the maths is exact. Divide by a hundred only at the end, to show the result. And to show a number to people, round it for display: `toFixed(2)` gives two decimal places, and `Intl.NumberFormat` formats it as a currency, with the euro sign. You’ll use both.
