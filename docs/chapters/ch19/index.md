---
chapter: 19
lesson: 0
---

# 19. Forms, Model Binding, and Validation

Forms are how visitors put information into your application: orders, messages, tasks. So forms are also where most things go wrong. In this chapter, you’ll connect forms to model classes, so ASP.NET Core can fill them in for you. You’ll describe your rules once, with validation attributes, and get clear messages in the browser and on the server. And you’ll see, for real, why the server must always check everything again, even when the browser already has. As always, everything was really run, and this chapter contains several surprises I didn’t expect.
{ .lead }

A date box that wasn’t a date picker. A checkbox that could never be sent. A parameter name that silently emptied a whole form. And a security hole that survived my first fix. I’ll show you each one, exactly as it happened, and how I found it.

Before you start, get four things ready. Your TaskFlow project from Chapter 18, or the copy in Chapter 18’s code folder. Two terminals: one running the app, one for curl, which you’ll use to send forms the browser would never send. Your browser’s developer tools. The Network tab shows what a form really sent. And in Chrome, the command menu, opened with Control, Shift, and P, has a command called disable JavaScript, which you’ll use a lot in this chapter.

And one habit: after every change to a form, view the page source, and look at what the tag helpers wrote. Several of this chapter’s surprises were found exactly that way.

## What you will be able to do

- Explain what model binding does with a posted form, field by field
- Bind a form to a model class, and use asp-for tag helpers to build the form
- Describe rules with validation attributes, and check ModelState
- Show messages next to fields and in a summary, and refill the form
- Explain client-side and server-side validation, and why the server must always check
- Prevent overposting with input models and [FromRoute]

{{lessons}}
