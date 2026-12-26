---
chapter: 30
lesson: 4
---

# Step 4: the pages

### StepsController: the addresses

{{code 30/TaskFlow/Controllers/StepsController.cs 9-24}}

Step four: the pages. A new controller, `StepsController`. The comment at the top lists its three addresses: add, toggle and delete. The route attribute puts every action under `/tasks/{taskId}/steps`. The task id has the constraints you know from Chapter 18: int, and min one. So `/tasks/abc/steps` never reaches this code. The constructor asks for three services: the step repository, the task repository, and a logger. Dependency injection provides them.

### Adding a step

{{code 30/TaskFlow/Controllers/StepsController.cs 26-40}}

The add action: a post, with the anti-forgery check, like every form since Chapter 19. Its parameters: the task id from the route, with `FromRoute`, the lesson from Chapter 19’s case study: the id comes from the address, never from the form. And step input, bound from the form. If the input isn’t valid, show the task’s page again, with the typed text and the message, like Chapter 19’s forms. To do that, the action loads the task, puts the input in `ViewData`, and asks for the Details view of the Tasks folder, by its full path. Remember that line: it’s where two of the case study’s surprises came from.

{{code 30/TaskFlow/Controllers/StepsController.cs 33-48}}

Otherwise, add the step. Null means no such task, or not yours: the same 404 either way. Then a log message, and back to the checklist.

### Ticking, removing, and going back

{{code 30/TaskFlow/Controllers/StepsController.cs 51-66}}

Toggle and delete are short: ask the repository, and answer 404, or go back to the checklist. The conditional operator, question mark and colon, from Chapter 7, picks one of the two answers. Both routes add a step id, also with int and min one.

{{code 30/TaskFlow/Controllers/StepsController.cs 52-67}}

And `BackToChecklist`: a redirect to the task details route, by its name, with a third argument, the fragment, steps. That’s Post, Redirect, Get, from Chapter 17: after a form changes something, redirect, so refreshing the page doesn’t send the form again.

### Quick check

{{ask ch30-q41}}

### StepInput: the rules, written once

{{code 30/TaskFlow/Models/StepInput.cs 1-12}}

`StepInput`: only what a visitor may send, the text. Not the done flag, not the position, not the task id. That’s Chapter 19’s over-posting lesson: a form can only change what its input class contains. Required, with a friendly message. String length, at most 120, which matches the database column. And a display name, used by the label. The API uses this same class, so its rules are identical.

### The checklist: _Steps.cshtml

{{code 30/TaskFlow/Views/Tasks/_Steps.cshtml 1-16}}

Now the views. The checklist is a partial view, `_Steps`, shown on a task’s page. Its model is the task. A section, with the id steps, which the redirect’s fragment scrolls to, and a heading. `aria-labelledby` connects the two, so screen readers announce the section as: checklist. The progress text, only when `StepProgress` isn’t null. The is string progress pattern checks and names the value in one go.

{{code 30/TaskFlow/Views/Tasks/_Steps.cshtml 23-38}}

Then one list item per step. Each tick is a form with one button, posting to the toggle action. The tag helpers build the address from `asp-controller`, `asp-action`, and the two route values. The button shows a tick or a circle. But a symbol alone tells a screen reader nothing useful. So `aria-pressed` says whether it’s on, and visually hidden text, from Chapter 17, gives the button a real name: done, buy boxes. And at `step.Text`, written with an at sign, is encoded automatically, as you saw in Chapter 27: a step called less than b greater than will show those characters, not bold text.

The remove form, the message for an empty checklist, and finally the add form, as another partial. Its model is the step input from `ViewData`, if the add action put one there, or else a new, empty one.

{{code 30/TaskFlow/Views/Tasks/_AddStep.cshtml 1-13}}

The add form has its own partial, with `StepInput` as its model. Why separate? Because `asp-for` and `asp-validation-for` need a model with a Text property. The checklist’s model is a task, which has no Text. A label, visually hidden: the placeholder isn’t a label, and screen readers need one. The input, and the validation message for Text. When the add action shows the page again with an error, this is where the message appears, next to the box.

### Quick check

{{ask ch30-q42}}

### Progress on the task list

{{code 30/TaskFlow/Views/Tasks/Index.cshtml 58-64}}

And the task list: under each title, the progress, but only for tasks with steps. Criterion four. The steps are already loaded, thanks to the Include in the repository.

### A task’s page, before any steps

{{picture 30-087-0 | Screenshot. The page of the task “Pack the old office”. A section “Checklist” says “No steps yet. Break the task into small steps, and tick them off as you go.” Below it are a box and the button “Add step”.}}

Here it is, running in Development. I registered Ana, and added a task: pack the old office, high priority, due in six days, in the office move project. Under the task’s details: the new checklist section. No steps yet, a sentence that says what to do, and the add form.

### Four steps added

{{picture 30-088-0 | Screenshot. The checklist after adding four steps: Buy boxes, Pack books, Label every box, Book the van. Each has an empty tick button and a link “Remove”. Above them: “0 of 4 steps done”.}}

I added four steps, one at a time: buy boxes, pack books, label every box, book the van. After each one, the redirect brought me back here, and the address ended with `#steps`. The progress says “0 of 4 steps done”.

### Two steps ticked

{{picture 30-089-0 | Screenshot. The checklist after ticking two steps. Buy boxes and Pack books have a green ✓ and are crossed out. Above them: “2 of 4 steps done”.}}

Then I ticked the first two. Their buttons turn green with a tick, and their text is crossed out, by the step done class in `site.css`. The progress: 2 of 4 steps done.

### What a screen reader is told

```text
# each button: [pressed] what you see | its full text, hidden part included
[pressed=true] ✓ Done: Buy boxes | ✓ Done: Buy boxes
Remove Buy boxes | Remove Buy boxes
[pressed=true] ✓ Done: Pack books | ✓ Done: Pack books
Remove Pack books | Remove Pack books
[pressed=false] ○ Done: Label every box | ○ Done: Label every box
Remove Label every box | Remove Label every box
[pressed=false] ○ Done: Book the van | ○ Done: Book the van
Remove Book the van | Remove Book the van
```

Crossed-out text is a visual clue. What about someone who can’t see it? Here’s what each button really contains, read from the page in Chromium. On the left of the bar, `aria-pressed` and the visible text: just a tick or a circle. On the right, the full text, including the visually hidden part: done, buy boxes. A screen reader announces: done, buy boxes, toggle button, pressed. Criterion two said: to everyone.

### Progress on the task list

{{picture 30-091-0 | Screenshot. Ana’s task list. Under the title “Pack the old office”, small text says “2 of 4 steps done”. The other four tasks have no steps, and show nothing.}}

And Ana’s task list. Under pack the old office: two of four steps done. Criterion four, and the whole point of the user story: progress at a glance. The four sample tasks from Development show nothing extra, because they have no steps.

### An empty step

{{picture 30-092-0 | Screenshot. After clicking “Add step” with an empty box: the box has a red border, and red text says “Please write what the step is.” The four steps are still there.}}

Now the unhappy paths. I clicked add step with the box empty. The task’s page came back, with the message under the box: please write what the step is. Look at the address: `/tasks/5/steps`. This page was shown by the add action, without a redirect, so that the message and the typed text survive.

### Too long: two layers of protection

```text
# the <input> written by asp-for="Text"
<input class="form-control" placeholder="e.g. Buy boxes" type="text" data-val="true"
  data-val-length="A step can be at most 120 characters." data-val-length-max="120"
  data-val-required="Please write what the step is." id="Text" maxlength="120" name="Text"
  value="">
# maxlength removed in the browser, then 130 characters sent
A step can be at most 120 characters.
```

Something I didn’t write myself: the input tag helper read string length 120 from step input, and wrote `maxlength="120"` in the HTML. The browser won’t even let you type 121 characters. It also wrote the data val attributes, for client-side validation, as in Chapter 19. But never trust the browser. I removed the maxlength attribute with a script, as an attacker could, and sent 130 characters. The server still refused: a step can be at most 120 characters. The browser’s check is for convenience; the server’s check is for safety.

### A step that tries to be HTML

{{picture 30-094-0 | Screenshot. A fifth step was added through the API. The page shows its text as plain characters: <b>Bold?</b>. It isn’t bold.}}

And one more test of the pages: a step, added through the API, with the text: less than b greater than, bold, question mark, and the closing tag. On the page, it appears exactly as typed, tags and all, not in bold. Razor encoded it. If this had been a script tag, it would have been just as harmless: text, not code.

### On a phone

{{picture 30-095-0 | Screenshot. The same task page on a phone, 390 pixels wide. The details, the four steps and the “Add step” button are stacked in one column, and nothing is cut off.}}

On a phone, 390 pixels wide. The checklist needed no special work: each step is a flexible row, from Bootstrap’s d flex class, and the add form’s columns stack on small screens. The buttons stay large enough to tap.

### Quick check

{{ask ch30-q43}}

### An automatic accessibility check

```text
# axe.run(document): violations
/tasks/5: 0 violations
/tasks: 0 violations
```

And an automatic accessibility check, with axe core, the tool from Chapter 14, run on the task’s page, with its checklist, and on the task list. No violations on either page. One note: TaskFlow’s content security policy blocked axe’s usual way of loading, as a script tag on the page. That’s the policy doing its job. So the test script evaluated axe through the browser’s developer protocol instead. And an automatic check finds only some problems. The `aria-pressed` and hidden text you saw earlier were decisions made by a person.

### Quick check

{{ask ch30-q44}}
