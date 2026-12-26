---
chapter: 19
lesson: 1
---

# Models and forms

## Why this matters {: data-t="182" }

### TaskFlow’s add-task form, at the end of Chapter 18

{{picture 19-003-0 | TaskFlow’s add-task form, at the end of Chapter 18. Weakness What happened; a blank title was the only thing; Only one rule checked; after an error, the form came back; Values lost empty; Rules in the controller checks written by hand, in each; action No browser checks every mistake needed a round trip No editing a task could never be changed; This chapter; rules for every field; the form refills itself; rules on the model, once; instant messages, plus server checks; an edit page}}

Let’s start with what’s wrong with TaskFlow’s form, at the end of the last chapter. You saw some of these weaknesses yourself. Only one thing was checked: a blank title. A title of one letter, or 10,000 letters, was accepted. When there was a mistake, the form came back empty, so the visitor had to type everything again. That’s one of the most annoying things a website can do. The rule was written by hand, inside the action. With more forms and more rules, that gets repetitive, and inconsistent. Every mistake needed a round trip to the server, even an empty title that the browser could have spotted instantly. And tasks could never be edited. By the end of this chapter, all five are fixed.

### What happens when a form is posted

{{picture 19-004-0 | What happens when a form is posted. The form is sent Model binding Validation Name=Ana&Drink=tea&Quantity=2 fills an Order object, field by field checks every rule on Order; Your action decides ModelState show the form again, or save and redirect valid? or a list of errors}}

Here’s the whole process in one picture. You’ll see each step for real in this chapter. A visitor fills in a form, and clicks the button. The browser sends the fields as name and value pairs, as you learned in Chapter 12. Before your action runs, model binding reads those pairs, and fills in your action’s parameters. If a parameter is a class, like Order, it creates an Order, and fills each property from the field with the same name, converting text into numbers, dates, true or false, and lists.

Then validation checks every rule written on the Order class: required fields, lengths, ranges, and so on. The results go into model state: a record of every value, and every problem found. `ModelState.IsValid` is true only if there are no problems at all. And finally your action runs, and decides. If the model state isn’t valid, show the form again, with the messages. If it is, save the data, and redirect. You’ve written the second half before. Model binding and validation give you the first half for free.

### Chapter 12’s rules and this chapter’s rules

{{picture 19-005-0 | Chapter 12’s rules and this chapter’s rules. Chapter 12: HTML attributes; required, minlength, type="email" in the HTML the browser checks, with its own wording the server knows nothing about them; easy to bypass; Chapter 19: rules on the model [Required], [StringLength] in C#; the server always checks, with your wording asp-for copies them into the HTML; the browser checks too, for comfort}}

You’ve written form rules before, in Chapter 12 as HTML attributes: required, min length, type email. How is this chapter different? In Chapter 12 the rules lived only in the HTML. The browser checked them, with its own wording, and the server knew nothing about them. Anyone using curl skipped them completely. In this chapter, the rules live on the model, in C#. The server always checks them, with your wording, for every request. And `asp-for` copies them into the HTML, so the browser can check them too, for comfort. One set of rules, written once, checked in both places.

## A model for a form {: data-t="373" }

### A playground: FormsLab

{{picture 19-006-0 | A playground: FormsLab. Sunny Café's order form, built properly; dotnet new mvc -n FormsLab: an Order model, an OrderController, and a view built with asp-for.}}

As in the last two chapters, we’ll learn in a playground first. FormsLab is a new MVC project, in this chapter’s code folder. It contains Sunny Café’s order form from Chapter 12, rebuilt with a model. Name, email, drink, size, quantity, extras, take away, and notes for the barista. It has every kind of field you’re likely to need: text, email, a drop-down list, radio buttons, a number, a group of checkboxes, a single checkbox, and a text area.

### The model: Order.cs, with its rules

{{code 19/FormsLab/Models/Order.cs 1-15}}

Here’s the model. Each property matches one field of the form. And above the properties, in square brackets, are validation attributes: the rules. Line 1: using `System.ComponentModel.DataAnnotations`, where these attributes live. Lines 8 to 11: Name. Required, with our own error message: please tell us your name. String length 40: at most 40 characters. And Display, with name your name: that’s the label text the form will show. Without Display, the label would just say Name.

Lines 13 to 15: Email. Email address checks that it looks like one. There’s no required, so it’s optional, but if it’s filled in, it must look right.

{{code 19/FormsLab/Models/Order.cs 24-39}}

Lines 17 to 19: Drink. Required, and allowed values, coffee, tea, or chocolate. A drop-down list only offers those three, but remember: anyone can send anything to a server. Allowed values makes sure only those three are accepted. Lines 21 to 25: Size, required, and Quantity, with range one to ten. Quantity is an int, which starts at one.

{{code 19/FormsLab/Models/Order.cs 31-46}}

Line 28: Extras, a list of strings, for the group of checkboxes. Line 31: Take away, a bool, for one checkbox. And lines 33 to 35: Notes, at most 200 characters. Notice that most properties are nullable, with a question mark. That’s on purpose: a visitor might send nothing at all, and the model must be able to say: nothing arrived. Required then turns that into a clear message.

### Validation attributes you’ll use most

{{picture 19-010-0 | Validation attributes you’ll use most. Attribute Checks Example; [Required] something was sent (not empty) Name; [StringLength(max, MinimumLength = min)]; the length of text Title: 3 to 80; [Range(min, max)] a number between limits Quantity: 1 to 10}}

And at the bottom, lines 37 to 45, a method called Validate, for a rule that needs two fields at once. Line 6, at the top, says the class implements an interface for that, `IValidatableObject`. We’ll come back to it after testing the simpler rules.

{{picture 19-011-0 | Validation attributes you’ll use most. Attribute Checks Example; [Required] something was sent (not empty) Name MinimumLength= the length of text Title: 3 to 80 [Range(min, max)] a number between limits Quantity: 1 to 10 [EmailAddress] looks like an email address Email [AllowedValues(...)] one of a fixed list Drink, Priority matches a pattern a postcode; [Display(Name = not a rule: the label's text "Your name"}}

Here are the attributes you’ll use most often. They all come from the same namespace. Required: something was sent. For text, an empty string, or just spaces, counts as nothing. String length: a maximum, and optionally a minimum, number of characters. Range: a number between two limits. Email address, and allowed values, which you’ve just seen. Regular expression: the value must match a pattern, like the format of a postcode. And Display isn’t a rule at all.

It gives the property a friendly name, used in labels, and in default error messages. Each rule also has an `ErrorMessage` property. Always write your own messages: friendly, specific, and in the visitor’s language.

### Messages you didn’t write

{{picture 19-012-0 | Messages you didn’t write. Where it came from The message (real); int Quantity, no [Required] The Quantity field is required. bool Takeaway, with [Display(Name; = "Take away")] The Take away field is required. [Range(1, 10)] with no ErrorMessage The field Quantity must be between 1 and 10. text that can't become a number The value 'abc' is not valid for Quantity.}}

Some messages appear even when you didn’t write them. Here are four real ones from this chapter. Quantity is an int, which can never be null. So ASP.NET Core treats it as required automatically, and wrote this message into the HTML: the Quantity field is required. You’ll find it in the data val required attribute. The same for the take away bool. Notice that it uses the Display name, take away, with a space. A range attribute without an error message produces: the field Quantity must be between one and ten. Correct, but cold.

You’ll see it in the nested order test. And the conversion message, from model binding itself. These defaults are written for developers, in English. For a real site, write your own message on every attribute: it costs one line, and it’s what your visitors actually read.

### OrderController: the same pattern as TaskFlow

{{code 19/FormsLab/Controllers/OrderController.cs 10-25}}

The controller follows the pattern you know from Chapter 17, with one important change. Lines 10 to 14: the GET action returns View, with a new Order. So the form starts from an object with its default values, like a quantity of one. Line 19: the POST action has one parameter, an Order. Model binding creates it, and fills it from the form. No more separate parameters for each field. Lines 21 to 24: the important change.

If model state is not valid, return View, with the same order. The view receives everything the visitor typed, and shows it again, with the messages. That’s how the form refills itself.

{{code 19/FormsLab/Controllers/OrderController.cs 19-34}}

Otherwise, lines 25 to 28: build a short summary, put it in `TempData`, and redirect to a thank you page. Post, Redirect, Get, as always.

## Building the form {: data-t="752" }

### The view: asp-for does the work

{{code 19/FormsLab/Views/Order/Create.cshtml 1-16}}

Now the view. Line 1: `@model`, Order. Then the form. Look at the inputs: instead of id, name, and type, they have one attribute: `asp-for`, with a property’s name.

{{code 19/FormsLab/Views/Order/Create.cshtml 31-53}}

Lines 15 to 17: three tag helpers for one field. The label, with `asp-for` Name, writes the label’s text from Display, and connects it to the input. The input, with `asp-for` Name, writes the id, the name, the type, the current value, and the rules for the browser. And the span, with `asp-validation-for`, is where Name’s error message will appear. Line 26: a select, with `asp-for` Drink, and `asp-items`, which builds an option for each drink in the list. Our own option, choose, comes first, with an empty value.

{{code 19/FormsLab/Views/Order/Create.cshtml 11-36}}

Lines 31 to 41: radio buttons, in a fieldset with a legend, as you learned in Chapter 12. Each has `asp-for` Size, and its own value. And lines 47 to 57: the extras checkboxes, written with a plain name, Extras, because they belong to a list.

### What asp-for wrote: the Name field

{{picture 19-018-0 | What asp-for wrote: the Name field. Real output - .NET SDK 10.0.114 - from curl /order; $ # the Name field, as the browser received it; <Label class="form-Label" for="Name">Your name</Label>; <input class="form-control" type="text" data-val="true" data-val-Length="Names can be at; most 40 characters." data-val-Length-max="40" data-val-required="Please tell us your; name." id="Name" name="Name" value="">; <span class="text-danger field-validation-valid"; data-valmsg-repLace="true"></span>}}

Line 59: the take away checkbox, with `asp-for`, which does something special, as you’ll see. Lines 62 to 66: a text area.

Line 11: a validation summary, for messages that don’t belong to one field. And lines 70 to 72: the scripts section, which you met in the layout in Chapter 17. It adds the validation scripts, but only on this page.

Let’s see what those tag helpers really produced. Here’s the Name field, from the real HTML. The label: `for="Name"`, and the text, your name, from Display. The input: type text, id Name, name Name, and an empty value. And maxlength 40, from string length, so the browser won’t even let you type more. And all those attributes starting with `data-val`. `data-val="true"` means: this field has rules. Data val required holds the required message. Data val length, and data val length max, hold the length rule. These are instructions for the validation scripts in the browser. One rule, written once in C#, travelled all the way into the HTML.

### One field, three tag helpers

{{picture 19-021-0 | One field, three tag helpers. <label asp-for> <input asp-for> <span asp-validation-for>; empty until there's a problem; then the message, for this field only. for="Name" and the text id, name, type, value, from [Display]: 'Your maxlength, and the data-val-* rules.}}

So every field in these forms is made of the same three pieces. Learn them once, and every form becomes easy to read. The label: its for attribute, and its text, both from the model. The input: everything the browser needs, including the current value, which is how the form refills itself, and the rules. And the span: empty while all is well. When there’s a problem, it shows that field’s message. Its data val msg for attribute says which field it belongs to, so the browser scripts know where to write. All three point at the same property, so they can never disagree with each other.

### More of what asp-for wrote

{{picture 19-022-0 | More of what asp-for wrote. Real output - .NET SDK 10.0.114 - from curl /order; $ Email; <input type="email" data-val="true" data-val-email="That doesn&#x27;t; look like an email address." id="Email" name="Email" value="">; $ # Size (three radio buttons); <input type="radio" class="form-check-input" data-val="true"; data-val-required="Please choose a size." name="Size">; <input type="radio" value="medium" id="size-medium" class="form-check-input" name="Size"> … The picture shows more.}}

A few more details worth noticing. Email: `asp-for` chose `type="email"`, because of the email address attribute. On phones, that brings up a keyboard with an at sign. Size: three radio buttons. Only the first one carries the data val rules. That’s enough, because the browser treats all radio buttons with the same name as one group.

{{picture 19-023-0 | More of what asp-for wrote. Real output - .NET SDK 10.0.114 - from curl /order; $ # Quantity; <input class="form-control" style="max-width: 8rem" type="number" data-val="true"; data-val-range="You can order between 1 and 10." data-val-range-max="10"; data-val-range-min="1" data-val-required="The Quantity field is required." id="Quantity"; name="Quantity" value="1">; <input name="__Invariant" type="hidden" value="Quantity" />}}

Quantity: `type="number"`, because it’s an int, with the range rule. And right after it, a hidden input called `__Invariant`, with the value Quantity. It tells model binding to read this number the same way in every country, with a dot for decimals, because number inputs always send numbers that way, whatever the visitor’s language.

### The checkbox trick

{{picture 19-024-0 | The checkbox trick. Real output - .NET SDK 10.0.114 - from curl /order; $ # Take away, and the end of the form; <input class="form-check-input" type="checkbox" data-val="true" data-val-required="The Take; away field is required." id="Takeaway" name="Takeaway" value="true">; <Label class="form-check-Label" for="Takeaway">Take; <input name="__RequestVerificationToken" type="hidden" value="CfDJ8.." /><input; name="Takeaway" type="hidden" value="false"></form>}}

And the take away checkbox. The input has `value="true"`. But at the very end of the form, after the anti-forgery token, `asp-for` added a second input: hidden, with the same name, Takeaway, and the value false. Why? Remember from Chapter 12: an unticked checkbox sends nothing at all. So the server couldn’t tell the difference between unticked, and a form that didn’t have this field. With the hidden input, an unticked box sends `Takeaway=False`. A ticked box sends both true and false, and model binding takes the first one: true. You’ll see exactly that in a moment.

### A rule you didn’t write

{{picture 19-025-0 | A rule you didn’t write. Real output - .NET SDK 10.0.114 - TaskFlow's Priority select (from curl); $ # <select asp-for="Priority"> in TaskFlow; <select class="form-select" data-val="true" data-val-required="The Priority field is; required." id="Priority" name="Priority">}}

One more thing `asp-for` writes, which surprises people. Here’s TaskFlow’s priority select, which you’ll build soon. Its Priority property has a required attribute, without our own message. So the browser rule carries the default message: the Priority field is required. And even without the required attribute, non-nullable properties, like int, bool, or a string without a question mark when nullable checking is on, are treated as required automatically. That’s why Quantity and Take away had required rules too. If a property should be optional, make it nullable, with a question mark. If it’s required, give it your own message.

### /order

{{picture 19-026-0 | /order. Screenshot. Chromium FormsLab; FormsLab Home Privacy; Order a drink; Your name Email (optional); Drink Choose... Size small medium large Quantity; Extras; oat milk extra shot cinnamon; Take away}}

And here’s the form in Chromium. Every label came from the model: your name, email optional, take away, notes for the barista. Quantity starts at one, from the model’s default value. It looks like an ordinary form, but it’s connected to the Order class in both directions. The class tells the form what to show, and the form fills the class when it’s sent.

### The order form, field by field

{{picture 19-027-0 | The order form, field by field. Field; Your name Email Drink; Size Quantity Extras Take away; Notes; Property; string? Name string? Email string? Drink string? Size; int Quantity List<string> Extras bool Takeaway; string? Notes; Input; text, maxlength 40 email; select; 3 radios; number; 3 checkboxes checkbox + hidden; textarea, maxlength 200; Rules; required, = 40; looks like an email required, one of three required; 1 to 10; 200}}

Here’s the whole order form in one table: each field, its property, the input `asp-for` chose, and its rules. It’s a useful way to plan any form before you build it. Name: text, at most 40. Email: an email input. Drink: a select, required, from three. Size: three radio buttons, required. Quantity: a number, one to ten. Extras: three checkboxes, bound to a list. Take away: a checkbox, with its hidden partner. And notes: a text area, at most 200 characters.

When you plan a form like this, every row raises a question worth answering before you write any code: is it required, what type is it, and what’s the friendliest message when it’s wrong?
