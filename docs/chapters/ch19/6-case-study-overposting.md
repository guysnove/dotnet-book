---
chapter: 19
lesson: 6
---

# Case study: overposting

### Case study: the form that said more than it showed

{{picture 19-093-0 | Case study: the form that said more than it showed. What if a visitor sends fields the form doesn't have? A copy of TaskFlow called CaseOverpost, with the simplest possible edit action, attacked on purpose.}}

Now, this chapter’s case study. It’s about a security mistake so common that it has a name: overposting, also called mass assignment. It has caused real problems on real websites. The question is: what if a visitor sends fields that the form doesn’t have? A form is just a suggestion. Anyone can add fields, with the browser’s developer tools, or send any fields they like, with curl. I built the simplest, most tempting version of the edit page, in a copy of TaskFlow called `CaseOverpost`. Then I attacked it.

### The tempting version: bind the whole TaskItem

{{code 19/CaseOverpost/Controllers/TasksController.cs 100-111}}

Here’s the tempting version. The edit action takes a task item, the same class the repository stores, straight from the form. And it asks the repository to replace the stored task with it. Three lines of work. No task input class, no copying of values. It looks efficient. And its view, in the code folder, has a hidden input for the task’s Id, so the action knows which task to replace. The visible fields are title, priority, due, and notes. Everything worked perfectly in normal use: I edited task one, and was sent to  `/tasks/1`, with the change saved.

### Step 1: what the form really contains

{{picture 19-095-0 | Step 1: what the form really contains. Screenshot. Real output - .NET SDK 10.0.114 - CaseOverpost's edit form for task 1 (Chromium); $ the form tag, and the hidden Id; <form method="post" class="task-form" action="/tasks/1/edit">; <input type="hidden" data-val="true" data-val-required="The Id field is required." id="Id" name="Id" value="1">}}

Step one: think like an attacker. Here’s the form for task one. The hidden input says: name Id, value one. Hidden doesn’t mean secret. It’s in the HTML, for anyone to read, and anyone to change. And task item has properties the form doesn’t show: Done, for example. Model binding fills any property whose name arrives. So I tried three attacks. For each one, I added or changed a field with one line of JavaScript, the kind anyone can type into the developer tools console, then clicked save.

### Step 2: three attacks, three successes

{{picture 19-096-0 | Step 2: three attacks, three successes. Attack What! sent What really happened; Mark done without; edit task 3, plus Done=true task 3's status became: Done clicking Done; edit task 1, with Id redirected to /tasks/2: task 2 was; task 2 overwritten with 'Hacked'; edit task 4, with an empty; Skip the rules title; saved: the message said Saved}}

Step two: the results. All three attacks worked. First: I opened the edit page for task three, renew licence, and added a field, `Done=true`. After saving, its status was Done. I’d marked a task as done without ever pressing a Done button, which in a real app might mean approving a payment, or closing a support ticket. Second, and worse: I opened the edit page for task one, changed the hidden Id from one to two, typed the title Hacked, and saved.

The browser went to `/tasks/2`. Task two, call supplier, was gone, replaced by Hacked, with task one’s priority and date. In an app with many users, that’s changing someone else’s data. Third: I emptied the title of task four and saved. Task item has no validation attributes, and the action never checks model state anyway. Saved, with an empty title.

### This happens in real life

{{picture 19-097-0 | This happens in real life. Mass assignment is on every security checklist; Web frameworks in many languages have had well-known incidents, and the OWASP API security guidance lists it by name.}}

If this seems like an unlikely, made-up problem, it isn’t. The same mistake, under the name mass assignment, has caused well-known incidents in web frameworks in several languages. One of the most famous was in 2012, when a developer used it to add himself to a project on GitHub that he had no right to change, to prove the point to the framework’s authors. Today, OWASP, an organisation that publishes security guidance for web developers, describes mass assignment in its API security guidance, as one of the ways objects get changed by people who shouldn’t change them.

You’ll study OWASP’s lists in Chapter 27. For now, the rule is simple: never let model binding touch a property that a visitor isn’t allowed to change.

### The list, after the attacks

{{picture 19-098-0 | The list, after the attacks. A screenshot of the page in the browser. The text of the lesson describes it.}}

Here’s CaseOverpost’s list after the attacks. Hacked, where call supplier used to be. A task with no title at all, just a priority. And renew licence, crossed out as done. The app never crashed, and never showed an error. Everything looked normal, except the data.

### Step 3: the cause, and the first fix

{{picture 19-099-0 | Step 3: the cause, and the first fix. The cause First fix: an input model; binding to lets a visitor set any of has only Title, Priority, Due and its properties: Id, Done, anything. Notes. Done and Id have nowhere to go.}}

Step three: the cause. Model binding is generous: it fills every property whose name arrives. Bind to a class that has properties the visitor shouldn’t control, and the visitor controls them. The standard fix is exactly what TaskFlow does: a separate input model, `TaskInput`, with only the fields a visitor may change. Done and Id have nowhere to go, so they’re ignored. Then the action copies the allowed values onto the stored task, in the repository’s Update method.

Some people call these classes view models, or DTOs, data transfer objects. The idea is the same. I made a copy with this fix, called Case Half Fixed, and attacked it again. You can guess from the name that it didn’t go entirely to plan.

### How the attack worked

{{picture 19-100-0 | How the attack worked. The form shows The attacker adds Model binding; Title, Priority, Due, Notes Done=true, or Id=2 fills every property it finds; The data is changed Replace(task); no error, no warning the stored task becomes that object}}

Here’s the attack as a picture, so you can see where each piece failed. The form shows four fields. The attacker adds more, or changes the hidden one. The server can’t tell which fields the page really had. Model binding fills every `TaskItem` property whose name arrives: Done, and Id, included. The repository replaces the stored task with that object, trusting it completely. And the data is changed, silently. The fix has to break this chain: binding must not have access to Done and Id, and the stored task must be changed field by field, not replaced.

### Step 4: attacking the first fix

{{picture 19-101-0 | Step 4: attacking the first fix. Real output - .NET SDK 10.0.114 - CaseHalfFixed: Edit(int id, Taskinput input); $ # edit task 1, add Done=true and Id=2, title 'Hacked again', save; ended on: /tasks/2; Hacked again; Saved "Hacked again". Priority; High; Due; Thursday 5 November 2026; Status; Overdue; $ and task 1? Write report; Priority}}

Step four: I edited task one again, added `Done=true`, and an Id of two, typed hacked again, and saved. Here’s what happened. The browser ended on `/tasks/2`. Task two was changed again: its title is hacked again. Done didn’t work, because task input has no Done. But the Id did. Task one was untouched. How? Task input has no Id property. But the action has a parameter called id, for the route value. And remember the binding sources from Chapter 18: without an attribute, model binding looks in the posted form first, then the route, then the query string.

The form had a field called Id, so the parameter got two from the form, not one from the address. Capital letters don’t matter. My comment in the code even said: the id comes from the route. It didn’t.

### Step 5: the second fix, [FromRoute]

{{picture 19-102-0 | Step 5: the second fix, [FromRoute]. Controllers/TasksController.cs`: // POST /tasks/3/edit [FromRoute]: the id comes from the address, never from the form; [HttpPost("{id:int:min(1)}/edit")]; [ValidateAntiForgeryToken]}}

Step five: the second fix is one attribute. From route, on the id parameter. Now the id can only come from the address. A field called Id in the form is simply ignored. I added it to the Done action too, for the same reason.

### The Done action gets [FromRoute] too

{{code 19/TaskFlow/Controllers/TasksController.cs 119-129}}

The same fix applies to every POST action that takes an id from the address. The Done button’s action had the same weakness: its little form has no Id field, but an attacker could add one, and mark a different task as done. From route closes that door too. A good habit: whenever an action’s parameter comes from the route, say so, with `FromRoute`. It costs nothing, it documents your intention, and it removes a whole class of surprises.

### Step 6: the same attack, against the finished TaskFlow

{{picture 19-104-0 | Step 6: the same attack, against the finished TaskFlow. Real output .NET SDK 10.0.114 - TaskFlow: Edit([FromRoute] int id, TaskInput input); # edit task 1, add Done=true and Id=2, title (v2)', save; ended on: /tasks/1; Write the monthly report (v2); Saved "Write the monthly report (v2)". Priority; High; Due; Thursday 5 November 2026; Status; Overdue}}

Step six: the same attack against the finished TaskFlow. Edit task one, add `Done=true`, change nothing else but add `Id=2`. The browser ended on `/tasks/1`: the task I was really editing, with its new title, and still overdue, not done.

{{picture 19-105-0 | Step 6: the same attack, against the finished TaskFlow. Real output .NET SDK 10.0.114 - TaskFlow: Edit([FromRoute] int id, TaskInput input); $ # and task 2? Call supplier; Priority; High; Due; Sunday 8 November 2026; Status; To do; Notes}}

And task two is still call supplier, due on the eighth, to do. Both injected fields were ignored. The fix is confirmed, with the same test that found the problem. Three lessons. Bind forms to input models with only the fields a visitor may change. Take ids from the route, with `FromRoute`, never from hidden fields you trust. And test your fixes by attacking them again: my first fix looked complete, and wasn’t. Chapter 27, on security, comes back to this, and to checking that a visitor is allowed to edit a task at all.

### Another tool: [Bind]

{{picture 19-106-0 | Another tool: [Bind]. Real output - .NET SDK 10.0.114 - answered by FormsLab /bind/account and /bind/account-safe; $ curl -X POST ../bind/account --data; Without [Bind]: Id=7, Name=Ana, IsAdmin=True; $ curl -X POST ../bind/account-safe --data; With [Bind("Name")]: Id=0, Name=Ana, IsAdmin=False}}

You’ll meet one more tool for overposting, in older code and tutorials: the Bind attribute, which lists the only properties model binding may fill. FormsLab has an Account class, with an Id, a Name, and an `IsAdmin` flag, which no visitor should ever be able to set. I sent the same fields to two actions. Without Bind: Id seven, and `IsAdmin` true. A visitor just made themselves an administrator. With Bind, listing only Name: Id zero, and `IsAdmin` false.

The extra fields were ignored. It works. But it has two weaknesses. The list is a string, so a spelling mistake isn’t caught by the compiler. And it’s easy to forget when you add a property later. That’s why the documentation recommends input models, like task input, instead. Input models are the habit to build.

### What the case study teaches

{{picture 19-107-0 | What the case study teaches. Bind to input models Ids from the route Attack your fixes; the first fix looked complete; a second test showed it wasn't. only the properties a visitor may change exist on the class. [FromRoute]: hidden fields are visible, and editable.}}

Let’s collect the case study’s lessons in one place. One: bind forms to input models, with only the properties a visitor may change. What isn’t on the class can’t be set. Two: take ids from the route, with `FromRoute`. Hidden fields are part of the page, so they’re visible, and anyone can change them. And three, perhaps the most important: after fixing a security problem, attack the fix, with the same tests and a few new ones. My first fix stopped one attack and missed another. Only testing showed it.

## Independent practice {: data-t="5055" }

### Independent practice (in your practice materials)

{{picture 19-108-0 | Independent practice (in your practice materials). Sunny Café's contact form No shouting; Name, Email (required), Topic (from a list), A custom validation attribute, [NoShouting], Message (10-1000 characters), and a 'you that refuses a TaskFlow title written entirely may box that must be ticked. in capital letters.}}

Two independent exercises. The solutions are in FormsLab, at `/contact`, and in the Task Flow Practice project, under Solutions. I ran both, and practice A taught me two lessons I hadn’t planned, which I’ll share after you’ve tried it. Practice A: Sunny Café’s contact form. A name. An email, which is required this time. A topic, chosen from a list. A message of ten to a thousand characters. And a checkbox, you may reply to me by email, which must be ticked before the form can be sent. Practice B: a custom validation attribute.

You can write your own, by inheriting from validation attribute, and overriding one method, is valid. Write one called `NoShouting`, which refuses a title with no small letters at all, like call supplier now, in capitals. Put it on task input’s title.

### Hints, if you get stuck

{{picture 19-109-0 | Hints, if you get stuck. copy the Order form's structure: a model, a controller with GET and POST, a view; a Topic <select> with an empty first option, and [AllowedValues]; test with JavaScript on AND off, and read every message; class NoShoutingAttribute ValidationAttribute, override IsValid(object? value); return true for empty values: [Required] handles those; and with LINQ's Any}}

Some hints before you look at the solutions. For A, copy the structure of the order form: a model with attributes, a controller with a GET and a POST, and a view with `asp-for`. The topic is a select with an empty first option, like choose, plus allowed values, so a topic must really be chosen. And test it with JavaScript on, and off, reading every message. That’s how I found two bugs in my own first version.

For B, write a class whose name ends in Attribute, inheriting from `ValidationAttribute`, and override is valid. Return true for empty values: required handles those, and each attribute should check one thing. And `char.IsLetter`, and `char.IsLower`, with LINQ’s Any, do most of the work.

### Lesson 1: a parameter name that emptied the form

{{code 19/FormsLab/Controllers/ContactController.cs 16-26}}

Here’s my first version of practice A’s POST action. It looks fine. The parameter is called message, because it’s a contact message. I tested it with JavaScript off: I filled in every field, except the checkbox, and sent it. The form came back with six messages in the summary: please tell us your name, we need an email address, please choose a topic, twice, please agree, and please write a message. As if every field were empty.

But I had filled them all in. And the messages next to the fields stayed empty. The cause: the parameter’s name. The form has a field called Message, the message text. The parameter is called message too. Model binding saw a value for message, and decided that the whole contact message should come from that one text field. It couldn’t turn a sentence into a `ContactMessage` object, so every property stayed empty. And the spans next to the fields stayed empty too: the errors weren’t recorded under the field names they look for.

The fix: rename the parameter, to contact. Never give an action’s parameter the same name as one of its model’s properties. The comment in the finished code explains it, so nobody renames it back.

### Lesson 2: a rule the browser got wrong

{{picture 19-111-0 | Lesson 2: a rule the browser got wrong. The rule; The HTML; JavaScript on; JavaScript off; The fix; [Range(typeof(bool), "true", "true")] on Consent: a common way to say 'must be; data-val-range-min="True" data-val-range-max="True" on the checkbox; every field filled, box ticked: no POST, and still the server accepted the ticked box, and sent the form; no Range: the action checks Consent, and uses AddModelError}}

And the second lesson. To say the checkbox must be ticked, I first used a range attribute, from true to true. You’ll find that suggestion in many places online. `asp-for` turned it into a range rule for the browser, with minimum true and maximum true. With JavaScript on, I filled in every field, ticked the box, and clicked send. Nothing was sent. The page still said: please agree. The browser’s range rule is designed for numbers, and it never accepted the ticked box.

A visitor with JavaScript, which is almost everyone, could never contact the café. With JavaScript off, the server accepted the ticked box. So the browser and the server disagreed about the same rule. The fix: remove the range attribute, and check consent in the action, with `AddModelError`, as TaskFlow does for past dates. The rule then exists only on the server, which is always enough, as you know. The finished solution worked both ways: without the tick, please agree; with it, message sent.

The lesson: test every form with JavaScript on, and off, and don’t trust a rule until you’ve seen it work in both.

### The solutions, running

{{picture 19-112-0 | The solutions, running. Screenshot. Real screenshots - Chromium; FormsLab Home Privacy TaskFlow Home About; Contact us Add a task; Name Please don't write the whole Title in capital letters. Please tell us your name. Title; Email CALL SUPPLIER NOW; Please don't write the whole Title in capital letters. We need an email address to reply to. Priority; Topic Medium; Choose... Please choose a topic. Due date (optional); Message mm/dd/yyyy; Notes (optional); Please write a message. A: /contact, empty B: title in capitals}}

And the finished solutions. On the left, the contact form after clicking send with nothing filled in: four messages, from the browser. With everything filled in, but the box not ticked, the server answered: please agree, so that we can reply. And with the box ticked, it redirected to `/contact/sent`: thanks, Ana, we’ll reply to `ana@example.com`. On the right, practice B: the title call supplier now, in capitals. The custom attribute has no browser version, so the form was posted, and the server answered: please don’t write the whole title in capital letters.

The curly bracket zero in the attribute’s message was replaced by the property’s name. And call supplier about the new cups, with new in capitals, was accepted, because it has small letters too.

### Practice A: the finished model

{{code 19/FormsLab/Models/ContactMessage.cs 8-22}}

Here’s practice A’s finished model. Name, required. Email, required this time, and checked as an email address. Topic, required, and one of three allowed values. Message, required, between ten and a thousand characters.

{{code 19/FormsLab/Models/ContactMessage.cs 13-28}}

And Consent, a bool, with only a Display attribute, and a comment explaining why there’s no range attribute: it was tested, and it blocked the form in the browser. The rule itself is in the controller, which you saw in lesson two. Comments that record a tested surprise like this save the next developer a lot of time.

### Practice B: the custom attribute

{{code 19/Solutions/TaskFlowPractice/Models/NoShoutingAttribute.cs 7-22}}

Here’s practice B’s attribute. Line 7: a class whose name ends in Attribute, inheriting from `ValidationAttribute`. When you use it, you leave out the word Attribute: just no shouting, in square brackets. Lines 9 and 10: the constructor passes the default message to the base class, with curly bracket zero, where the property’s display name will go. Lines 12 to 21: is valid. Empty values are fine: that’s required’s job, not ours, so each attribute checks one thing.

Then: does the text have letters, and does it have any small letters? It’s valid if it has no letters at all, like a title made of numbers, or if it has at least one small letter.

### Stretch goals (not built or tested here)

{{picture 19-116-0 | Stretch goals (not built or tested here). Show how many characters are left in a few lines of JavaScript, from Chapter 15, reading Notes maxlength; Refuse due dates more than a year away one more AddModelError in Create and Edit; Let the contact form choose several; List<string> Topics, checkboxes with name="Topics" topics; Make [NoShouting] work in the browser; a client-side adapter in JavaScript (research it)}}

And if you’d like more practice, here are four stretch goals. I haven’t built or tested these, so there are no solutions, and no promises: they’re for exploring. Show how many characters are left in the notes box, with a little JavaScript from Chapter 15. Refuse due dates more than a year away. Let the contact form choose several topics, with checkboxes bound to a list. And, the hardest one: make no shouting work in the browser too. That needs a small JavaScript adapter for the validation library. Search the documentation for client-side validation of custom attributes.

## Common mistakes {: data-t="5569" }

### Common mistakes, and how to spot them

{{picture 19-117-0 | Common mistakes, and how to spot them. Mistake What happens Fix; Not checking bad data is saved; View(input); Redirecting when invalid the form comes back empty return View(input), not a redirect Binding to the stored class overposting: Done, Id, anything an input model Trusting a hidden Id another record is changed [FromRoute] int id; Parameter named like the whole model comes back empty rename the parameter; Only testing with JavaScript on server or browser rules disagree test both ways; [DataType(DataType.Date)]; view … The picture shows more.}}

Here are this chapter’s common mistakes. Not checking `ModelState.IsValid`: bad data is saved, whatever the attributes say. Redirecting when the input is invalid, instead of returning the view: the visitor’s typing is lost. Binding a form to the class you store: overposting. Trusting an id from the form: use `FromRoute`. A parameter with the same name as one of the model’s properties: the model comes back empty. Only testing with JavaScript on, so you never see what the server does, or that a browser rule can’t be satisfied. And not looking at the HTML `asp-for` writes, like the date that became a text box.

### A form won’t save? Check in this order

{{picture 19-118-0 | A form won’t save? Check in this order. Is there a message on the page, or in the summary? Read it; No message? Use asp-validation-summary="All" while you debug; Field names: does name="..." match the property, letter for letter? is a parameter named like one of the model's properties? Is the value convertible: a date, with a comma? Does the browser block it? Try with JavaScript off}}

And a checklist for the most common forms problem: a form that just won’t save. Work through it in order. One: is there a message on the page? Read it slowly. Two: no message anywhere? Switch the summary to All while you debug. Some errors, like the parameter name problem, only show there. Three: check that each field’s name matches its property. View the page source: `asp-for` writes them for you, but hand-written fields can be wrong. Four: is the action’s parameter named like one of the model’s properties? Message, for example. Five: can the value be converted? Dates in text boxes, and numbers with commas, are the usual suspects.

And six: does the browser block it? Switch JavaScript off, and send it again. If the server accepts it, the problem is a browser rule.
