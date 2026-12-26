---
chapter: 15
---

# Practice for chapter 15

Write your page in the box and select “Check my answer”. You see your page while you type, and the check tells you what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The course’s own answers are at the end of the page, and each one opens only when you select it.

## Getting ready
- **Node.js (optional)**: install the LTS version from https://nodejs.org. Run a file with `node file.js`. If you skip Node, paste the same code into the browser console instead (F12 → Console).
- **ServeHere**: some examples need a web server (fetch, modules, POST). In this chapter's `code` folder, run `dotnet run --project ServeHere`. Then open `http://localhost:5090/FolderName/`, for example `http://localhost:5090/FetchMenu/`. Press Ctrl+C to stop it.
- Keep the browser's developer tools open (F12) while you work, so you see every error straight away.
- Optional: run ESLint with `npx eslint .` in the `code` folder. Some files contain mistakes on purpose, to teach; the answers at the end of this page list them.

## Warm-up — predict, then run (`PredictOutput/predict.js`, `Parse/parse.js`)
Write down what each line prints before you run it. Then explain every surprise in one sentence.

## Guided exercise 1 — a live total for Sunny Café (solution: `SunnyCafe/order.html`, `SunnyCafe/js/order.js`)
1. Give the form `id="order-form"`. Give every option, size and extra a `data-price` attribute **in cents** (Coffee 220, Tea 180, Small 0, Large 50, Oat milk 30, Extra shot 60). Show the extras' prices in their labels.
2. Above the buttons, add `<p class="total" id="total" aria-live="polite" hidden></p>`.
3. In `js/order.js`, write `calculateTotal()`. Use `Number()` on every `dataset.price`, and `:checked` selectors for the size and extras. Multiply by the quantity.
4. Write `showTotal()` with three cases: no drink chosen, an invalid total, and a total formatted with `Intl.NumberFormat("en-IE", { style: "currency", currency: "EUR" })`.
5. Listen for `input` on the form, and for `reset` (use `setTimeout(showTotal, 0)`). Call `showTotal()` once, and set `totalText.hidden = false`.
6. Test these, and compare with the answers at the end of this page: Coffee · small + extra shot · large + oat milk × 3 · three small teas · an empty quantity · Start again.

The box below has a shorter form, with the prices already in it.

{{exercise live-total}}

## Guided exercise 2 — TaskFlow's task list (solution: `TaskList`)
1. Keep the tasks in an array of objects (`id`, `title`, `priority`, `due`, `done`).
2. Write `render()`. It empties the list (`replaceChildren()`) and builds one `<li>` per task. Each `<li>` has a real checkbox and a `<label>` (`htmlFor`). Set the text with `textContent`. Overdue dates go in `<mark>`, and say "overdue" in words.
3. Show "N open tasks, M overdue" in an `aria-live` paragraph.
4. On the form's `submit`: call `preventDefault()`, trim the title, ignore empty titles, push the new task, then save, render, reset, and focus the title box again.
5. Save with `localStorage.setItem(key, JSON.stringify(tasks))`, and load with `JSON.parse`.
6. Test: add a task, tick one, use "Show only open tasks", and reload. Then use only the keyboard (Tab and Space).
- **Challenge** (solution: `TaskListDelete`): add a Delete button to every task. Give each one its own name with `aria-label="Delete …"`, and move the focus to the title box afterwards.

The box below has a shorter version, without dates.

{{exercise task-list}}

## Guided exercise 3 — a friendly contact form (solution: `SunnyCafe/contact.html`, `SunnyCafe/js/contact.js`)
1. Add a form with `novalidate`: name, email and message. Next to each field, add an empty `<span class="error" id="…-error">`, connected to the field with `aria-describedby`.
2. Write `problemWith(field)`, which returns a message or `""`. Write `showProblem(field, message)`, which sets the text and `aria-invalid`.
3. On submit: check every field, then focus the first bad one. If everything is fine, show a thank-you message in `role="status"`.
4. Clear each message as soon as its field becomes valid (the `input` event). Add a "characters left" counter.
5. Run axe with the messages showing, in light **and** dark mode. Remember: the server must check everything again.

{{exercise friendly-form}}

## Guided exercise 4 — a dark mode switch (solution: `ThemeToggle`)
1. Define the colours as custom properties in `:root`, and again in `:root[data-theme="dark"]`.
2. Add a `<button aria-pressed="false">`. Set `document.documentElement.dataset.theme`, and keep `aria-pressed` in step with it.
3. Start from `localStorage.getItem("theme") ?? (matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light")`.
- **Challenge**: add the switch to every page of Sunny Café. Move the café's dark colours from the media query into a `[data-theme="dark"]` rule.

{{exercise theme-switch}}

## Case study — follow the total's bugs yourself (`CaseTotal`)
Open `Step1Strings`, `Step1Debug` (with the console open) and `Step2Decimals` through ServeHere. Try the same orders as in Guided exercise 1, and explain each wrong total.

## Debugging challenge — the stamp card (start: `FixMe`, solution: `FixMeFixed`)
Find the three bugs, using the console, console.log and ESLint. Fix them one at a time, and test after each fix.

{{exercise stamp-card}}

## Independent practice A — split the bill (solution: `TipCalculator`)
Inputs: the bill (€), the tip (0, 10, 15 or 20%), and the number of people. Show "Total €…: €… each", updated live. Work in whole cents. Round each share **up** with `Math.ceil`. Show a clear message for 0 people or an invalid bill.

{{exercise split-bill}}

## Independent practice B — a quiz page (solution: `QuizPage`)
Keep the questions in an array of objects (`text`, `options`, `answer`). Build a `<fieldset>` and `<legend>` for each question, with a radio button and a label for each option. On submit, show "You scored X out of Y." in a `role="status"` paragraph.

{{exercise quiz-page}}

## Independent practice C — open now? (solution: `OpenNow/opening.js`)
Write `isOpen(date)` for the opening hours: Mon–Fri 8:00–18:00, Sat 9:00–17:00, Sun closed. Test it with fixed dates, including the exact opening and closing minutes. Then show "Open now" or "Closed now" on the café's contact page.

{{exercise open-now}}

## Answers

Every solution is in `code/`. All the values below are real. The Node.js and ESLint results come from `../runjs.py` (saved in `../shots/node.json`). The browser results come from `../shoot.py` (saved in `../shots/info.json`): Chromium, driven by Playwright, with the pages served by ServeHere.

<details class="answer" markdown="1"><summary>Warm-up: predict.js (real output)</summary>

```
1 345
2 75
3 5
4 true
5 number
6 true
7 [ 1, 10, 2, 3 ]
```
Line 4 is `true` because `==` turns the array into the text `"1,2,3"`. Line 7 sorts as text.

</details>

<details class="answer" markdown="1"><summary>parse.js (real output)</summary>

```
12 NaN 0 0 NaN
12 2 2.5
true false
2.35 1.00 2 3
3 -2 101
```

</details>

<details class="answer" markdown="1"><summary>Guided exercise 1, and the case study: the order totals</summary>

| Order | Version 1 (text) | Version 2 (decimals) | Final (cents) |
|---|---|---|---|
| coffee | €2.2 | €2.2 | €2.20 |
| coffee small | €NaN | €2.2 | €2.20 |
| coffee large oat | €NaN | €3 | €3.00 |
| coffee large oat x3 | €NaN | €9 | €9.00 |
| tea small x3 | €NaN | €5.4 | €5.40 |
| coffee qty empty | €0 | €0 | check the quantity |
| coffee small x3 | €NaN | €6.6000000000000005 | €6.60 |
| coffee small shot | €NaN | €2.8000000000000003 | €2.80 |

- Version 1 joins text: `"2.20" + "0.00"` is `"2.200.00"`, and multiplying that gives `NaN`. `Step1Debug` logs `after size: string 2.200.00`.
- Version 2 shows floating-point errors and missing zeros, and treats an empty quantity as 0.
- Final: before any choice, and after Start again, the page shows "Total: choose a drink". With JavaScript switched off, the total paragraph stays hidden, and the form still posts to `/echo`.

</details>

<details class="answer" markdown="1"><summary>Guided exercise 2: TaskList (tested on 2026-11-05)</summary>

- At the start: "4 open tasks, 2 overdue". After adding "Order new cups": "5 open tasks, 2 overdue" (the focus returns to `#title`). After ticking "Write report": "4 open tasks, 1 overdue".
- After a reload, there are 5 tasks: they came back from localStorage. Pressing Space on a checkbox ticks it. A title of only spaces adds nothing (`required` accepts spaces; `trim()` catches them).
- Challenge (TaskListDelete): after deleting "Call supplier", the page shows "3 open tasks, 2 overdue". The focus moves to `#title`, and axe reports 0 violations.

</details>

<details class="answer" markdown="1"><summary>Guided exercise 3: the contact form</summary>

- Sending with everything empty shows 3 messages, sets `aria-invalid="true"` on all 3 fields, and moves the focus to `#cname`. axe reports 0 violations in light and dark mode.
- With a wrong email (`ana@example`), only the email message remains, and the focus goes to `#cemail`. When everything is valid, the page shows "Thank you, Ana! We'll reply soon."

</details>

<details class="answer" markdown="1"><summary>Guided exercise 4: ThemeToggle</summary>

In light mode with nothing saved, the page starts `light`. One click gives `dark`, `aria-pressed="true"` and localStorage `dark`. The choice is kept after a reload. A device in dark mode with nothing saved starts `dark`.

</details>

<details class="answer" markdown="1"><summary>Debugging challenge: FixMe</summary>

1. `querySelector("stamps")` → `"#stamps"`. Without the fix, clicking gives: `Cannot read properties of null (reading 'dataset')`.
2. `status.dataset.count` is text → `Number(...)`. Without the fix, the counter shows 01 of 10 stamps, 011 of 10 stamps, 0111 of 10 stamps.
3. `if (stamps = 10)` → `===`. Without the fix, the first click already says "10 of 10 stamps: your next coffee is free!". ESLint reports only this bug (`no-cond-assign`).
`FixMeFixed` counts from 1 to 10, and shows the free coffee message on the 10th click.

</details>

<details class="answer" markdown="1"><summary>Independent practice</summary>

- A (TipCalculator): €48.60, 10%, 3 people → "Total €53.46: €17.82 each"; 15%, 4 people → "Total €55.89: €13.98 each"; 0 people → "Please enter a bill of 0 or more, and at least 1 person."
- B (QuizPage): two right answers and one wrong → "You scored 2 out of 3."
- C (OpenNow):
```
Thu 07:59 closed
Thu 08:00 open
Thu 17:59 open
Thu 18:00 closed
Sat 10:00 open
Sat 17:30 closed
Sun 12:00 closed
```

</details>

<details class="answer" markdown="1"><summary>Other real results used in the lessons</summary>

- FetchMenu through ServeHere: Coffee: €2.20, Tea: €1.80, Lemon tart: €3.50, Carrot cake: €3.75. Opened as a file: "Sorry, the menu could not be loaded." (URL scheme "file" is not supported). FetchMissing: a 404 response, so the script throws "The server answered 404".
- Modules through ServeHere: Coffee: €2.20 (€2.71 with 23% VAT); Tea: €1.80 (€2.21 with 23% VAT); Lemon tart: €3.50 (€4.31 with 23% VAT). Opened as a file: blocked by the CORS policy.
- SafeText: with `innerHTML`, the visitor's `onerror` code ran ("The visitor's code just ran on this page!"). With `textContent`, the text was shown as typed.
- SendOrder: ServeHere printed `POST /echo received: {"name":"Ana","drink":"tea"}`.
- Countdown: Your coffee will be ready in 3 seconds. → Your coffee will be ready in 2 seconds. → Your coffee will be ready in 1 second. → Your coffee is ready. Enjoy!

</details>

<details class="answer" markdown="1"><summary>Files with mistakes on purpose (ESLint reports them)</summary>

`Equality/equality.js` (`==`), `Variables/const-error.js`, `Errors/referenceerror.js`, `Types/types.js` (a variable that is never set), `Parse/parse.js` (`=== NaN`, shown on purpose), `PredictOutput/predict.js`, the three `ErrorZoo` files, and `FixMe/script.js`. Every other file passes ESLint with the chapter's configuration.

</details>

<details class="answer" markdown="1"><summary>Checks run on this chapter's code</summary>

html-validate 9.7.1 (every page), stylelint 16.26.1 (every stylesheet), ESLint 10.14.0 (every script), and axe-core 4.14.0 (the order page, TaskList, TaskListDelete, the contact form with errors in light and dark mode, and ThemeToggle in dark mode). The C# projects (ServeHere, CSharpTotal) were built and run with .NET SDK 10.0.114.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/15).
