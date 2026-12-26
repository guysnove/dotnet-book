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

### CHECKPOINT - PAUSE AND THINK

{{picture 30-079-0 | Question: The redirect goes to /tasks/5#steps. Does the server ever see "#steps"? A) Yes, in the path. B) Yes, in a header. C) No: the browser keeps the fragment and scrolls to id="steps". D) Only in Production. Note: Fragments never leave the browser.}}

A checkpoint. The redirect goes to `/tasks/5#steps`. Does the server ever see the `#steps` part?

<details class="answer" markdown="1"><summary>Show the answer</summary>

C. No. The fragment is for the browser only: it requests `/tasks/5`, then scrolls to the element with the id steps. That’s why the section needs that exact id.

</details>

### Step!Input: the rules, written once

{{code 30/TaskFlow/Models/StepInput.cs 1-12}}

`StepInput`: only what a visitor may send, the text. Not the done flag, not the position, not the task id. That’s Chapter 19’s over-posting lesson: a form can only change what its input class contains. Required, with a friendly message. String length, at most 120, which matches the database column. And a display name, used by the label. The API uses this same class, so its rules are identical.

### The checklist: _Steps.cshtml

{{code 30/TaskFlow/Views/Tasks/_Steps.cshtml 1-16}}

Now the views. The checklist is a partial view, `_Steps`, shown on a task’s page. Its model is the task. A section, with the id steps, which the redirect’s fragment scrolls to, and a heading. `aria-labelledby` connects the two, so screen readers announce the section as: checklist. The progress text, only when `StepProgress` isn’t null. The is string progress pattern checks and names the value in one go.

{{code 30/TaskFlow/Views/Tasks/_Steps.cshtml 23-38}}

Then one list item per step. Each tick is a form with one button, posting to the toggle action. The tag helpers build the address from `asp-controller`, `asp-action`, and the two route values. The button shows a tick or a circle. But a symbol alone tells a screen reader nothing useful. So `aria-pressed` says whether it’s on, and visually hidden text, from Chapter 17, gives the button a real name: done, buy boxes. And at `step.Text`, written with an at sign, is encoded automatically, as you saw in Chapter 27: a step called less than b greater than will show those characters, not bold text.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-083-0 | Question: A step's text is "<script>alert(1)</script>". What does @step.Text put in the page? A) A running script. B) The characters, encoded: &lt;script&gft;... C) Nothing. D) An error.}}

The remove form, the message for an empty checklist, and finally the add form, as another partial. Its model is the step input from `ViewData`, if the add action put one there, or else a new, empty one.

{{picture 30-084-0 | Question: A step's text is "<script>alert(1)</script>". What does @step.Text put in the page? A) A running script. B) The characters, encoded: &lt;script&gt;... C) Nothing. D) An error. Note: Razor's @ encodes by default; only Html.Raw would not.}}

A checkpoint. A step’s text is a script tag. What does at `step.Text` put in the page?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. The characters, encoded, so the browser shows them as text. Only `Html.Raw` would output them as HTML, which is exactly Chapter 27’s stored XSS case study.

{{code 30/TaskFlow/Views/Tasks/_AddStep.cshtml 1-13}}

The add form has its own partial, with `StepInput` as its model. Why separate? Because `asp-for` and `asp-validation-for` need a model with a Text property. The checklist’s model is a task, which has no Text. A label, visually hidden: the placeholder isn’t a label, and screen readers need one. The input, and the validation message for Text. When the add action shows the page again with an error, this is where the message appears, next to the box.

</details>

### Progress on the task list

{{code 30/TaskFlow/Views/Tasks/Index.cshtml 58-64}}

And the task list: under each title, the progress, but only for tasks with steps. Criterion four. The steps are already loaded, thanks to the Include in the repository.

### A task’s page, before any steps

{{picture 30-087-0 | A task’s page, before any steps. Screenshot. Chromium Development: Ana; TaskFlow (dev) Home Projects Accounts About task -1due in the next 2days Ana Sign out; Pack the old office; Priority; Due Saturday 14 November 2026 Status To do; Project Office move; Notes =; Added Sun 8 Nov 2026 Checklist; No steps yet. Break the task into small steps, and tick them off as you go. e.g. Buy boxes Add step Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 30}}

Here it is, running in Development. I registered Ana, and added a task: pack the old office, high priority, due in six days, in the office move project. Under the task’s details: the new checklist section. No steps yet, a sentence that says what to do, and the add form.

### Four steps added

{{picture 30-088-0 | Four steps added. Screenshot. Chromium - after adding four steps; Pack the old office; Priority; Due Saturday 14 November 2026; Status To do; Project Office move; Notes =; Added Sun 8 Nov 2026; Checklist; 0 of 4 steps done; Buy boxes Remove [0 Pack books Remove Label every box Book the van Remove; e.g. Buy boxes Add step Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 30}}

I added four steps, one at a time: buy boxes, pack books, label every box, book the van. After each one, the redirect brought me back here, and the address ended with hash steps. The progress says zero of four steps done.

### Two steps ticked

{{picture 30-089-0 | Two steps ticked. Screenshot. Chromium after ticking the first two steps; Pack the old office; Priority; Due Saturday 14 November 2026; Status To do; Project Office move; Notes; Added Sun 8 Nov 2026; Checklist; 2 of 4 steps done; Remove Pack-books Remove Label every box Remove [0] Book the van Remove; e.g. Buy boxes Add step Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 30}}

Then I ticked the first two. Their buttons turn green with a tick, and their text is crossed out, by the step done class in `site.css`. The progress: 2 of 4 steps done.

### What a screen reader is told

{{picture 30-090-0 | What a screen reader is told. Screenshot. Chromium - the step buttons: aria-pressed, then the visible text the whole name; $ # each button: [pressed] what you see its full text, hidden part included; [pressed=true] v Done: Buy boxes Done: Buy boxes; Remove Buy boxes Remove Buy boxes; [pressed=true] Done: Pack books v Done: Pack books; Remove Pack books Remove Pack books; [pressed=false] O Done: Label every box O Done: Label every box; Remove Label every box Remove Label every box; [pressed=false] O Done: Book the van O Done: Book the van … The picture shows more.}}

Crossed-out text is a visual clue. What about someone who can’t see it? Here’s what each button really contains, read from the page in Chromium. On the left of the bar, `aria-pressed` and the visible text: just a tick or a circle. On the right, the full text, including the visually hidden part: done, buy boxes. A screen reader announces: done, buy boxes, toggle button, pressed. Criterion two said: to everyone.

### Progress on the task list

{{picture 30-091-0 | Progress on the task list. Screenshot. Chromium - Ana's task list; TaskFlow (dev) Home Projects Accounts About task -1due in the next 2days Ana Sign out; My tasks; Quick list (the same tasks, through the API); 5 of 5 tasks still to do. Show: all Sort by: due date priority - title; Task Project Priority Due; Write report Quarterly report Fri 6 Nov Done Call supplier Office move Mon 9 Nov Done Renew licence Fri 13 Nov Done Office move Sat'14 Nov [Done] Plan team lunch Done; 2026 - TaskFlow - Privacy - Chapter 30}}

And Ana’s task list. Under pack the old office: two of four steps done. Criterion four, and the whole point of the user story: progress at a glance. The four sample tasks from Development show nothing extra, because they have no steps.

### An empty step

{{picture 30-092-0 | An empty step. Screenshot. Chromium after clicking Add step with an empty box; Pack the old office; Priority; Due Saturday 14 November 2026; Status To do; Project Office move; Notes; Added Sun 8 Nov 2026; Checklist; 2 of 4 steps done; Remove Label every box Remove Book the van Remove; e.g. Buy boxes Add step; Please write what the step is. Edit Back to my tasks; 2026 - TaskFlow - Privacy - Chapter 30}}

Now the unhappy paths. I clicked add step with the box empty. The task’s page came back, with the message under the box: please write what the step is. Look at the address: `/tasks/5/steps`. This page was shown by the add action, without a redirect, so that the message and the typed text survive.

### Too long: two layers of protection

{{picture 30-093-0 | Too long: two layers of protection. Screenshot. Chromium the add form's input, as the browser received it; $ # the <input> written by asp-for="Text"; <input class="form-control" placeholder="e.g. Buy boxes" type="text" data-val="true"; data-val-Length="A step can be at most 120 characters." data-val-Length-max="120"; data-val-required="Please write what the step is." id="Text" maxlength="120" name="Text"; value="">; $ # maxLength removed in the browser, then 130 characters sent; A step can be at most 120 characters.}}

Something I didn’t write myself: the input tag helper read string length 120 from step input, and wrote `maxlength="120"` in the HTML. The browser won’t even let you type 121 characters. It also wrote the data val attributes, for client-side validation, as in Chapter 19. But never trust the browser. I removed the maxlength attribute with a script, as an attacker could, and sent 130 characters. The server still refused: a step can be at most 120 characters. The browser’s check is for convenience; the server’s check is for safety.

### A step that tries to be HTML

{{picture 30-094-0 | A step that tries to be HTML. Screenshot. Chromium a step added through the API with the text <b>Bold?</b>; Pack the old office; Priority; Due Saturday 14 November 2026; Status To do; Project Office move; Notes; Added Sun 8 Nov 2026; Checklist; 2 of 5 steps done; Remove Remove Label every box Remove Book the van Remove Remove; e.g. Buy boxes Add step; 2026 - TaskFlow - Privacy - Chapter 30}}

And one more test of the pages: a step, added through the API, with the text: less than b greater than, bold, question mark, and the closing tag. On the page, it appears exactly as typed, tags and all, not in bold. Razor encoded it. If this had been a script tag, it would have been just as harmless: text, not code.

### On a phone

{{picture 30-095-0 | On a phone. Screenshot. Chromium - 390 px wide; Pack the old office Priority (High; Due Saturday 14 November 2026; Status To do; Project Office move; Notes; Added Sun 8 Nov 2026; Checklist; 2 of 4 steps done; Buy-boxes Pack books; Label every box; Book the van; e.g. Buy boxes; Edit Delete; 2026 - TaskFlow - Privacy Chapter 30; /tasks/5, 390 px wide}}

{{picture 30-095-1 | Question: Each tick is a small <form method="post">. Why not a link like <a href="/tasks/5/steps/1/toggle">? A) Links can't have buttons. B) A link sends GET; changing data with GET is unsafe (prefetching, crawlers, CSRF). C) Forms are faster. D) Links don't work in Razor.}}

On a phone, 390 pixels wide. The checklist needed no special work: each step is a flexible row, from Bootstrap’s d flex class, and the add form’s columns stack on small screens. The buttons stay large enough to tap.

### CHECKPOINT - PAUSE AND THINK

A checkpoint. Each tick is a small form that posts. Why not just a link?

<details class="answer" markdown="1"><summary>Show the answer</summary>

B. A link sends a get request, and gets must never change data. Browsers prefetch links, crawlers follow them, and another site could trigger them with an image tag. A post with a token is the safe way.

</details>

### An automatic accessibility check

{{picture 30-097-0 | An automatic accessibility check. Screenshot. Chromium axe-core, run in Chromium on two pages; # axe.run(document): violations; /tasks/5: 0 violations; /tasks: 0 violations}}

And an automatic accessibility check, with axe core, the tool from Chapter 14, run on the task’s page, with its checklist, and on the task list. No violations on either page. One note: TaskFlow’s content security policy blocked axe’s usual way of loading, as a script tag on the page. That’s the policy doing its job. So the test script evaluated axe through the browser’s developer protocol instead. And an automatic check finds only some problems. The `aria-pressed` and hidden text you saw earlier were decisions made by a person.

### CHECKPOINT - PAUSE AND THINK

{{picture 30-098-0 | Question: The add form has maxlength="120". Why does the server still check the length? A) In case the browser is old. B) Anyone can remove the attribute, or send a request without a browser. C) The database is slower without it. D) It doesn't need to.}}

A checkpoint. The form already has maxlength 120. Why does the server check the length too?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 30-098-2 | Question: The add form has maxlength="120". Why does the server still check the length? A) In case the browser is old. B) Anyone can remove the attribute, or send a request without a browser. C) The database is slower without it. D) It doesn't need to. Note: client-side checks are for convenience. Server-side checks are for safety.}}

B. Because anyone can remove the attribute, as I just did, or send a request without a browser at all, with curl or a script. The server is the only place you control.

</details>
