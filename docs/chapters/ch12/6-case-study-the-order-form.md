---
chapter: 12
lesson: 6
---

# Case study: the order form

## Case study {: data-t="3173" }

### Case study: Sunny Café’s order-ahead form

1. **Your drink:** a required drop-down, a required size, optional extras, a quantity of 1 to 20.
2. **Collection:** a name, and a pick-up time between 8:00 and 17:30.
3. **Notes:** optional, at most 200 characters.
4. **Hidden shop:** which café the order is for.
5. **Buttons:** Place order (submit) and Start again (reset).

Now for this chapter’s case study: Sunny Café’s order-ahead form, which you saw at the start. Customers order on their phone, and pick up their drink without queuing. The first fieldset, your drink: a required drop-down, a required size, optional extras, and a quantity from 1 to 20. That’s the same limit as the Order class in Chapter 10. The second fieldset, collection: a name for the order, and a pick-up time during opening hours. Optional notes.

A hidden field, saying which café the order is for. And two buttons: one to place the order, and one to clear the form and start again.

### order.html

{{code 12/FormEcho/wwwroot/order.html 17-32}}

Here’s the form. The drop-down is required, and its first option has an empty value: choose a drink. With required, an empty value doesn’t count as a choice, so the customer must pick a real drink. The size radio buttons. Putting required on one radio button in a group makes the whole group required. Nothing is chosen at first, on purpose: we don’t want to guess someone’s size.

{{code 12/FormEcho/wwwroot/order.html 41-56}}

The extras checkboxes, and the quantity, from 1 to 20, starting at one.

{{code 12/FormEcho/wwwroot/order.html 50-65}}

In the second fieldset, the pick-up time has min and max: eight o’clock to half past five.

{{code 12/FormEcho/wwwroot/order.html 50-65}}

And at the end, the hidden shop field, the submit button, and a reset button. `type="reset"` puts every control back to its starting value. Use it carefully, because pressing it by mistake loses everything. Many sites leave it out.

### The order form, further down

{{picture 12-076-0 | The order form, further down. A screenshot of the page in the browser. The text of the lesson describes it.}}

Here’s the bottom half of the form, really in the browser, scrolled down. The collection fieldset, with the name, the pick-up time, and the notes, then the two buttons.

### Testing the order form

| Test | Chromium’s real response |
| --- | --- |
| Place order, with everything empty | Drink: Please select an item in the list. |
| …the size | Please select one of these options. |
| …the name and pick-up time | Please fill out this field. |
| Pick-up at 18:30 | Value must be 5:30 PM or earlier. |
| Everything valid, pick-up at 08:15 | Sent to FormEcho |

Here’s the form’s test plan, with Chromium’s real responses. Pressing Place order with everything empty. The drink: please select an item in the list. The size: please select one of these options. The name and the pick-up time: please fill out this field. A pick-up time of half past six in the evening: value must be 5:30 PM or earlier. The browser checked the max attribute, and showed the time in the user’s own format. And with everything valid, the order was sent.

### The order, as received

{{picture 12-078-0 | The order, as received. Terminal real output from FormEcho; $ # after a valid order: coffee, Large, oat milk, 2 cups, for Ana, at 08:15; POST /echo; drink = "coffee"; size = "Large"; extras = "oat-milk"; quantity = "2"; name = "Ana"; pickup = "08:15"; notes = "Two cups, one with oat milk"; shop = "market-street"}}

And here’s the real order, as received. Every field, including the hidden shop, `market-street`. The extra shot wasn’t ticked, so only oat milk was sent. What would the café’s server need to check, given that it can’t trust the browser? That the drink is really on the menu. That the size is small or large. That the quantity is a whole number from 1 to 20. That the pick-up time is within opening hours, and in the future.

And that the shop exists. In fact, the price shouldn’t come from the form at all: the server should look it up. That list of checks is exactly the kind of code you wrote in Chapter 10, and you’ll write it for real when TaskFlow receives forms.

### The order form with only a keyboard

{{picture 12-079-0 | The order form with only a keyboard. Real output: the focused element after each press of Tab; $ # order.html: press Tab 12 times; Tab 1: Home; Tab 2: Menu; Tab 3: Order ahead; Tab 4: drink; Tab 5: Tab 6: x-oat; Tab 7: x-shot; Tab 8: qty; Tab 9: oname; Tab 10: pickup; Tab 11: pickup; Tab 12: pickup}}

Many people use forms with only a keyboard, either by choice, or because they can’t use a mouse. So I tested the order form with the Tab key, and recorded which control had the focus after each press. Here’s the real result. First the three nav links. Then the drink. Then the size: notice that Tab stops on the radio group only once. Inside a group, you move between the options with the arrow keys.

Then the two extras, the quantity, and the name. And then the pick-up time takes three presses: Chromium’s time box has separate parts for the hours, the minutes, and AM or PM. The order follows the HTML from top to bottom, which is one more reason to write your HTML in a sensible order. Try this on every form you build: if you can’t complete it with the keyboard alone, some people can’t complete it at all.

### Where this is going: forms in ASP.NET Core

{{picture 12-080-0 | Where this is going: forms in ASP.NET Core. GET POST /tasks/new; the server sends the empty; C# checks them Redirect to /tasks; the browser GETs the new list; the browser sends and creates a; form name=value pairs}}

Here’s a preview of how TaskFlow will use forms from Chapter 17. You don’t need to remember this yet. It’s just to show where everything in this chapter fits. The browser GETs a page, which contains an empty New task form, like the one you built. The user fills it in and submits it with POST. TaskFlow’s C# code receives the fields, checks them again, and creates a TaskItem. If something’s wrong, it sends the form back, with a message.

If everything’s fine, it tells the browser to go to the task list, which it GETs. Sending the browser to a new page after a POST means pressing refresh won’t send the form twice. This pattern is called Post, Redirect, Get, and you’ll build it for real.

## Challenge {: data-t="3527" }

### Challenge: a job application, with a file

1. **Two fieldsets:** About you (name, email) and The job (role, start date, CV).
2. **File upload:** `<input type="file" accept=".pdf" required>`.
3. **enctype:** files need `method="post"` and `enctype="multipart/form-data"`.
4. **Test:** upload a PDF and read what FormEcho reports.
5. **Extra:** remove the enctype, and compare what arrives.

This chapter’s challenge: Sunny Café is hiring, and needs an application form that accepts a CV. Two fieldsets: about you, with a name and email, and the job, with a role drop-down, an earliest start date, and the CV. The CV uses `<input type="file">`, which shows a button to choose a file. `accept=".pdf"` asks the browser to offer only PDF files. It’s a hint for the file picker, not a real check, and the server must check the file too.

A form that sends files needs two things: `method="post"`, and the enctype attribute, set to `multipart/form-data`. Enctype means encoding type: how the form’s data is packed into the request. Test it with any PDF, and read what FormEcho reports. Then remove the enctype, and compare.

[Write it here and check it](practice.md#job-form){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The form, with `method="post"` and `enctype="multipart/form-data"`.

{{code 12/FormEcho/wwwroot/apply.html 3-18}}

And the file input, required, accepting PDFs. Its label also tells people what’s expected: a PDF, at most 2 megabytes. The browser can’t enforce the size limit: only the server can.

{{code 12/FormEcho/wwwroot/apply.html 29-44}}

{{picture 12-084-1 | Challenge, in the browser. Work with us; you; Full name Sam Example Email; The job; Role Barista Earliest start date Your CV (PDF, at most 2 MB) sample-cv.pdf}}

The real screenshot, filled in. The file input shows a Choose File button, and the name of the chosen file: `sample-cv.pdf`, a small made-up file I created for this test.

</details>

### Challenge: with and without enctype

{{picture 12-085-0 | Challenge: with and without enctype. Terminal real output from FormEcho; $ # with enctype="muLtipart/form-data"; POST /echo; name = "Sam Example"; email = "ana@example.com"; role = "barista"; start = "2026-12-01"; cv = "(a file: sample-cv.pdf, 10,801 bytes, application/pdf)"}}

With the enctype, FormEcho received the text fields, and a real file: `sample-cv.pdf`, 10,801 bytes, of type `application/pdf`. In a real application, the server would check the type and the size, and save it somewhere safe.

{{picture 12-086-0 | Challenge: with and without enctype. Terminal real output from FormEcho; $ # the same form without enctype; POST /echo; name = "Sam Example"; email = "ana@example.com"; role = "baker"; start = ""; cv = "sample-cv.pdf"}}

Without the enctype, the form still submits without any error. But the server received only the file’s name, as text, and none of its contents. This is a very common mistake, and a confusing one, because nothing looks wrong. So, every form with a file input needs `method="post"`, and `enctype="multipart/form-data"`.

## Independent practice {: data-t="3705" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: A customer survey** | A 1-to-5 rating with radio buttons in a fieldset, checkboxes for what people had, a date of visit, and a textarea for ideas. |
| **B: Book a meeting room** | A required room drop-down, a date no earlier than 9 November, a start time on the half hour (step), 1 to 4 hours, and an optional checkbox. |

And two independent exercises, described fully on the [practice page](practice.md), with solutions in FormEcho’s wwwroot folder. Practice A: a customer survey. A rating from one to five, as radio buttons in a fieldset. Checkboxes for what the customer had. A date of visit, and a text area for ideas. Practice B: a meeting room booking form. A required drop-down for the room. A date that can’t be earlier than the ninth of November. A start time that must be on the hour or half hour: look up the step attribute on MDN. A number of hours, from one to four. And an optional checkbox for coffee.

[Write A here and check it](practice.md#survey-form){ .btn } [Write B here and check it](practice.md#booking-form){ .btn }

### Practice B: the real checks

{{picture 12-088-0 | Practice B: the real checks. Screenshot. Real output: Chromium's validation messages, then FormEcho's console; $ # date 2026-11-05, when min is 2026-11-09; Value must be 11/09/2026 or later. $ # start time 09:45, with step="1800" (30 minutes, in seconds); Please enter a valid value. The two nearest valid values are 9:30 and 10:00 AM. $ # a valid booking; POST /echo; room = "Large"; DueDate = "2026-11-12"; from = "09:30"; hours = "2"; coffee = "yes"}}

Here’s how the solution behaves, for real. A date before the minimum: value must be 11/09/2026 or later, shown in this browser’s American format. A start time of 9:45 when `step` is 1800 seconds, which is 30 minutes: please enter a valid value. The two nearest valid values are 9:30 and ten o’clock. A very helpful message. And a valid booking, as FormEcho received it: the large room, on the twelfth, from 9:30 for two hours, with coffee.

### Practice A: what a solution looks like

{{picture 12-089-0 | Practice A: what a solution looks like. A screenshot of the page in the browser. The text of the lesson describes it.}}

And a real screenshot of the survey solution, for Practice A: the rating as five radio buttons in a fieldset, the checkboxes in another, a date, and a text area for ideas.

### Practice A: what was sent

{{picture 12-090-0 | Practice A: what was sent. Terminal real output from FormEcho; $ # a rating of 4, coffee and cake, a date, and an idea; POST /echo; rating = "4"; had = "coffee"; had = "cake"; visit = "2026-11-03"; ideas = "More vegan cakes, please"}}

And what it sent: rating four, had twice for coffee and cake, the date of the visit, and the idea: more vegan cakes, please.

## Common mistakes {: data-t="3829" }

### Mistake: an input with no name

{{picture 12-091-0 | Mistake: an input with no name. Screenshot. http://localhost:5080/missing-name.html; Feedback; Your name Ben Comment Send; Chromium}}

Now the common mistakes, starting with the most common of all. This feedback form looks perfect. Ben typed his name and a comment: great cake. It’s a real screenshot, just before pressing Send.

### ...-and the comment is lost

{{picture 12-092-0 | ...-and the comment is lost. Terminal real output from FormEcho; # what arrived; POST /echo; fname = "Ben"; $ # the comment's input in missing-name.html; <input type="text" id="comment">}}

But here’s what really arrived: only `fname = "Ben"`. The comment vanished, with no error anywhere. The reason: the comment’s input has an id, for its label, but no name attribute. The browser only sends controls that have a name. So whenever data seems to go missing, check the name first. FormEcho makes this kind of mistake easy to spot, which is exactly why it’s worth looking at what arrives.

### When data goes missing: a checklist

1. **Is it inside the form?** Controls outside the form element aren’t sent.
2. **Does it have a name?** No name, nothing sent.
3. **Is it disabled?** Disabled controls aren’t sent; use readonly to show and send.
4. **Is it ticked?** Unticked checkboxes and radio buttons send nothing.
5. **Is it a file?** Files need `method="post"` and `enctype="multipart/form-data"`.

Data going missing is the most common form problem. Here’s a checklist to work through, in order. Is the control inside the form element? Controls outside it aren’t sent with it. Does it have a name? As you just saw. Is it disabled? Disabled controls are never sent. If you need to show a value and send it, use readonly. Is it a checkbox or radio button that isn’t ticked? Then nothing is sent, which is normal.

And is it a file? Files need post, and the multipart encoding, which you’ll meet in this chapter’s challenge. And of course, look at what the server actually received, which is what FormEcho is for. In real projects, the browser’s developer tools have a Network panel that shows every request, and what it sent.

### Mistake: a password sent with GET

{{picture 12-094-0 | Mistake: a password sent with GET. Real output: the browser's address after Log in, and FormEcho's console; $ # Login-get.html uses method="get". After pressing Log in, the address was; :5080/echo; $ # what arrived; GET /echo?user=ana&pass=MySecret%2142; user = "ana"; pass = "MySecret! 42"}}

Second mistake: a login form that uses GET. Here’s the real address after logging in: the password is right there in the address bar. The exclamation mark was encoded as `%21`. That address is now in the browser’s history, where anyone using the computer can see it. It may be in server logs, and if the page is shared, the password goes with it. Login forms, and anything private, must always use POST. And on a real site, always over HTTPS, which encrypts the request, whichever method you use.

### Common mistakes, and how to spot them

| Mistake | What happens | Fix |
| --- | --- | --- |
| No name attribute | That field is never sent | Give every control a name |
| label for doesn’t match the id | Clicking the label does nothing | Check for and id match |
| Radio buttons with different names | You can choose several at once | One name per group |
| Placeholder instead of a label | The hint disappears while typing | Always a real label |
| GET for passwords or private data | Data shows in the address and history | `method="post"` |
| Trusting browser validation | Bad data reaches the server anyway | Check again on the server |
| A button inside a form without a type | It submits the form | `type="button"` for other jobs |

Here are the common mistakes, in one place. A control with no name: it’s never sent, as you just saw. A label whose for doesn’t match the input’s id: clicking it does nothing, and screen readers can’t connect them. The validator I used doesn’t catch this, so test it yourself: click every label, and check the cursor jumps into its box. Radio buttons with different names: they’re no longer one group, so people can choose several.

A placeholder used instead of a label: the hint disappears as soon as someone starts typing, and it’s often too faint to read. GET for passwords or private data. Trusting the browser’s validation: bad data still reaches the server, as curl showed. And a button inside a form without a type. Buttons in a form submit it by default. If a button does something else, like showing a hint with JavaScript, give it `type="button"`.

## Debugging exercise {: data-t="4056" }

### Your turn: fix this form

{{code 12/FormEcho/wwwroot/fix-me.html 11-26}}

Your turn to debug. This loyalty club form, `fix-me.html`, passes the validator, but it has three mistakes. Find them by reading, then test it in the browser with FormEcho. Look carefully at the name and phone fields: their labels, ids, and names. And at the favourite drink group.

[Repair it here and check it](practice.md#fix-form){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 12/FormEcho/wwwroot/fix-me.html 11-26}}

{{picture 12-097-1 | Fix me: what really happened. Screenshot. Real output: Chromium checks, then FormEcho's console; # clicked the Name Label: the focus went to; BODY (nothing happened); $ # ticked Coffee, then Tea: both still ticked? [True, True] (yes, both); $ # what arrived; POST /echo; member = "Carla"; coffee = "coffee"; tea = "tea"}}

Here’s what happened when I tested it for real. Clicking the Name label did nothing: its `for` says `member`, but the input’s id is `member-name`. Ticking coffee, then tea, left both ticked: the radio buttons have different names, coffee and tea, so they aren’t one group. And FormEcho received the member’s name, and coffee and tea as two separate fields. But no phone number: the phone input has no name. Three mistakes, and only testing found them.

{{picture 12-098-0 | Fix me: the fixed form. Real output: the same checks on fix-me-fixed.html; # clicked the Name Label: the focus went to; $ # ticked Coffee, then Tea: [coffee, tea] ticked; [False, True] (only tea); # what arrived; POST /echo; member = "Carla"; phone = "+10000000000"; favourite = "tea"}}

And the fixed version, `fix-me-fixed.html`, with the label’s for corrected, a name on the phone, and both radio buttons named favourite. The same tests, for real. The label now moves the focus into the box. Ticking tea un-ticks coffee. And FormEcho receives the name, the phone, and one favourite: tea. A simple routine catches all three kinds of mistake: click every label, try every group, and read what the server receives.

</details>

## Common mistakes {: data-t="4181" }

### Tips for friendly forms

| Tip | Why |
| --- | --- |
| Ask only for what you need | Every extra field makes people give up |
| Labels above or beside every box | People can always see what a box is for |
| Say which fields are optional | Or which are required; don’t make people guess |
| Explain formats in the label | “3 letters, then 2 digits” beats “invalid format” |
| Use the right input type | The right keyboard on phones; fewer mistakes |
| Button text that says what happens | “Place order”, not “Submit” |

And some tips for forms that people find easy to use. Ask only for what you really need. Every extra field makes some people give up. Put a label above or beside every box, so people can always see what it’s for, even after they’ve typed. Say which fields are optional, as the TaskFlow form did with due date optional. Explain any required format in the label, before people make a mistake. Use the right input type, so phones show the right keyboard. And make the button say what will happen: place order, add task, create account. Not just submit.

### Before you call a form finished

1. **Validate the HTML:** html-validate, or validator.w3.org.
2. **Click every label:** the cursor should jump into its control.
3. **Keyboard only:** Tab through it, choose with the arrow keys, submit with Enter.
4. **Submit it empty, then wrong, then right:** read every message the browser shows.
5. **Read what arrives:** every name present, with the value you expected.
6. **Plan the server checks:** list what the server must check again.

Here’s a checklist to run before you call any form finished. It takes a few minutes, and catches nearly every problem in this chapter. Validate the HTML. Click every label, and check the cursor jumps into its control. Use the form with the keyboard only: Tab between controls, arrow keys inside radio groups and drop-downs, and Enter to submit. Submit it empty, then with wrong values, then with right ones, and read every message the browser shows. Read what actually arrives at the server: every name you expected, with the values you expected.

And write down the list of checks the server must do again. From Chapter 17, you’ll turn that list into C# code.
