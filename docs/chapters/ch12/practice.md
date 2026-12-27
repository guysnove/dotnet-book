---
chapter: 12
---

# Practice for chapter 12

Write your page in the box and select “Check my answer”. You see your page while you type, and the check tells you what works and what does not yet. An exercise without a box is for your own editor.
{ .lead }

Your work is saved in this browser. The book’s own answers are at the end of the page, and each one opens only when you select it.

**Setup:** in `code/12/FormEcho`, run `dotnet run`, then open http://localhost:5080/ in your browser. Save your own pages in `FormEcho/wwwroot`, and set every form's `action` to `/echo`. FormEcho shows what it received, both in the browser and in the terminal. Stop it with Ctrl+C. Every solution below is already in `FormEcho/wwwroot`.

## Guided exercise 1 — a contact form (solution: `contact.html`)
`method="post"`. Name and email are both required, with the right types and `autocomplete="name"` / `"email"`. A Topic drop-down (A question, A booking, Feedback). A required Message `textarea` with `maxlength="500"`. Submit it empty, then filled in, and read FormEcho's output.

{{exercise contact-form}}

## Guided exercise 2 — a registration form (solution: `register.html`)
User name: required, 3–20 characters, `autocomplete="username"`. Email: required. Password: required, `minlength="8"`, `autocomplete="new-password"`. An optional date of birth. A required "I agree to the terms" checkbox.

{{exercise register-form}}

## Guided exercise 3 — TaskFlow's New task form (solution: `new-task.html`)
TaskFlow's header and nav, then a `main` with a form that matches Chapter 10's `TaskItem`:

- `Title`: text, required, max 100.
- `DueDate`: date, optional.
- `Priority`: select with Low / Medium (selected) / High.
- `Notes`: textarea, max 200.

{{exercise new-task-form}}

## Challenge — a job application with a file (solution: `apply.html`; for comparison: `apply-no-enctype.html`)
Two fieldsets: About you (name, email) and The job (role, earliest start date, CV). The CV uses `<input type="file" accept=".pdf" required>`. The form needs `method="post"` and `enctype="multipart/form-data"`. Upload any PDF; `code/12/sample-cv.pdf` is a small made-up one. Then remove the `enctype` and compare what arrives.

{{exercise job-form}}

## Independent practice A — a customer survey (solution: `survey.html`)
A 1–5 rating (radio buttons in a fieldset, one required), checkboxes for what the customer had, a date of visit, and a textarea for ideas.

{{exercise survey-form}}

## Independent practice B — book a meeting room (solution: `booking.html`)
A required room drop-down, a date no earlier than 2026-11-09 (`min`), a start time on the hour or half hour (`step="1800"`, between 08:00 and 18:00), 1–4 hours, and an optional coffee checkbox.

{{exercise booking-form}}

## Predict, then check (`predict.html`)
Before you submit it, write down exactly which names and values will arrive.

{{ask ch12-sent}}

## Debugging hunt (`fix-me.html`; fixed: `fix-me-fixed.html`)
It passes the validator, but it has three mistakes. Click every label, try the radio buttons, and read what arrives.

{{exercise fix-form}}

## Answers

All solutions are in `code/12/FormEcho/wwwroot`. The results below are real. Chromium (headless Playwright) filled in and submitted each form, and FormEcho printed what it received. Validation messages were read from Chromium's `validationMessage`, in American English, so other browsers and languages word them differently.

<details class="answer" markdown="1"><summary>Exercise 1 — contact.html</summary>

```
POST /echo
  name = "Ana Silva"
  email = "ana@example.com"
  topic = "booking"
  message = "Can I book a table for 6 on Saturday?"
```

</details>

<details class="answer" markdown="1"><summary>Exercise 2 — register.html</summary>

- Empty submit: "Please fill out this field." (user name, email and password) and "Please check this box if you want to proceed." (terms).
- 5-character password: "Please lengthen this text to 8 characters or more (you are currently using 5 characters)."
- Valid: `username`, `email`, `password`, `birthdate`, `terms = "yes"` were all sent.

</details>

<details class="answer" markdown="1"><summary>Exercise 3 — new-task.html</summary>

```
POST /echo
  Title = "Write report"
  DueDate = "2026-11-12"
  Priority = "High"
  Notes = "Include the October figures"
```
The names match `TaskItem`'s property names, and the option values match the `TaskPriority` enum. That's what ASP.NET Core will rely on in Chapter 17.

</details>

<details class="answer" markdown="1"><summary>Challenge — apply.html</summary>

- With `enctype="multipart/form-data"`, the file arrives: `cv = "(a file: sample-cv.pdf, 10,801 bytes, application/pdf)"`.
- Without the `enctype` (`apply-no-enctype.html`), only the file name arrives: `cv = "sample-cv.pdf"`. There is no error.
- `accept` only filters the file picker. The 2 MB limit and the file type must be checked on the server.

</details>

<details class="answer" markdown="1"><summary>Practice A — survey.html</summary>

`rating = "4"`, `had = "coffee"`, `had = "cake"`, `visit = "2026-11-03"`, `ideas = "More vegan cakes, please"`

</details>

<details class="answer" markdown="1"><summary>Practice B — booking.html</summary>

- 2026-11-05: "Value must be 11/09/2026 or later."
- 09:45 with `step="1800"`: "Please enter a valid value. The two nearest valid values are 9:30 AM and 10:00 AM."
- Valid: `room = "large"`, `date = "2026-11-12"`, `from = "09:30"`, `hours = "2"`, `coffee = "yes"`.

</details>

<details class="answer" markdown="1"><summary>Predict — predict.html</summary>

Only 4 of the 7 controls are sent: `city = "Lisbon"`, `news = "yes"`, `table = "t2"`, `source = "newsletter"`.

- Nickname has no `name`.
- Offers isn't ticked.
- Country is `disabled`.

</details>

<details class="answer" markdown="1"><summary>Debugging hunt — fix-me.html</summary>

1. `<label for="member">`, but the input's id is `member-name`. Clicking the label left the focus on `BODY`.
2. The phone input has no `name`, so it is never sent.
3. The radio buttons are named `coffee` and `tea`, so both could be ticked at once (`[True, True]`).

`fix-me-fixed.html` sends `member`, `phone` and a single `favourite = "tea"`.

</details>

<details class="answer" markdown="1"><summary>The case study — order.html</summary>

- Empty submit: "Please select an item in the list." (drink), "Please select one of these options." (size), and "Please fill out this field." (name, pick-up).
- Pick-up at 18:30: "Value must be 5:30 PM or earlier."

What the server must still check: the drink is on the menu, the size is small or large, the quantity is a whole number from 1 to 20, the pick-up time is within opening hours and in the future, and the shop exists. It should also look up the price itself and never trust a price from the form.

</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/12).
