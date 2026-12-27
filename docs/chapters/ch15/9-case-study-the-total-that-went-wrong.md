---
chapter: 15
lesson: 9
---

# Case study: the total that went wrong

### Case study, version 1: prices in euros

{{code 15/CaseTotal/Step1Strings/order.js 5-19}}

Now a case study: how the café’s total really reached its final version. Here’s a first attempt, the way many people would naturally write it. Its HTML stores prices in euros, like 2.20, and the script adds them up. You’ll find it in the `CaseTotal` folder. Line 7 reads the drink’s price. Lines 10 to 16 add the size and the extras. And line 18 multiplies by the quantity. It looks reasonable. Can you spot the problem before you see it run?

### Version 1, tested for real

| What was chosen | Version 1 showed | Correct |
| --- | --- | --- |
| Coffee | €2.2 | €2.20 |
| Coffee, small | €NaN | €2.20 |
| Coffee, large, oat milk | €NaN | €3.00 |
| Coffee, quantity box emptied | €0 | an error message |

Here’s what the page really showed. Just a coffee: 2.2, with a missing zero, but roughly right. Coffee, small: `NaN`, not a number. And with large and oat milk: also `NaN`. And with the quantity box empty: zero euros. Which would let someone place an order for nothing. What happened? Every data attribute is text. The drink’s price was the text 2.20, and the plus sign joined the size’s text onto it: `2.200.00`. That isn’t a number, so multiplying it gave NaN. Trap number two from earlier: plus with text. And the empty box: the empty text, multiplied, counts as zero.

### Finding the cause with console.log

{{picture 15-167-0 | Finding the cause with console.log. Real output: the browser's console, after choosing Coffee, then Small; $ # version 1, with two console.log lines added; drink: string 2.20; drink: string 2.20; after size: string 2.200.00}}

How would you find that cause, if you didn’t already know? With `console.log`. This copy of version 1, in the `Step1Debug` folder, logs the type and the value of `total`, after reading the drink, and after adding the size. I chose coffee, then small. Here’s the real console. After choosing coffee, it says `string` and the drink’s price. The word `string` already tells the whole story: the price is text. After choosing small, the `input` event ran the function again, and after adding the size, the total was still a `string`: `2.200.0`. Two pieces of text, joined together. Two lines of `console.log`, and the mystery is solved. Always log the type, with typeof, as well as the value.

### Version 2: converting with Number()

{{picture 15-168-0 | Version 2: converting with Number(). Screenshot. localhost:5090/CaseTotal/Step2Decimals/order.html Chromium - version 2; Your drink; Drink Coffee (€2.20); Small Large (+€0.50); Oat milk (+€0.30) Extra shot (+€0.60) How many? Total: €2.8000000000000003}}

Version two converts every price with `Number` before adding. That fixed the `NaN`. But here’s what the real page showed for a small coffee with an extra shot: 2.8, followed by many zeros and a 3. And three small coffees: €6.6000000000000005. This is the 0.1 plus 0.2 problem from earlier: 2.2 plus 0.6 can’t be stored exactly in binary. Other orders, like three teas, showed €5.4, missing its final zero. And the empty quantity still gave €0.

### Version 3: what changed, and why

| Problem | Fix in the final order.js |
| --- | --- |
| Attribute values are text: + joined them | Number() on every value read from the page |
| Decimals can’t be stored exactly | Prices in whole cents: 220 + 60 = 280, exactly |
| 2.2 shown instead of €2.20 | Intl.NumberFormat formats €2.80 |
| An empty quantity counted as 0 | A check: the total must be a positive whole number |

So the final version, the one in guided exercise one, has four changes, each fixing one real problem. Values read from the page are always text, so convert every one with `Number`. Decimal prices can’t be added exactly, so store whole cents: 220 plus 60 is exactly 2.80. Format it as euros only at the end, with `Intl.NumberFormat`, which always shows two decimals and the euro sign. And check the result: an empty or invalid quantity shows “check the quantity”, instead of a misleading number.

And the real results: small coffee with a shot, €2.80. Three small coffees, €6.60. The lesson of this case study: test your JavaScript with real values, including awkward ones, because it rarely tells you when something goes wrong. It just shows a strange number.

## Debugging challenge {: data-t="7420" }

### Debugging challenge: the stamp card

{{code 15/FixMe/script.js 1-14}}

Next, a debugging challenge. Here’s another version of the loyalty card, in the `FixMe` folder, with three bugs. Look at it for a moment, and see how many you can find. Then I’ll show you how each one really behaved.

[Repair it here and check it](practice.md#stamp-card){ .btn }

### Bug 1: nothing happens, and the console explains

{{picture 15-171-0 | Bug 1: nothing happens, and the console explains. Text in a terminal window. The text of the lesson describes it.}}

When I clicked the button, nothing changed on the page. But the console showed this real error: `Cannot read properties of null (reading 'dataset')`. It’s `null` again, so check the `querySelector`. Line 2 says `querySelector("stamps")`, without the hash sign. That’s a selector for an element called stamps, like p or li, and there isn’t one. It should be `#stamps`, for the id. Fix one: add the hash.

### Bugs 2 and 3: wrong answers, and no errors

{{picture 15-172-0 | Bugs 2 and 3: wrong answers, and no errors. Real output: the status text after each of three clicks; $ # with fix 1 only; 10 of 10 stamps: your next coffee is free! 10 of 10 stamps: your next coffee is free! 10 of 10 stamps: your next coffee is free! $ # with fixes 1 and 3; 01 of 10 stamps; 011 of 10 stamps; 0111 of 10 stamps}}

With only that fix, I clicked three times. The very first click already said ten of ten stamps: your next coffee is free! No error at all. Line 9 says `if (stamps = 10)`, with a single equals sign. That doesn’t compare: it puts ten into stamps, and ten is truthy, so the if is always true. C# would refuse to compile this. JavaScript allows it. Fix three: `===`. With that fixed too, the three clicks showed 01, then 011, then 0111 of ten stamps.

You can probably guess this one now. Line 5 reads `data-count`, which is the text `"0"`, and line 6 adds one with plus, which gives the text `"01"`. Fix two: `Number`, around the value. With all three fixes, the final version, in `FixMeFixed`, counted correctly from one to ten, and showed the free coffee message on the tenth click, as I really tested.

### What would ESLint have found?

{{picture 15-173-0 | What would ESLint have found? Real output: ESLint 10.14.0; $ npx FixMe/script.js FixMeFixed/script.js; FixMe/script.js; 9:7 error Expected a conditional expression and instead saw an assignment no-cond-assign; 9:7 error Unexpected constant condition no-constant-condition; x 2 problems (2 errors, 0 warnings)}}

And here’s the real ESLint report, for both versions. On the buggy one: line 9, expected a conditional expression, and instead saw an assignment. And: unexpected constant condition. It found bug three, before running anything. The fixed version had no problems. But it didn’t find bugs one and two. Stamps without a hash is a valid selector, and adding one to text is allowed. Only running the page, and reading the console, found those. So use all three: ESLint, the console, and careful testing.

## Independent practice {: data-t="7584" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: Split the bill** | A bill, a tip percentage and a number of people: show the total and each person’s share, live, in cents. |
| **B: A quiz page** | Build the questions from an array of objects, with radio buttons in fieldsets, and show the score on submit. |

Now two independent exercises, described fully on the [practice page](practice.md), with solutions in the code folder. Practice A: a bill splitter. A bill amount, a tip, and the number of people, with the total and each person’s share updated live. Use whole cents, and round each share up, so the bill is always covered. Practice B: a quiz page. The questions are an array of objects. The script builds a fieldset with radio buttons for each one, and the submit event shows the score.

[Write A here and check it](practice.md#split-bill){ .btn } [Write B here and check it](practice.md#quiz-page){ .btn }

### Hints, if you get stuck

| Hint | What to do |
| --- | --- |
| A: read the boxes | Number(box.value); multiply by 100 and Math.round, to get cents |
| A: split fairly | Math.ceil(total / people) rounds up; check people is a whole number ≥ 1 |
| B: build with a loop | `forEach((question, q) => …)` gives each question and its number |
| B: unique names | each question’s radios share `name="q0"`, `"q1"`…; each needs its own id and label |

A few hints, in case you get stuck. Try without them first. For practice A: read each box with `Number`, and turn euros into cents by multiplying by a hundred and rounding, with `Math.round`. To split the bill, `Math.ceil` rounds up, so the shares always cover the total. And check that the number of people is a whole number, of at least one. For practice B: `forEach`, with two parameters, gives you each question and its position, which is useful for building ids.

And each question’s radio buttons must share one name, like `q0`, and each button needs its own id, and a label. That’s Chapter 12 again, built by JavaScript.

### Two of the solutions, really tested

{{picture 15-176-0 | Two of the solutions, really tested. Screenshot. localhost:5090/TipCalculator/ Chromium; Split the bill; Bill 48.60 Tip; 10% People; Total €53.46: €17.82 each}}

The bill splitter, with a bill of €48.60, a 10% tip, and three people: Total €53.46: €17.82 each. The total, €53.46, divided by three is 17.82 exactly. With four people and 15%, the page showed: Total €55.89: €13.98 each, rounded up from 13.9725. And with zero people, it asked for at least one person, instead of dividing by zero.

### Practice C: is the café open now?

{{code 15/OpenNow/opening.js 1-16}}

And a third independent exercise, practice C, for anyone who wants more: a function that says whether the café is open at a given moment. Here’s the solution. Lines 3 to 7 store the opening hours as minutes after midnight, which makes comparing times easy. Sunday is null, for closed, and Saturday has its own hours. Every other day uses the weekday hours.

{{code 15/OpenNow/opening.js 6-21}}

Lines 9 to 17: get the day, choose its hours, return false if it’s closed, then turn the time into minutes and check it’s from opening time, up to but not including closing time.

{{code 15/OpenNow/opening.js 16-31}}

And lines 20 to 31 test it with fixed dates, so the results don’t depend on when you run it, including the exact edges: one minute before opening, opening time, and closing time.

{{picture 15-180-0 | Practice C: is the café open now? Terminal real output - Node.js 22.23.4; $ node opening.js; Thu 07:59 closed; Thu 08:00 open; Thu 17:59 open; Thu 18:00 closed; Sat 10:00 open; Sat 17:30 closed; Sun 12:00 closed}}

The real output: 7:59 on Thursday, closed. Eight o’clock, open. 5:59 open. Six o’clock, closed. Saturday at ten, open, at 5:30 closed, and Sunday, closed. Testing the edges like this is the best way to catch an off-by-one mistake, like using less than or equal instead of less than. On the [practice page](practice.md), the next step is to show open now, or closed now, on the café’s contact page.

[Write C here and check it](practice.md#open-now){ .btn }

## When JavaScript doesn’t run {: data-t="7824" }

### The same pages, with JavaScript switched off

{{picture 15-181-0 | The same pages, with JavaScript switched off. Screenshot. Real results: Chromium with JavaScript disabled; $ # case-study order page (total written in the HTML); total paragraph: "Total: choose a drink", hidden: false; $ # final order page (total starts hidden); total paragraph: "", hidden: true; $ # final order page: fill in, then Place order; new address: Localhost:5090/echo; ServeHere received: drink=tea&size=smaLL&quantity=1&name=Ben&pickup=10%3A30&note; s=&shop=market-street; $ # TaskList / MenuSearch; task items: 0 menu dishes: 8, count text: ""}}

A last, important test: what happens when JavaScript doesn’t run at all? It happens more than you’d think: a script fails to download on a weak connection, a browser extension blocks it, or a single error stops it. So I opened some pages with JavaScript switched off in the browser. The case study’s order page, whose HTML contains the text “choose a drink”. With no JavaScript, that text stays forever, whatever you choose. A small lie on the page. That’s why the final version starts with an empty, hidden total paragraph, and the script un-hides it.

And the final order page still works without JavaScript, because it’s a real form. I filled it in and pressed place order. The browser sent it the old way, from Chapter 12, to `/echo`, and ServeHere received every field. No live total, but nothing is broken. This approach is called progressive enhancement: the HTML works on its own, and JavaScript makes it better. TaskFlow’s list, though, showed zero tasks, because the whole list is created by JavaScript.

And the menu search showed all eight dishes, but no count. For a browser-only preview, that’s acceptable. But it’s one more reason why TaskFlow will move its data to a server: the server can send the tasks as real HTML, which works everywhere, and JavaScript can then add the extras.

## Independent practice {: data-t="7929" }

### Practice B: the quiz page

{{picture 15-182-0 | Practice B: the quiz page. Screenshot. Chromium after Check my answers; An error; Which keyword makes a name that can't be reassigned? let var; const; Which is safe for showing text a visitor typed? innerHTML; textContent; Check my answers; You scored 2 out of 3.}}

And the quiz page, with two right answers and one wrong one: the last one, `innerHTML`, was chosen on purpose. The real result: You scored 2 out of 3.

## Common mistakes {: data-t="7943" }

### Common mistakes, and how to spot them

| Mistake | What happens | Fix |
| --- | --- | --- |
| Script in the head without defer | null errors: the elements don’t exist yet | add defer |
| Selector without # or . | querySelector returns null | `"#id"`, `".class"` |
| `==` instead of `===` | `"5" == 5` is true | always `===` |
| `=` inside an if | always true; the variable changes | `===` (ESLint finds it) |
| `+` with values from the page | `"2" + 2` is `"22"` | Number(value) |
| Money as decimals | 2.8000000000000003 | whole cents, Intl.NumberFormat |
| innerHTML with typed text | visitors’ code can run (XSS) | textContent |
| fetch from a file:// page | Failed to fetch | use a server (ServeHere) |

Here are the common mistakes, all of which you’ve now seen for real. A script in the head without `defer`: the elements don’t exist yet, so `querySelector` returns null. A selector without its hash or dot: also null. `==`: surprising conversions. Use `===`. A single equals inside an if: it assigns, and is usually always true. ESLint finds this one. Plus with values from the page, which are always text: joining instead of adding. Use `Number`. Money as decimal numbers: tiny errors. Use whole cents, and format at the end. `innerHTML` with text a person typed: their code can run. Use `textContent`. And fetch from a page opened as a file: it fails. Use a server.

### JavaScript words to know

| Word | Meaning |
| --- | --- |
| DOM | the page as a tree of objects that JavaScript can read and change |
| event / listener | something that happens (click, input, submit) / the function that runs then |
| callback | a function passed to another function, to be called later |
| truthy / falsy | values that count as true / false in an if (falsy: 0, "", null, undefined, NaN, false) |
| undefined / null | no value yet / deliberately empty |
| JSON | objects and arrays written as text |
| promise / async / await | a value that arrives later / a function that can wait / wait here |
| module | a file that exports things for other files to import |

And here are the JavaScript words from this chapter, in one place, so you can recognise them in documentation and tutorials. The DOM: the page as a tree of objects. An event is something that happens, and a listener is the function that runs when it does. A callback is any function passed to another function, to be called later, like the functions you gave to `addEventListener`, `setTimeout`, and `map`. Truthy and falsy. Undefined, meaning no value yet, and null, meaning deliberately empty. JSON: objects as text.

A promise: a value that arrives later. Async marks a function that can wait, and await waits. And a module: a file that exports things for other files to import.

### Where JavaScript appears in the rest of the book

| Where | What you’ll use |
| --- | --- |
| Chapters 17–22 | small scripts in TaskFlow’s pages: live checks, show and hide, confirmations |
| Chapter 19 | ASP.NET Core’s form validation, which adds JavaScript checks for you |
| Chapter 26 | web APIs: C# sends JSON, and fetch in the browser reads it |
| Chapter 27 | security: XSS, and why the server never trusts the browser |

Here’s where you’ll use this chapter’s JavaScript later in the book. In TaskFlow’s pages, from Chapter 17: small scripts for live checks, showing and hiding things, and asking for confirmation before deleting. In Chapter 19 on forms and validation, ASP.NET Core can add browser-side checks for you, based on your C# rules, using JavaScript like what you wrote today. In Chapter 26, on web APIs: your C# code sends JSON, and fetch reads it, exactly as with the menu.

And in Chapter 27, on security, where cross-site scripting, and the rule that the server never trusts the browser, come back in detail.
