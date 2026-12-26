---
chapter: 15
lesson: 7
---

# Debugging and good habits

## Debugging {: data-t="5412" }

### Debugging JavaScript in the browser

{{picture 15-125-0 | Debugging JavaScript in the browser. read red errors first: type, message, file and line (click the line to Console jump there) console.log print values to see what your code really has open your file, click a line number to set a breakpoint, then Sources panel use the page Step and inspect the page pauses; hover over variables, step over lines, like in Chapter 10 Elements panel see the live DOM, and which classes we…}}

When a page doesn’t work, here’s how to investigate in the browser’s developer tools. First, the console. Read any red error: its type, its message, and the file and line number. Click the file name, and the tools jump to that line. Second, `console.log`. Print the values your code is really working with. Is that number really a number, or the text 2.2? Log it, and see. Third, the Sources panel, which is a real debugger, like the one you used in Chapter 10. Find your script, and click a line number to set a breakpoint.

Then use the page. When that line is about to run, everything pauses. Hover over a variable to see its value, and use the step buttons to run one line at a time. And the Elements panel shows the live DOM, so you can check whether your code really added that class or that list item. I’m describing these tools rather than showing recordings, but you’ll see the effects of the same techniques in the case study.

### ESLint: finding mistakes before they run

{{picture 15-126-0 | ESLint: finding mistakes before they run. Real output: ESLint 10.14.0 on this chapter's code (one file shown) $ npx eslint Equality/equality.js 2:30 error Expected '===' and instead saw '==' eqgeqeq 3:32 error Expected '===' and instead saw '==' eqgeqeq 5:30 error Expected '===' and instead saw '==' eqgeqeq 7:40 error Expected '===' and instead saw '==' eqgeqeq 7:43 error Unexpected constant binary expression. Compar…}}

Because JavaScript finds most mistakes only when a line runs, developers use a checking tool called a linter, which reads your code and reports likely mistakes, without running it. The most popular is ESLint. Your code folder has a small configuration file for it, which uses its recommended rules, plus one extra rule called eqeqeq, which reports every double equals. Its installation steps are in the resources. Here’s its real output, for the equality file.

It reported line 2, column 30: expected triple equals, and instead saw double equals. And the same for lines 3, 5, and 7. On lines 7 and 8 it also noticed something else: comparing two fixed values, like null and undefined, always gives the same answer, so it’s probably a mistake. In this file they’re there on purpose, to teach, but in your own code, each of these would deserve a look. ESLint also found the const being changed, and the totl typing mistake, in the error examples.

It can’t find everything, as you’ll see in the debugging exercise. But it costs nothing to run, and VS Code has an ESLint extension that underlines problems as you type.

### Exploring a page from the console

{{picture 15-127-0 | Exploring a page from the console. Real results: these expressions, run in SunnyCafe/menu.html $ document.title 'Sunny Café — Menu' $ document.querySelectorALl('tr').length 4 $ document.querySelector('h2').textContent 'Menu' $ [...document.querySelectorALl('tbody td:last-child')].map(td => td.textContent) ['€2.20' ,'€1.80','€3.75'] $ document.querySelectorALl('a').Length 4}}

The console is also a great way to explore a page, and to test a selector before you put it in your code. These five expressions were run inside the café’s menu page, exactly as if typed into its console. Here are the real results. `document.title`: Sunny Café, menu. The number of tr elements: four, the header row and three items. The first h2’s text: Menu. Then a longer one: every last cell in the table’s body, turned into an array, and mapped to its text: the three prices.

If a selector returns what you expect here, it’ll work in your script. And the number of links on the page: four. The skip link, and the three navigation links. Try this on any website: it’s a safe way to learn, because nothing you do in the console changes the real site. A refresh undoes everything.

## Writing good scripts {: data-t="5646" }

### How a page script is usually organised

{{picture 15-128-0 | How a page script is usually organised. 2. Write small functions calculateTotal(), showTotal(), render() 3. Connect the events 4. Show the starting state addEventListener('input', showTotal) showTotal(); render();}}

Look back at the scripts in this chapter, and you’ll notice they all have the same shape. It’s a good shape to copy. First, find the elements you need, and keep them in consts at the top. Second, write small functions, each with one job and a clear name: `calculateTotal`, show total, render. Third, connect the events to those functions, with `addEventListener`. And fourth, call the function once, to show the starting state. Code organised like this is easy to read from top to bottom, and easy to test, because each function can be tried on its own, in the console.

### Habits that prevent bugs

{{picture 15-129-0 | Habits that prevent bugs. const first let only when a value must change; never var === always and Number() for anything read from the page textContent for any text that came from a person or a server Real HTML buttons, labels and forms first; JavaScript improves them Test the odd cases _ empty boxes, zero, very long text, no network Console open keep the developer tools open while you build}}

And here are the habits that would have prevented every bug in this chapter. Const first, let when needed, and never var. Triple equals always, and Number for anything read from the page. Text content for any text from a person or a server. Real HTML first: buttons, labels, and forms. JavaScript improves them, but doesn’t replace them. Test the odd cases: empty boxes, zero, very long text, and no network. And keep the developer tools open while you build, so you see every error the moment it happens.

### Learning more: reading MDN

{{picture 15-130-0 | Learning more: reading MDN. type 'mdn' and the name, e.g. 'mdn array filter' or @ Search 'mdn keydown' ® Syntax how to write it, and what each parameter means small, runnable examples: try them in the console (@) Examples a table at the bottom: which browsers, from 4) Browser compatibility which version}}

No one remembers every method. Professional developers look things up constantly, and the best reference for the web is MDN, the Mozilla Developer Network, which you’ve used for HTML and CSS. Search for mdn, followed by what you need: mdn array filter, or mdn keydown. Putting mdn first avoids lower quality sites. Each page starts with the syntax: how to write it, and what each parameter means. Then examples, which you can copy into the console and change.

And at the bottom, a browser compatibility table, showing which browsers support it. Everything in this chapter works in all current major browsers, but for very new features, that table tells you whether you can use them yet.
