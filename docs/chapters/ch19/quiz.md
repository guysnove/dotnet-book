---
chapter: 19
---

# Quiz and summary for chapter 19

## Quiz

{{quiz}}

## What to remember

### What you learned in this chapter

{{picture 19-124-0 | What you learned in this chapter. Model binding fills objects from form fields by name, converting types; Validation attributes: Required, StringLength, Range, EmailAddress, AllowedValues... ModelState.IsValid, AddModelError, and return View(input) to refill the form; asp-for, asp-validation-for, asp-validation-summary; [Display], [DataType]; Browser checks for comfort, server checks for safety: always both; Input models and [FromRoute] prevent overposting}}

Let’s sum up. Model binding fills your action’s parameters, including whole objects, from the form’s fields, by name, converting the text into the right types. Validation attributes describe the rules once, on the model. Model state collects every problem. Add model error adds your own. And returning the view with the same input refills the form. `asp-for` builds the fields from the model, including the rules for the browser, and the validation tag helpers show the messages. Browser checks give instant feedback. Server checks are the ones you can trust. You always need the server’s. And input models, plus from route, stop visitors from changing what they shouldn’t.

### TaskFlow at the end of Chapter 19

{{picture 19-125-0 | TaskFlow at the end of Chapter 19. Request; GET /tasks/new; POST /tasks/new; GET /tasks/{id}/edit; POST /tasks/{id}/edit; GET /tasks/{id}; Answer; the form, from a new; invalid: the form again, refilled - valid: add, then 302 to /tasks; the form, filled from the task (or 404); invalid: the form again - valid: Update, then 302 to /tasks/{id}; details, now with notes, an Edit button and 'Saved' messages}}

And here’s what TaskFlow’s forms do now. Adding a task: the form starts from a new task input. An invalid post shows the form again, refilled. A valid one adds the task, and redirects. Editing: the form is filled from the stored task. An invalid post shows it again. A valid one updates only the four allowed fields, and redirects to the details page. And the details page shows notes, an edit button, and the saved message.

### This chapter’s real surprises

{{picture 19-126-0 | This chapter’s real surprises. What expected What really happened Lesson; [DataType(DataType.Date)]; DateOnly > a date picker a text box, month first view source tip=2,50 > an error 250, valid type=number; range rules A parameter called message every field came back empty never name it like a property [Range] on a bool the browser blocked a ticked box test with JS on and off; TaskInput stops overposting form still changed task 2 [FromRoute]}}

And finally, this chapter’s real surprises, in one table. Each one was found by testing, not by reading. The `DateOnly` property that became a text box. The tip that became 250 euros. The parameter name that emptied a form. The checkbox the browser would never accept. And the security fix that wasn’t finished. If you remember one thing from this chapter, make it this: forms are where your assumptions meet real people, so test every form with good data, bad data, no JavaScript, and a little bit of mischief.

### Where these ideas come back

{{picture 19-127-0 | Where these ideas come back. Chapter 20 Chapters 23-24 Chapters 26-27; is saved to a real the same validation for database; rules that need Web APIs, and a deeper data. look at security. the duplicated form fields become one partial view.}}

Everything in this chapter comes back later in the course. In Chapter 20 the duplicated fields in the add and edit forms become one reusable partial view. In Chapters 23 and 24 task input is saved to a real database, and you’ll write rules that need data, like making sure a project’s name isn’t already used. And in Chapters 26 and 27 the same validation attributes check data sent to Web APIs, and you’ll look at form security, including uploads and overposting, in more depth.

### A checklist for every form you build

{{picture 19-128-0 | A checklist for every form you build. An input model with only the editable fields, and a rule on each; asp-for for every field; view the source once; if return View(input); Post-Redirect-Get after success, and [ValidateAntiForgeryToken]; [FromRoute] for ids; nothing important from hidden fields; Test: good data, bad data, JavaScript off, extra fields, phone size}}

Let’s end with a checklist you can use for every form you build, from now on. One: an input model, with only the editable fields, and a rule, with a friendly message, on each. Two: `asp-for` for every field, and view the page source at least once. Three: check model state, and return the view with the input when it isn’t valid. Four: Post, Redirect, Get after success, and the anti-forgery token, always. Five: ids from the route, with `FromRoute`. Nothing important from hidden fields.

And six: test with good data, bad data, JavaScript off, a few extra fields added in the developer tools, and at phone size. It’s a short list, and it would have caught every surprise in this chapter.

