---
chapter: 12
lesson: 5
---

# Guided exercises

## Guided exercise 1 {: data-t="2606" }

### Exercise 1: a contact form

1. **Method:** post, to `/echo`.
2. **Name and email:** both required, with the right types and autocomplete.
3. **Topic:** a drop-down: A question, A booking, Feedback.
4. **Message:** a required textarea, at most 500 characters.
5. **Test:** submit it empty, then filled in, and read FormEcho’s output.

Guided exercise one: a contact form. Save it in FormEcho’s wwwroot folder as `contact.html`, so you can open it at `localhost:5080/contact.html`. It should use the POST method, and send to `/echo`. A message is private, so POST is right. A name and an email address, both required, with the right input types, and the autocomplete values `name` and `email`. A drop-down list for the topic, with three options. A required text area for the message, with a maximum of 500 characters.

Then test it: submit it empty to see the validation, then fill it in and read what FormEcho received. Every control needs a label.

[Write it here and check it](practice.md#contact-form){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 12/FormEcho/wwwroot/contact.html 11-26}}

Here’s one answer. The name and email inputs are required, and each has an autocomplete value. Notice the ids, `c-name` and `c-email`, are different from the names, name and email. The id is for the label. The name is what’s sent. They’re often the same, but they don’t have to be. The topic drop-down, with simple values.

{{code 12/FormEcho/wwwroot/contact.html 19-34}}

And the message text area, required, with maxlength 500. Maxlength actually stops people typing more than 500 characters, rather than showing a message.

</details>

### Exercise 1: what was sent

{{picture 12-059-0 | Exercise 1: what was sent. Terminal real output from FormEcho; $ after filling in the contact form and pressing Send message; POST /echo; name = "Ana Silva"; email = "ana@example.com"; topic = "booking"; message = "Can I book a table for 6 on Saturday?"}}

And FormEcho’s real output: four fields, name, email, topic, and message. The topic arrived as booking, its value, not the text A booking. If your output looks like this, your form works.

## Guided exercise 2 {: data-t="2742" }

### Exercise 2: a registration form

1. **User name:** required, 3 to 20 characters, `autocomplete="username"`.
2. **Email:** required, type email.
3. **Password:** required, at least 8 characters, `autocomplete="new-password"`.
4. **Date of birth:** an optional date.
5. **Terms:** a required checkbox: I agree to the terms.

Guided exercise two: a registration form, the kind that every web application has, including TaskFlow, later. A user name, required, from 3 to 20 characters. An email address, required. A password of at least eight characters. `autocomplete="new-password"` tells password managers to suggest a new, strong password. An optional date of birth. And a required checkbox: I agree to the terms. A required checkbox must be ticked before the form can be sent.

[Write it here and check it](practice.md#register-form){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The user name and password, with their length rules.

{{code 12/FormEcho/wwwroot/register.html 10-25}}

And the checkbox, with value yes and required. Notice the checkbox comes before its label, which is the usual order for checkboxes and radio buttons.

{{code 12/FormEcho/wwwroot/register.html 19-34}}

| What I did | Chromium’s real message, or what was sent |
| --- | --- |
| Pressed Create account with everything empty | Please fill out this field. (and the same for email and password) |
| Left the terms box unticked | Please check this box if you want to proceed. |
| Typed a 5-character password | Please lengthen this text to 8 characters or more (you are currently using 5 characters). |
| Filled everything in correctly | Sent: username, email, password, birthdate, terms |

I tested the form in Chromium. Here are the real results. With everything empty: please fill out this field, for each required text field. The unticked terms box: please check this box if you want to proceed. The date of birth had no message, because it’s optional. A five-character password: please lengthen this text to eight characters or more. And with everything correct, all five fields were sent: username, email, password, birthdate, and terms, with the value yes.

One reminder: a minimum length is a start, but the server must check passwords properly too, and store them safely. The security chapters cover exactly how.

</details>

### Useful autocomplete values

| autocomplete= | For |
| --- | --- |
| `name` / `given-name` / `family-name` | A full name, first name, last name |
| `email` | An email address |
| `tel` | A phone number |
| `street-address` / `postal-code` | Parts of an address |
| `username` | A login name |
| `current-password` / `new-password` | Logging in / creating a password |
| `off` | Don’t suggest saved values (use rarely) |

The autocomplete attribute is easy to forget, and it makes a big difference, especially on phones. Here are the values you’ll use most. `name`, `given-name`, and `family-name`, for names. `email` and `tel`, for contact details. `street-address` and `postal-code`, for addresses. `username`, for a login name. `current-password` on a login form, and `new-password` on a sign-up or change-password form. Password managers rely on these two to fill in, or suggest, the right password.

And `off`, which asks the browser not to suggest saved values. Use it rarely, for things like one-time codes. The full list is on MDN, under the autocomplete attribute.

## Guided exercise 3 {: data-t="2935" }

### Exercise 3: TaskFlow’s New task form

1. **Title:** required, at most 100 characters, `name="Title"`.
2. **Due date:** an optional date, `name="DueDate"`.
3. **Priority:** a drop-down: Low, Medium (selected), High, `name="Priority"`.
4. **Notes:** a textarea, at most 200 characters, `name="Notes"`.
5. **Page:** TaskFlow’s header and nav from Chapter 11, and a main.

Guided exercise three: the form that TaskFlow users will use to add a task. Look back at Chapter 10’s TaskItem class, because this form should match it. A required title, at most a hundred characters. Give it the name Title, with a capital T. An optional due date, named DueDate. Remember, in TaskItem, the due date was a nullable DateTime. A drop-down for the priority, with Low, Medium, and High, where Medium is selected to begin with, just like TaskItem’s default.

And a notes text area, at most 200 characters, the same rule as Chapter 10’s Notes property. Put it in a page with TaskFlow’s header and nav from Chapter 11.

[Write it here and check it](practice.md#new-task-form){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

Here’s one answer. The names are Title, DueDate, Priority, and Notes: exactly the names of TaskItem’s properties. That’s not a coincidence. ASP.NET Core matches form field names to property names, so a field called Title fills a property called Title.

{{code 12/FormEcho/wwwroot/new-task.html 18-34}}

The option values are Low, Medium, and High: exactly the names in the TaskPriority enum. Remember `Enum.TryParse` from Chapter 10? That’s how text like High becomes `Priority.High`. And the selected attribute makes Medium the starting choice.

{{code 12/FormEcho/wwwroot/new-task.html 21-36}}

The real screenshot, filled in: write report, due on the twelfth of November, high priority, with a note.

</details>

### Exercise 3, filled in

{{picture 12-069-0 | Exercise 3, filled in. A picture. The text of the lesson describes it.}}

{{picture 12-069-1 | Exercise 3: what TaskFlow will receive. Terminal - real output from FormEcho; $ # after pressing Add task; POST /echo; Title = "Write report"; DueDate = "2026-11-12"; Priority = "High"; Notes = "Include the October figures"}}

And the real output. Title, DueDate, Priority, and Notes. The due date is `2026-11-12`, a format that C#’s DateTime can read directly. And Priority is High, which matches the enum. So you’ve just designed the bridge between a web page and a C# object. In Chapter 17, instead of FormEcho, TaskFlow’s own code will receive these four fields, create a TaskItem from them, and check them again on the server, because, as you know, you never trust the client.

### From TaskItem’s properties to form controls

| TaskItem property (Chapter 10) | Form control | Why |
| --- | --- | --- |
| Id (int, never changes) | none | The server chooses ids |
| Title (string, not blank) | text, required | Must have a title |
| DueDate (DateTime?) | date, optional | No date is a valid answer |
| Priority (TaskPriority enum) | select with Low, Medium, High | Only enum values are possible |
| Notes (max 200) | textarea, `maxlength="200"` | Same rule as the class |
| IsDone (bool) | none here; a checkbox later | New tasks aren’t done yet |

Here’s how each TaskItem property became a form control. This is exactly the thinking you’ll do for every form in TaskFlow. The Id has no control at all. The server chooses ids, and users should never be able to pick or change them. The Title is a required text box, matching the class’s rule that a title can’t be blank. The DueDate is an optional date, because TaskItem’s due date is nullable. The Priority is a drop-down with exactly the enum’s three values.

The Notes are a text area with the same 200-character limit as the class. And IsDone has no control on this form, because a new task isn’t done yet. Later, the task list will have a checkbox to mark tasks done. Notice that every rule appears twice: in the form, for friendliness, and in the class, for safety.
