---
chapter: 19
lesson: 5
---

# Editing a task

### TasksController: Edit, GET and POST

{{code 19/TaskFlow/Controllers/TasksController.cs 88-103}}

Now, editing. Two more actions in the tasks controller. Lines 89 to 99: the GET, at `/tasks/{id}/edit`. Find the task, or answer 404. Then fill a `TaskInput` from it, with `TaskInput.From`, and show the view. The id goes into `ViewData`, for the form’s address.

{{code 19/TaskFlow/Controllers/TasksController.cs 101-116}}

Lines 102 to 117: the POST. It receives the id, and a `TaskInput`. If `ModelState` isn’t valid, show the form again, with the values. Otherwise, ask the repository to update task number id with the new values, and redirect to the task’s details page, with a message. Look closely at line 104: `[FromRoute]`, on the id. And the comment above it: the id comes from the address, never from the form. That attribute wasn’t in my first version. The case study shows why it’s there, and what happened without it.

### TaskRepository.Update

{{code 19/TaskFlow/Services/TaskRepository.cs 60-76}}

And the repository’s new `Update` method. It finds the task by its id, and returns `false` if there isn’t one, so the action can answer 404. Lines 70 to 73: it copies exactly four values from the `TaskInput` onto the stored task: title, priority, due, and notes. Nothing else can change. `Id` and `Done` stay exactly as they were. Remember this line by line copying: it’s the reason the case study’s attack fails against the finished TaskFlow.

### Views/Tasks/Edit.cshtml

{{code 19/TaskFlow/Views/Tasks/Edit.cshtml 1-16}}

The edit view is almost the same as the Create view: the same model, the same fields, the same messages. Lines 3 and 4 read the id, and set the title. Line 11: the form posts to the Edit action, with `asp-route-id`, so its address is `/tasks/{id}/edit`. The rest is a copy of the Create form. Copying 20 lines of HTML isn’t great: if you add a field, you must remember to add it twice.

In Chapter 20, you’ll move the shared fields into one reusable piece, called a partial view. For now, the copy works, and the duplication is a known debt, written down.

### One POST, two possible endings

{{picture 19-085-0 | A diagram. POST /tasks/1/edit, with the form’s fields and the token, goes to binding and validation: a TaskInput, and ModelState. Valid? Yes: Update, then 302 to /tasks/1, with “Saved …”. No: return View(input), 200, the form refilled, with messages.}}

Here’s every form post in TaskFlow, in one picture. The browser posts the form. Model binding builds a `TaskInput`, and validation fills `ModelState`. The action asks: is it valid? If not, it returns the view: status 200, the same form, refilled, with the messages. The address doesn’t change, and nothing is saved. If it is valid, it saves, and redirects with 302, so refreshing can’t save twice. Two endings, and every form you write will have exactly these two.

### Editing ’Write report’

{{picture 19-086-0 | Two screenshots. Left, /tasks/1/edit, filled in with Write report, High and 11/05/2026. Right, /tasks/1 after saving: “Write the monthly report”, with the green message “Saved”, and the notes “Use the new template.”}}

And here it is. I opened `/tasks/1/edit`. Every field was already filled in: the title “Write report”, priority High, and the date, which, thanks to `DataType`, has the value `2026-11-05`, and shows as a proper date picker. I changed the title to “Write the monthly report”, and added a note about the new template. Then I clicked Save. The browser went to `/tasks/1`, with a green message saying that the task was saved. And the new notes row shows the note. The details view’s new Edit button leads back to the form.

### Details.cshtml: notes, a message, and an Edit button

{{code 19/TaskFlow/Views/Tasks/Details.cshtml 3-18}}

The details page changed a little too. Near the top, the same green `TempData` message as on the list, so “Saved”, followed by the title, appears after editing.

{{code 19/TaskFlow/Views/Tasks/Details.cshtml 29-44}}

A new row for the notes, showing a dash when there are none. And at the bottom, an Edit button, which is a link styled as a button, next to the link back to the list. Editing is a GET to a form, so a link is right here. Only the form’s submit changes data.

## Guided exercise 3 {: data-t="4207" }

### Guided exercise 3: editing tasks

> **Update in the repository, two Edit actions, an Edit view, and links.**
>
> Test: edit every field, an empty title, /tasks/99/edit, and refreshing after saving.

Guided exercise three: add editing to your TaskFlow. Add the `Update` method to the repository, the two Edit actions, with `[FromRoute]` on the id, the Edit view, and an Edit button on the details page. Show the `TempData` message on the details page too. Test: change every field, and check the details page. Try an empty title, with JavaScript on, and off. Open `/tasks/99/edit`, which should give the friendly 404: curl gave me 404 Not Found. And refresh the details page after saving: nothing should change.

[Write it here and check it](practice.md#safe-edit){ .btn }

### Editing with JavaScript off: an empty title

{{picture 19-090-0 | Screenshot with JavaScript off: “Edit task” after an empty title. The message “Please give the task a title.” appears twice, and the priority High, the date and the long notes are still in the form.}}

Here’s one of those tests, for real. With JavaScript off, I opened `/tasks/2/edit`, emptied the title, and saved. The server refused, with the summary, the message under the field, and the red border. The address is still `/tasks/2/edit`, so nothing was saved, and nothing was redirected. I also tried to put 501 characters in the notes. There was no notes error: the box’s `maxlength` attribute, from the `StringLength` of 500, stopped the text at 500 characters. So that rule only gets tested by the server when someone bypasses the browser, with curl, for example. Try it yourself.

### The forms on a phone

{{picture 19-091-0 | Two screenshots at phone size, 390 pixels wide. “Add a task” with the message for an empty title, and “Edit task” filled in. All fields use the full width.}}

And the same forms on a phone-sized screen. On the left, the add form after sending it empty: the message under the title fits the narrow screen, and the field is full width. On the right, the edit form, filled in, with the date picker showing the task’s due date. Bootstrap’s form classes did all the work. As always, check your own forms at phone size, in your browser’s responsive mode.

### Your test plan for this chapter’s TaskFlow

| Test | Expected (as in the real runs) |
| --- | --- |
| Add: empty title (JavaScript on) | message instantly, no POST |
| Add: “ab” | A title needs 3 to 80 characters. |
| Add: due date in the past | server message; every field refilled |
| Add: two spaces (JavaScript off) | summary + message + red border |
| Edit task 1, change title and notes | /tasks/1, “Saved …”, notes shown |
| /tasks/99/edit | 404, the friendly page |
| Edit task 1 + Done=true + Id=2 | task 1 changed only; task 2 untouched |

Here’s a complete test plan for your TaskFlow at the end of this chapter. Every expected result is what the real app did. The add form: an empty title, two letters, and a past date. Two spaces, with JavaScript off. Editing, and a missing task. And the attack: add `Done` and `Id` fields with the developer tools, and check that only task one changed. If all seven pass, your forms are solid.
