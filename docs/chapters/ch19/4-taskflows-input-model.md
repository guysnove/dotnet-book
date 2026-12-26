---
chapter: 19
lesson: 4
---

# TaskFlow’s input model

## TaskFlow: an input model {: data-t="2957" }

### Now TaskFlow

{{picture 19-063-0 | Now TaskFlow. A Taskinput model, rules for every field, and a form that refills itself; Plus a Notes field, an edit page, and protection against a common attack.}}

Now let’s bring all of this to TaskFlow. Its add a task form gets a model, with rules for every field, messages in the browser and on the server, and a form that refills itself. TaskFlow also gets two new features: an optional notes field for each task, and an edit page, so tasks can finally be changed. And editing brings a security question, which is this chapter’s case study.

### Models/TaskInput.cs

{{code 19/TaskFlow/Models/TaskInput.cs 5-19}}

Here’s the new model, `TaskInput`, in the Models folder. Notice its name. It’s not task item, the class the repository stores. It’s a separate class, describing only what the forms send. The comment on lines 5 and 6 says why: only the fields a visitor may change. No Id, and no Done. Keep that in mind. It’s the heart of the case study. Lines 9 to 11: Title. Required, with TaskFlow’s familiar message, and string length 80, with a minimum length of three, and one message for both limits.

Lines 13 to 15: Priority, required, and only High, Medium, or Low, starting at Medium. Lines 17 to 19: the due date, optional. And line 18, `DataType`, date. I added that line after a surprise, which you’ll see in a moment.

{{code 19/TaskFlow/Models/TaskInput.cs 18-33}}

Lines 21 to 23: Notes, new in this chapter, optional, up to 500 characters. `TaskItem` gets a Notes property too. And lines 26 to 32: a small static method, From, which copies a task item’s editable values into a task input. The edit page will use it.

### TaskRepository.Add, now taking a TaskInput

{{code 19/TaskFlow/Services/TaskRepository.cs 42-58}}

The repository changes to match. Add now takes a task input, instead of three separate values. It works out the next id itself, from the stored tasks. The visitor never chooses an id. Then it creates a new task item, copying the four allowed values one by one, and trimming the title’s spaces. Done isn’t mentioned, so it starts as false. This is the same careful, field by field copying you’ll see in Update: the stored object is built by the server, never handed over by the visitor.

### A surprise: the due date wasn’t a date picker

{{picture 19-067-0 | A surprise: the due date wasn’t a date picker. Real output - .NET SDK 10.0.114 - the Due input, before and after [DataType(DataType.Date)]; $ # before: DateOnly? Due, with no [DataType] (from curl); <input class="form-control" type="text" id="Due" name="Due" value="">; <input class="form-control" type="text" id="Due" name="Due" value="11/05/2026">; # after: [DataType(DataType.Date)] added; <input class="form-control" type="date" id="Due" name="Due" value="">; <input name="__Invariant" type="hidden" value="Due" /> … The picture shows more.}}

Here’s that surprise. My first version of task input had no data type line. I expected `asp-for` to write a date input, with a date picker, for a `DateOnly` property. Here’s what it really wrote, from curl. `type="text"`. A plain text box, not a date picker. And on the edit page, the value was 11 `/0` five `/2026`: month first, in the American style. A visitor in most other countries would read that as the eleventh of May. Chromium showed it in the box exactly like that: 11/05/2026.

The fix was one attribute: `DataType`, date. Here’s the real HTML afterwards: `type="date"`, and the value `2026-11-05`, year first, which is the format date inputs always use, whatever the visitor’s language. Plus another hidden `__Invariant` input, for reading it back the same way. The lesson isn’t really about dates. It’s this: always look at the HTML your tag helpers produce, at least once, for every new kind of field. Don’t assume.

### TasksController: Create, with a model

{{code 19/TaskFlow/Controllers/TasksController.cs 60-75}}

Here are the two Create actions, rewritten. Line 64: the GET returns View, with a new task input, so the form starts with Medium selected. Line 70: the POST now takes one task input, instead of three separate values.

{{code 19/TaskFlow/Controllers/TasksController.cs 71-86}}

Lines 72 to 77: a rule that doesn’t fit an attribute: a new task can’t be due in the past. It only applies to new tasks: an existing task can be overdue, and you should still be able to edit it. So it’s checked here, and if it fails, `ModelState.AddModelError` records the problem, against the Due property, exactly like an attribute would. Name of `input.Due` gives the text Due, checked by the compiler. Lines 79 to 82: if model state isn’t valid, for any reason, return the view, with the input. Everything the visitor typed comes back.

And lines 83 to 85: otherwise, add the task, set the message, and redirect, as before. The repository’s Add method now takes the task input, and trims the title. It’s in the code folder.

### Create(...): Chapter 17 and Chapter 19

{{picture 19-070-0 | Create(...): Chapter 17 and Chapter 19. Chapter 17; Create(string? title, string priority, DateOnly? due); if (string.IsNullOrWhiteSpace(title)); ViewData["Error"] = return View(); the form came back empty; Chapter 19; input) rules on one extra AddModelError if return View(input); the form comes back refilled}}

Let’s compare the old and new versions of the POST action, side by side. Chapter 17: three separate parameters, one hand-written check, an error message in `ViewData`, and return View, without a model. So the form came back empty. Chapter 19: one input model. The rules live on the model, plus one rule in the action that really belongs there. One check of model state. And return View, with the input, so everything comes back.

The action is about the same length, but it does far more, and adding a rule no longer means touching the action at all.

### Views/Tasks/Create.cshtml

{{code 19/TaskFlow/Views/Tasks/Create.cshtml 1-16}}

And the view. Line 1: `@model`, `TaskInput`. Line 8: a validation summary, with All, which lists every message at the top of the form. That helps visitors with long forms, and screen reader users, see everything that needs fixing in one place. Line 10: the form. It has an attribute, novalidate, which switches off the browser’s own built-in checks, from Chapter 12, so that only our messages appear, with our wording. The validation scripts add it too, but writing it means the server’s messages are used even if the scripts fail to load.

Then each field, with its three tag helpers: label, input, and validation span, for the title, the priority, the due date, and the new notes text area. And at the bottom, the scripts section, with the validation scripts.

### Two kinds of mistake

{{picture 19-072-0 | Two kinds of mistake. Screenshot. TaskFlow Home My tasks About; Add a task; Title; Please give the task a title. Priority Medium; Due date (optional); mm/dd/yyyy; Notes (optional); Add task Cancel; 2026 - TaskFlow - Privacy - Chapter 19; Empty title: caught in the browser; Real screenshots - Chromium - TaskFlow /tasks/new; TaskFlow Home My tasks About; Add a task; Anew task can't be due in the past. Title; Order new cups; Priority; Low; Due date (optional); 01/10/2026; A new task can't be due in the past. Notes (optional); Ask about the blue ones. … The picture shows more.}}

Here’s the new form in action. On the left: I clicked add task with an empty title. Please give the task a title, instantly, from the browser. No POST was sent. Then I typed a b, and pressed Tab: a title needs 3 to 80 characters. Still no POST. On the right, a different kind of mistake. I typed order new cups, chose Low, a due date of the tenth of January 2026 which is in the past, and a note.

The browser didn’t know the past date rule, because it’s written in the controller, so the form was posted. The server answered: a new task can’t be due in the past. Twice: in the summary at the top, and next to the date. And every value came back: the title Order new cups, the priority Low, the date, and the note, Ask about the blue ones.. Nothing to retype. When I changed the date to three days ahead, the task was added, and the browser went to the list.

### Where should a rule live?

{{picture 19-073-0 | Where should a rule live? Kind of rule; about one field; about several fields; depends on the situation; needs data, like 'title already used'; reusable, about one field; Where; an attribute; the action: AddModelError; a service, called by the action; your own attribute; Example; [StringLength(80, MinimumLength = 3)]; no extra shot with chocolate new tasks only: not in the past Chapter 24, with a database; [NoShouting]: practice B}}

You’ve now seen several places to put a rule. Here’s how to choose. A rule about one field goes in an attribute. That’s the most common case, and the only one the browser can also check. A rule about several fields goes in Validate, on the model. A rule that depends on the situation, like new tasks only, goes in the action, with `AddModelError`. A rule that needs data, like checking that a title isn’t already used, belongs in a service that the action calls.

You’ll write rules like that when TaskFlow has a database. And a rule you’ll reuse on many properties can become your own attribute, as you’ll do in practice B.

### Good forms are kind to people

{{picture 19-074-0 | Good forms are kind to people. Labels, always; visible labels connected with for and id; placeholders are not labels. Keep their typing; return View(input): never make people retype. Say what's optional; '(optional)' in the label beats a mystery asterisk. Show all problems; a summary at the top, and each message next to its field. Specific messages; title needs 3 to 80 not 'Invalid input'. The right input type; date, email, number: better keyboards and fewer mistakes.}}

Validation is also about kindness. Here are six habits of good forms, which TaskFlow now follows. Always use visible labels, connected to their fields. A placeholder, the grey text inside an empty box, disappears as soon as you type, so it can’t replace a label. Say which fields are optional, in words. TaskFlow’s labels say due date, optional. Write specific messages that say how to fix the problem, not just that there is one. Keep everything the visitor typed, when something is wrong. Show every problem: a summary for the overview, and each message next to its field. And use the right input types, so phones show the right keyboard, and browsers offer date pickers.

### With JavaScript off: the server does it all

{{picture 19-075-0 | With JavaScript off: the server does it all. Screenshot. Chromium, JavaScript off - a title of two spaces; TaskFlow Home About; Add a task; Please give the task a title. Title; Please give the task a title. Priority; Medium Due date (optional); mm/dd/yyyy; Notes (optional)}}

And with JavaScript switched off, I sent a title of just two spaces. The server caught it: required treats spaces as nothing. The summary at the top, the message under the field, and a red border around the title box. Where did the red border come from? When a field has an error, `asp-for` adds a class to it: input validation error. And the message span gets the class field validation error. I added three small rules to `site.css` for those classes: the red border, the message on its own line, and hiding the summary when it’s empty.

The rules are in the code folder. I also checked these pages with axe core, as in Chapter 14: the empty form, the form showing the server’s errors, and the edit form. Axe found no violations on any of them. The labels are connected to their fields. And when the browser scripts marked the title as invalid, they also added `aria-invalid`, and `aria-describedby`, pointing at the message, so screen readers announce it.

### The title box, after the browser found a problem

{{picture 19-076-0 | The title box, after the browser found a problem. Attribute; class; aria-invalid; aria-describedby; maxlength; data-val-length-min -max; Value (real); form-control input-validation-error; true; Title-error; 80; 3/80; Who added it; the validation scripts the validation scripts; the validation scripts asp-for, from [StringLength]; asp-for, from [StringLength]}}

Here’s what the title box looked like inside the browser, after the validation scripts found the two-letter title. These are its real attributes. The class input validation error was added, which my CSS turns into a red border. `aria-invalid`, true: screen readers announce the field as invalid. And `aria-describedby`, `Title-error`, added to connect the field with its error message for screen readers. You learned about both of these attributes in Chapter 14. Here, the scripts add them for you. I checked the server-rendered error page with axe core, which found no problems, but I didn’t test this page with a real screen reader, so do that yourself if accessibility matters for your project, and it should. And from `asp-for`, as before: maxlength, and the length rule for the browser, three and 80.

## Guided exercise 1 {: data-t="3722" }

### Guided exercise 1: FormsLab’s order form

{{picture 19-077-0 | Guided exercise 1: FormsLab’s order form. Build the Order model, OrderController and the form, then break it on purpose; Test with JavaScript on and off, read the HTML asp-for writes, and post bad data with curl to /bind.}}

Guided exercise one: build FormsLab’s order form yourself. Create the project, the Order model with its attributes, the controller, and the view with `asp-for`. Then test it the way you’ve just seen. With JavaScript on: an empty form, and some wrong fields. With JavaScript off: in Chrome’s developer tools, open the command menu with Control, Shift, and P, type JavaScript, and choose disable JavaScript. View the page source, and find the data val attributes, the hidden false for take away, and the `__Invariant` input. Finally, add the bind controller, and send it the three tests with curl.

### Guided exercise 1: steps and checks

{{picture 19-078-0 | Guided exercise 1: steps and checks. Step Check; 1. dotnet new mvc -n FormsLab; add Models/Order.cs; 2. OrderController: GET and POST /order, and /order/thanks; 3. Views/Order/Create.cshtml with asp-for, and Thanks.cshtml; 4. click Place order on an empty form; 5. Same with JavaScript off; 6. BindController, then the curl tests; dotnet build: errors; GET /order: 200; view source: data-val-*, hidden Takeaway=false; messages, and no POST in the Network tab; one POST; the same messages; the results you saw in tests 1 to 4}}

Here’s guided exercise one as a list of steps, each with a way to check it, so you always know whether you’re on track. Create the project and the model, and build. The controller, with the GET, the POST, and the thank you page. The two views, then view the source of `/order`. Test with JavaScript on, watching the Network tab: no POST should appear. Then with JavaScript off: one POST, and the same messages. And finally the bind controller, and the curl tests. Compare your results with mine.

## Guided exercise 2 {: data-t="3812" }

### Guided exercise 2: TaskFlow’s add-task form

{{picture 19-079-0 | Guided exercise 2: TaskFlow’s add-task form. Taskinput, the new Create actions and view, and the past-date rule; Test: empty, too short, too long, a past date, JavaScript off, and check the date input's HTML.}}

Guided exercise two: TaskFlow’s form. Create task input, with its attributes, including data type date. Add Notes to task item. Change the repository’s Add to take a task input. Rewrite both Create actions, and the view. Add the three CSS rules. Then test: an empty title, a title of two letters, and try to paste a title of 81 letters: the browser stops at 80, because `asp-for` wrote maxlength. Then a due date in the past, and everything again with JavaScript off. And look at the due date input’s HTML, before and after adding data type date, so you see the difference yourself.

### Where every value in TaskFlow comes from

{{picture 19-080-0 | Where every value in TaskFlow comes from. Value Source; Title, Priority, Due, Notes the posted form; the task id when editing the route: /tasks/1/edit; show and sort on the list the query string; only the Done button's own POST; a hidden field + a cookie; Done; the anti-forgery token; How we made sure; Taskinput has only these; [FromRoute]; unknown values ignored (Chapter 18); not in Taskinput; [ValidateAntiForgeryToken]}}

As you build, keep this table in mind. It lists every value TaskFlow receives from visitors, where it comes from, and what makes sure it can’t come from anywhere else. The four editable fields come only from the posted form, because task input has only those properties. The id when editing comes only from the address, because of from route, which you’ll add in exercise three. The list’s options come from the query string, and unknown values are ignored. Done can only change through the Done button’s own POST.

And the anti-forgery token proves the form came from TaskFlow itself. Thinking about every value like this is the core of secure form handling.
