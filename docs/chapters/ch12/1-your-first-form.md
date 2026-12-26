---
chapter: 12
lesson: 1
---

# Your first form

## Why forms? {: data-t="116" }

### Where we’re heading: Sunny Café’s order form

{{picture 12-002-0 | Where we’re heading: Sunny Café’s order form. e e http://localhost:5080/order.html Sunny Café Home | Menu | Order ahead Order ahead Your drink Drink (Choose a drnk. ©] O Small O Large (+€0.50) © Oat milk © Extra shot How many?}}

Here’s where we’re heading: an order-ahead form for Sunny Café, which you’ll build in this chapter’s case study. This is a real screenshot. There’s a drop-down list for the drink, round radio buttons for the size, square checkboxes for extras, and a number box for how many. Further down, there’s a name, a pick-up time, and a box for notes. The browser drew every one of these controls. You only described them in HTML, the same way you described headings and lists in Chapter 11.

### And what the server receives

{{picture 12-003-0 | And what the server receives. Terminal - real output from FormEcho $ # what FormEcho printed when the order form was submitted POST /echo drink = 'coffee' size = 'Large' extras = 'oat-milk' quantity = '2' name = 'Ana' pickup = '08:15' notes = 'Two cups, one with oat milk' shop = 'market-street'}}

And this is what the server really received when I filled in the form and pressed Place order. Each line is a name, and a value. The drink is coffee. The size is large. Two coffees, for Ana, at quarter past eight. That’s the whole secret of forms. Whatever controls a form shows, what’s sent is always a simple list of names and values, as text. In Chapter 17, ASP.NET Core will take lists exactly like this and turn them into C# objects, like a TaskItem. So understanding this list is understanding how every web application receives information.

### What happens when you submit a form

{{picture 12-004-0 | What happens when you submit a form. The user sbi The browser ‘aque The server ‘espo A new page fills in the controls checks, then collects receives and checks them sent back as the response name=value pairs again}}

Here’s what happens, step by step, when someone submits a form. The user types and clicks in the controls, then presses the submit button, or Enter. The browser checks any rules you’ve given it, like this field is required. If everything is fine, it collects a name and a value from each control. It sends them to the server in an HTTP request, as you learned in Chapter 2. The server receives them, and should check them again, for reasons you’ll see later.

And the server sends back a response: a new page, like thanks for your order. With plain HTML forms, the browser always loads a new page after submitting.

### Forms you use every day

{{picture 12-005-0 | Forms you use every day. Form Controls Sends A search box one text box, one button qz=lemon+tart A login page user name, password, a button user, password A checkout address, delivery choice, payment many name=value pairs A task in TaskFlow title, due date, priority, notes Title, DueDate, Priority, Notes}}

You use forms every day, often without thinking of them as forms. A search box is a form with one text box and a button. A login page is a form with a user name, a password, and a button. A checkout is a long form, often split over several pages. And adding a task in TaskFlow will be a form with a title, a due date, a priority, and notes. You’ll build that one in this chapter. Under the surface, every one of them sends the same thing: names and values.

## Setting up {: data-t="296" }

### Starting FormEcho

{{picture 12-006-0 | Starting FormEcho. Terminal - real output $ cd FormEcho $ dotnet run Using Launch settings from ../FormEcho/Properties/LaunchSettings.json... Building... FormEcho is running. Open http://localhost:5080/ in your browser. Press Ctrl+C to stop.}}

First, let’s start the server. FormEcho is in this chapter’s code folder. It’s a small ASP.NET Core program. You don’t need to understand its code yet: you’ll learn how it works from Chapter 16. For now, think of it as a helpful tool. Run it with dotnet run, just like your console programs. The real output says FormEcho is running: open http colon /slash `localhost:5080` , in your browser. Localhost means this computer, and five 08 oh is the port number, which you met in Chapter 2.

FormEcho does two jobs. It serves the HTML pages in its wwwroot folder, so the form pages for this chapter go there. And it has an address, `/echo`, which shows you exactly what a form sent, both in the browser and in this terminal. Leave the terminal open while you work. To stop the server, press Control and C.

## Your first form {: data-t="369" }

### first-form.html

{{code 12/FormEcho/wwwroot/first-form.html 1-16}}

Here’s your first form: a newsletter sign-up, with one text box and one button. It’s in the wwwroot folder, as `first-form.html`. The form element wraps the controls. Its action attribute says where to send the data: to `/echo`, on this same server. And method says how to send it: get. You’ll see what that means in a moment. The label is the text people read: Your name. Its for attribute matches the id of the input it describes.

That connection matters, as you’ll see. The input element is the text box. It’s a void element, like img. `type="text"` makes it a single-line text box. And `name="name"` is the most important attribute of all: it’s the name that will be sent with whatever the user types. An input without a name sends nothing. And the button, with `type="submit"`, sends the form when it’s pressed.

### The form, filled in

{{picture 12-008-0 | The form, filled in. e e http://localhost:5080/first-form.html Join our newsletter Your name [aaa] [Son up}}

Here it is in the browser, at `localhost:5080` , `/first-form.html`, with Ana typed into the box. The label, the text box, and the button, all drawn by the browser.

### After pressing Sign up

{{picture 12-009-0 | After pressing Sign up. e e http://localhost:5080/echo?name=Ana What the server received Method: GET Back}}

And after pressing Sign up, the browser loaded FormEcho’s page, which shows what it received: method GET, one field called name, with the value Ana. Now look closely at the address: `/echo`, question mark, `Name=Ana`. With the GET method, the browser puts the form’s data on the end of the address. The part after the question mark is called the query string. Each piece is the input’s name, an equals sign, and what was typed. The name attribute you wrote became the name in the address.

### What the server printed

{{picture 12-010-0 | What the server printed. Terminal - real output from FormEcho $ # in the terminal where FormEcho is running GET /echo?name=Ana name = 'Ana'}}

And in the terminal, FormEcho printed the same thing: a GET request to `/echo`, with the query string, and the field `Name=Ana`. This is what the server sees: not the text box, not the label, just names and values. From now on, every time we submit a form, we’ll look at exactly what arrived.

### Pressing Enter submits too

{{picture 12-011-0 | Pressing Enter submits too. Real output: the address after typing Ben and pressing Enter $ # in first-form.html: type Ben in the box, then press Enter http://Localhost :5080/echo?name=Ben GET /echo?name=Ben name = 'Ben'}}

A small but useful fact: you don’t have to click the button. I typed Ben in the box and pressed Enter, and the browser submitted the form, for real. Here’s the address, and what FormEcho received. Pressing Enter in a text box submits its form. That’s built into every browser, and keyboard users rely on it. It’s also why you must always put your controls inside a form element: without it, Enter does nothing.

### clicking a label, for real

{{picture 12-012-0 | clicking a label, for real. Real output: which element had the focus after clicking each label $ # first-form.html: click the words 'Your name' focus moved to: #name $ # fix-me.html: Label for='member', but the input's id is 'member-name' focus moved to: BODY (the page itself: nothing happened)}}

Here’s that label connection tested for real. In Chromium, I clicked the words Your name, and asked which element had the focus: the input with id name. The click went straight into the box. And on a page where the label’s for says member, but the input’s id is member name, clicking the label left the focus on the page’s body. Nothing happened. You’ll fix that page later, in this chapter’s debugging exercise.

### Why every input needs a label

{{picture 12-013-0 | Why every input needs a label. Text next to the box A real <label for='...'> <p>Your name <input ...></p> for matches the input's id e Looks the same e Looks the same e Ascreen reader just says 'edit text' e@ Ascreen reader says 'Your name, edit text' e clicking the words does nothing @ clicking the label puts the cursor in the box e Tiny boxes are hard to tap on a phone e@ The label becomes part of the tap target}}

Why bother with a label element, if plain text next to the box looks the same? With plain text, a screen reader user, tabbing into the box, just hears: edit text. Edit what? Clicking the words does nothing. And on a phone, the tiny box is the only place you can tap. With a real label, connected by matching for and id, a screen reader says: your name, edit text. Clicking the label puts the cursor in the box.

And for checkboxes and radio buttons, which are tiny, the label makes the whole text tappable. So: every input gets a label, and every label’s for matches its input’s id. You can also wrap the input inside the label element, which connects them without for and id. This course uses for and id, because it’s the most common style.

### What a screen reader typically announces

{{picture 12-014-0 | What a screen reader typically announces. <label for='name'>Your name</label> + text input 'Your name, edit text' a text input with no label 'Edit text' a required email input with a label 'Email, required, edit text' radio buttons in a fieldset with a legend 'Size, Small, radio button, 1 of 3' <button type='submit'>Sign up</button> 'Sign up, button'}}

To make labels feel real, here’s roughly what screen readers announce for different HTML. The exact words vary between screen readers, so treat these as typical examples, not recordings. A labelled text box: your name, edit text. An unlabelled one: just edit text. A required email box: email, required, edit text. The required attribute is announced too. A radio button in a fieldset: the legend, size, then the option, small, radio button, one of three.

And a button: its text, then button. That’s why button text like Sign up matters. If you’d like to hear this yourself, Windows has a free screen reader called Narrator, and Macs have VoiceOver. Try one on your own forms: it’s the best accessibility lesson there is.
