---
chapter: 15
lesson: 8
---

# Guided exercises

## Guided exercise 1 {: data-t="5799" }

### Guided exercise 1: a live total for Sunny Café

{{picture 15-131-0 | Guided exercise 1: a live total for Sunny Café. Show the order's total, updated with every change Store prices in data- attributes, in cents. Listen for input on the whole form. Format the result as euros.}}

Time for the guided exercises. Follow along with me: the finished files are in this chapter’s code folder, in SunnyCafe. Start from your own copy of Sunny Café from Chapter 14. Exercise one: a live total on the order form. Three small changes to the HTML, and one new script file.

### order.html: prices in data- attributes

{{code 15/SunnyCafe/order.html 28-43}}

First, the HTML. Each option now carries its price, in a `data-price` attribute. Any attribute whose name starts with data dash is yours to invent: browsers ignore it, and JavaScript can read it. Coffee is 220: the price in cents, so the maths will be exact. The sizes and extras have their prices too: nothing extra for small, 50 cents for large, 30 for oat milk, and 60 for an extra shot. And the labels now show the extras’ prices, so customers aren’t surprised. Two more changes, not shown here: the form gets an id, order form, and just above the buttons, a new, empty paragraph with the id total, the hidden attribute, and `aria-live` equals polite, so screen readers announce each new total. And in the head, a script element, with defer, for `js/order.js`.

### order.js: calculating the total

{{code 15/SunnyCafe/js/order.js 4-19}}

Here’s `order.js`. Lines 4 to 6 find the form and the total paragraph, and create a number formatter for euros. Intl, short for internationalisation, knows how every country writes money. `en-IE` means English, as written in Ireland, which uses the euro. Lines 8 to 12: the `calculateTotal` function. Selected options, square brackets zero, is the chosen option. `dataset.price` reads its `data-price` attribute. If it’s empty, because no drink is chosen yet, return null: there’s no total yet.

Line 14: start with the drink’s price, converted with Number, because every attribute value is text. Then lines 16 to 19 find the checked size, with a CSS selector that includes colon checked, and add its price, if one is chosen.

{{code 15/SunnyCafe/js/order.js 16-31}}

Lines 21 to 23: `querySelectorAll` finds every checked extra, and the loop adds each price. And lines 25 and 26 multiply by the quantity.

{{code 15/SunnyCafe/js/order.js 29-44}}

Lines 29 to 38 show the result. No drink: choose a drink. A total that isn’t a positive whole number of cents, for example when the quantity box is empty: check the quantity. Otherwise, divide by a hundred, and format it as euros. And lines 40 to 44 connect it all. Every input event on the form, from any control inside it, shows the total. The form’s reset button clears the fields, but the reset event happens just before they’re cleared, so set timeout, with zero, waits a moment first.

Line 43 shows the starting message. And line 44 un-hides the total paragraph, which starts hidden in the HTML. You’ll see why at the end of the chapter.

### Testing the total, for real

{{picture 15-136-0 | Testing the total, for real. Nothing yet (page just opened) choose a drink Coffee €2.20 Coffee, small, extra shot €2.80 Coffee, large, oat milk €3.00 Coffee, large, oat milk, quantity 3 €9.00 Tea, small, quantity 3 €5.40 Coffee, quantity box emptied check the quantity Any order, then Start again choose a drink}}

Then test it, with real choices. I had the browser open the page, and choose each of these orders, and recorded what the page showed. Just opened: choose a drink. A coffee: two euros 20. Small, with an extra shot: two euros 80. Large with oat milk: three euros. Three of those: nine euros. Three small teas: five euros 40. The quantity box emptied: check the quantity. And after Start again: back to choose a drink. Check every number yourself, with the prices on the form. Testing like this, including the odd cases like an empty box, is exactly how you find bugs. As you’ll see in the case study, the first two versions of this script failed these tests.

## Guided exercise 2 {: data-t="6088" }

### Guided exercise 2: TaskFlow’s task list comes alive

{{picture 15-137-0 | Guided exercise 2: TaskFlow’s task list comes alive. Add tasks, tick them off, and keep them after a refresh An array of task objects, a render function that rebuilds the list, events for the form and the checkboxes, and localStorage.}}

Exercise two: TaskFlow’s task list. Until now it was a static table. Now it becomes a working list: add a task, tick tasks off, show only open tasks, and keep everything after a refresh. The idea at the centre is simple, and it’s how most modern web applications work. The tasks live in a JavaScript array. A render function rebuilds the visible list from the array. And every change updates the array first, then calls render. The page is always a picture of the data.

### tasks.js: the data, and saving it

{{code 15/TaskList/tasks.js 1-16}}

Here’s the first part of `tasks.js`. Lines 5 to 10: the starting tasks, an array of objects, each with an id, a title, a priority, a due date as text, and done.

{{code 15/TaskList/tasks.js 9-24}}

Lines 12 to 21: `LocalStorage`. It’s a small store, inside the browser, that keeps text for each website, even after the page is closed. `loadTasks` reads the saved text, and if there is some, `JSON.parse` turns it back into an array. Otherwise, it uses the starting tasks. Save tasks does the opposite, with `JSON.stringify`. Local storage can only store text, which is exactly what JSON is for.

{{code 15/TaskList/tasks.js 18-33}}

Lines 24 to 29 make today’s date as text, like 2026 dash 11 dash oh five. Get month counts from zero, so January is zero: another JavaScript oddity, so add one. `padStart` adds a leading zero. And this uses the visitor’s own time zone, which matters near midnight. And lines 31 to 33: a task is overdue if it isn’t done, has a due date, and that date is before today. Dates written this way, year, month, day, can be compared as text, and the order is correct.

### tasks.js: render

{{code 15/TaskList/tasks.js 35-50}}

The render function. Lines 36 to 40: find the list, and the show only open checkbox. Replace children, with nothing, empties the list. Then choose which tasks to show: all of them, or only those that aren’t done.

{{code 15/TaskList/tasks.js 58-73}}

Lines 44 to 52: for each task, create a checkbox, with an id built from the task’s id. Its change event updates the task’s done property, saves, and renders again. Lines 54 to 59: a real label, connected with html for. In JavaScript, the for attribute is called html for, because for is already a keyword. Its text is set with `textContent`, never inner HTML, because titles are typed by people. Done tasks get the class done, which the stylesheet draws with a line through it.

### tasks.js: adding a task

{{code 15/TaskList/tasks.js 75-90}}

Lines 62 to 66: the due date. Overdue dates go in a mark element, with the word overdue, so the warning isn’t given by colour alone. And lines 70 to 72 count the open and overdue tasks, with filter, and write the summary. The summary paragraph has `aria-live`, so screen readers announce the new counts.

{{code 15/TaskList/tasks.js 75-90}}

And the last part: adding a task. Line 75 listens for the form’s submit event. The function receives an event object. Line 76: `event.preventDefault`. A form’s default action is to send its data and load a new page. Prevent default cancels that, so we stay on this page and handle it ourselves. Lines 77 to 81: read and trim the title, and do nothing if it’s empty. The title box has the required attribute, but required accepts a title made only of spaces. Trim catches that.

Line 82 finds the next id: the largest id so far, plus one. The three dots spread the ids into separate arguments for `Math.max`. Lines 83 to 89 push the new task object.

{{code 15/TaskList/tasks.js 83-98}}

Then save, render, reset the form, and put the focus back in the title box, ready for the next task. That last line is a small kindness for keyboard users. And lines 96 and 98: re-render when show only open changes, and render once at the start.

### The task list, as it starts

{{picture 15-146-0 | The task list, as it starts. e e localhost:5090/TaskList/ My tasks New task | | Priority [Medium v] Due [mm/dd/yyyy 6] ©) Show only open tasks 4 open tasks, 2 overdue OC) Write report (High) due 2026-11-02, overdue O Call supplier (High) due 2026-11-05 O Renew licence (Medium) due 2026-11-03, overdue O Plan team lunch (Low) TaskFlow - a browser-only preview, built in Chapter 15}}

Here’s the real page, with an empty local storage, so the starting tasks are shown. The summary: 4 open tasks, 2 overdue, because today, when I recorded this, was 2026-11-05, and two of the due dates are earlier.

### After adding a task, and ticking one off

{{picture 15-147-0 | After adding a task, and ticking one off. e e localhost:5090/TaskList/ My tasks New task | | Priority [Medium v] Due [mm/dd/yyyy 6] ©) Show only open tasks 4 open tasks, 1 overdue Weite-repert High) due 2026-11-02 O Call supplier (High) due 2026-11-05 O Renew licence (Medium) due 2026-11-03, overdue O Plan team lunch (Low) © Order new cups (Low) due 2026-11-20 TaskFlow - a browser-only preview, built in Chapter 15}}

Then the browser typed a new task, order new cups, chose low, and a due date of the twentieth, and pressed Add task. The summary became 5 open tasks, 2 overdue, the title box was empty again, and the focus was back in it. Then it ticked write report. It’s crossed out, and no longer marked overdue, and the summary says 4 open tasks, 1 overdue.

### Show only open tasks

{{picture 15-148-0 | Show only open tasks. e e localhost:5090/TaskList/ My tasks New task | | Priority [Medium v] Due [mm/dd/yyyy 6] Show only open tasks 4 open tasks, 1 overdue © Call supplier (High) due 2026-11-05 O Renew licence (Medium) due 2026-11-03, overdue O Plan team lunch (Low) © Order new cups (Low) due 2026-11-20 TaskFlow - a browser-only preview, built in Chapter 15}}

With show only open tasks ticked, the finished task disappears from the list. 4 tasks remain. Then I reloaded the page. The list still had 5 tasks, and the summary was still 4 open tasks, 1 overdue: everything came back from `localStorage`, where the browser had saved the array as JSON text. I also tested the keyboard: with the focus on the second task’s checkbox, pressing Space ticked it, and the summary became 3 open tasks, 1 overdue.

And a title of only spaces added nothing: the list stayed at 5 tasks. One honest limitation: `localStorage` belongs to one browser, on one device. Open TaskFlow on your phone, and your laptop’s tasks aren’t there. Anyone using that browser can see them, too. Real applications keep data on a server, in a database, which is exactly what you’ll build in later chapters.

### What localStorage really holds

{{picture 15-149-0 | What localStorage really holds. Real output: localStorage.getItem('taskflow-tasks'), after the steps above $ LocalStorage.getItem('taskflow-tasks') // the one line of text, shown here one task per line [ ('id':1,'title': 'Write report' ,'priority':'High', 'due': '2026-11-02', 'done':true), ('id':2,'title': 'Call supplier', 'priority':'High', 'due':'2026-11-05','done':false), ('id':3,'title': 'Renew Licence', 'priorit…}}

And here’s what local storage really held after those steps: one long line of JSON text, the whole array. You can see that write report is done, true, and that the new task, order new cups, has id five. You can see this yourself in the developer tools: in Chrome, the Application panel has a Local storage section, listing each site’s keys and values. You can edit or delete them there too, which is a handy way to reset TaskFlow to its starting tasks while you’re testing.

### Challenge: a Delete button for every task

{{code 15/TaskListDelete/tasks.js 61-73}}

Here’s a challenge, if you’d like to go further: add a Delete button to every task. The solution is in the `TaskListDelete` folder. These are the new lines, inside render, just before the item is appended. Create a button, with type button, a class for its style, and the text delete. Every button says the same word, which isn’t helpful for a screen reader user who jumps from button to button. So `aria-label` gives each one a full name, like delete call supplier.

Its click listener replaces the array with a filtered copy: every task, except this one. Then save, and render. And because the button that had the focus has just disappeared, move the focus to the title box, so keyboard users aren’t left nowhere.

### Deleting Call supplier, for real

{{picture 15-151-0 | Deleting Call supplier, for real. Real output: the list's accessibility tree, after deleting a task $ # after clicking Delete on Call supplier - list: - Listitem: - checkbox 'Write report (High)' - text: Write report (High) - button 'Delete Write report': Delete - mark: due 2026-11-02, overdue - Listitem: - checkbox 'Renew licence (Medium)' - text: Renew licence (Medium) - button 'Delete Renew licence': Delete - mark…}}

The browser clicked the button named delete call supplier. Here’s the list’s real accessibility tree afterwards, shortened: call supplier has gone, and each remaining button has its own name, delete write report, delete renew licence, and so on.

{{picture 15-152-0 | Deleting Call supplier, for real. Real output: the list's accessibility tree, after deleting a task $ # summary, focus, and after a reload 3 open tasks, 2 overdue - focus: #title - after reload: 3 tasks - axe: 0 violations}}

The summary became 3 open tasks, 2 overdue, the focus moved to the title box, the deletion survived a reload, and axe found no violations.

## Guided exercise 3 {: data-t="6655" }

### Guided exercise 3: a friendly contact form

{{picture 15-153-0 | Guided exercise 3: a friendly contact form. Check the form before it's sent, and explain every problem A message next to each field, connected with aria-describedby, aria-invalid on bad fields, and the focus moved to the first problem.}}

Exercise three: a contact form for Sunny Café, with friendly checks. In Chapter 12, you used the browser’s own validation, with required and type equals email. That works, but you can’t fully control how its messages look, or what they say. Many sites write their own checks in JavaScript instead, and that’s what you’ll do now. The goals: a clear message next to each field, readable by screen readers, and the focus moved to the first problem.

And remember Chapter 12’s rule: this is a convenience for the visitor. The server must still check everything again, because anyone can send anything.

### contact.html: one field

{{code 15/SunnyCafe/contact.html 40-50}}

Here’s the start of the form in `contact.html`. Line 40: the word novalidate, on the form, switches off the browser’s own checks, because our script will do them. Without it, both would run, and the visitor would see two different messages. Lines 41 to 45: a label, the input, and an empty span, with the id `cname-error`, for its message. The input’s `aria-describedby` attribute points to that span’s id. Screen readers read the described by text after the field’s name, so when the message appears, a blind visitor hears it too.

The email field, on lines 46 to 50, works the same way. And the message box, below, is described by both its error and a characters left counter.

### contact.js: the checks

{{code 15/SunnyCafe/js/contact.js 11-26}}

Now `contact.js`. Lines 11 to 23: `problemWith` returns a message for a field, or empty text if it’s fine. A name can’t be empty. A message needs at least ten characters. And the email uses a regular expression, on line 16: a pattern for text. This one means: some characters without spaces or at signs, an at sign, more of those characters, a dot, and more. It’s deliberately simple: it catches obvious typing mistakes, which is its only job.

{{code 15/SunnyCafe/js/contact.js 30-45}}

Lines 25 to 29: `showProblem` puts the message in the field’s error span, and sets `aria-invalid` to true or false, which tells screen readers whether the field has a problem. The stylesheet also gives `aria-invalid` fields a red outline, using an attribute selector.

{{code 15/SunnyCafe/js/contact.js 31-48}}

Lines 31 to 44: on submit, prevent the default, check every field, show every message, and remember the `firstBad` field. If there is one, move the focus there, and stop.

### Send, with nothing filled in

{{picture 15-158-0 | Send, with nothing filled in. e e Your name ) ( Please enter your name. Email Please enter an email address, like ana@example.com. Message y 500 characters left Please write at least 10 characters.}}

If everything is fine, lines 45 to 47 show a thank you message, in a paragraph with role equals status, which screen readers announce, and reset the form. In this exercise, the message isn’t really sent anywhere. In Chapter 19, an ASP.NET Core server will receive and check it.

The real result, after pressing send message with nothing filled in. Three clear messages, each next to its field, with a red outline. I checked what’s underneath. The focused element was cname: the name box, the first problem, so you can see its orange focus outline. All three fields had `aria-invalid` equals true. And axe, from Chapter 14, found 0 violations, with the messages showing, in light mode, and 0 in dark mode. I gave the messages a colour variable with a lighter red for dark mode, so they stay readable.

### Fixing the problems, one by one

{{picture 15-160-0 | Fixing the problems, one by one. e e Your name Ana E | I ana@example J \ Please enter an email address, like ana@example.com. Message Do you have gluten-free cake? U 4 471 characters left 2026 Sunn, OntA 12 Markat Ctroat}}

Then the browser typed a name, an email without a dot after the at sign, and a question about gluten-free cake. As each field became valid, its message disappeared immediately, thanks to the input listener. The counter said 471 characters left. After pressing send again, only the email message remained, and the focus moved to the email box: cemail. Then the email was corrected, and the form was sent. The status said: Thank you, Ana! We’ll reply soon. The form was cleared, and the counter went back to 500 characters left.

## Guided exercise 4 {: data-t="6958" }

### Guided exercise 4: a dark mode switch

{{picture 15-161-0 | Guided exercise 4: a dark mode switch. Let visitors choose light or dark, and remember it Follow the device's setting at first. A button with aria-pressed. A data-theme attribute on <html>. localStorage for the choice.}}

One more guided exercise, which brings Chapters 13, 14, and 15 together. In Chapter 14, the café followed the device’s dark mode setting automatically. Some visitors want to choose for themselves, just for your site. So: a switch. The plan: at first, follow the device’s setting. A button, with `aria-pressed`, toggles the theme. The theme is stored as a `data-theme` attribute on the html element, which CSS can select. And local storage remembers the choice.

### ThemeToggle: style.css

{{code 15/ThemeToggle/style.css 1-13}}

The CSS uses custom properties, as in Chapter 13. Lines 1 to 6: the light colours. And lines 8 to 13: the selector colon root, square brackets, data theme equals dark. It only matches when the html element has data theme equals dark, and then it replaces all four colours. The rest of the stylesheet just uses the variables.

### ThemeToggle: script.js

{{code 15/ThemeToggle/script.js 3-18}}

And the script. Line 4 reads any saved choice from `localStorage`. Line 5 asks the browser about the device’s setting, with `matchMedia`, the JavaScript twin of a CSS media query. Matches is true or false. Lines 7 to 10: `applyTheme` sets the html element’s data theme, through dataset, and sets `aria-pressed` on the button, so screen readers announce it as a toggle button, pressed or not pressed. Line 12 chooses the starting theme: the saved choice if there is one, using the two question marks, and otherwise the device’s setting. And lines 14 to 18: each click switches to the other theme, applies it, and saves it.

### Light, then dark, then remembered

{{picture 15-164-0 | Light, then dark, then remembered. Sunny Café Fresh coffee and homemade cake, every day.}}

The real results. With the device in light mode, and nothing saved, the page started light, with `aria-pressed` false: cream, with a red heading and button. Then one click, and here’s the page: data theme became dark, `aria-pressed` became true, and local storage held dark. After a reload, the page was still dark, and axe found 0 violations. And with the device itself in dark mode, and nothing saved, the page started dark. Exactly the behaviour we planned: the device’s choice by default, and the visitor’s choice when they make one. To add this to Sunny Café, you’d move the dark colours from the prefers color scheme media query into a data theme rule, and add the button to every page. That’s a challenge in your practice materials.
