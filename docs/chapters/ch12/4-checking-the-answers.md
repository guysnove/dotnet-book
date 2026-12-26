---
chapter: 12
lesson: 4
---

# Checking the answers

## Validation {: data-t="1885" }

### validation.html: rules the browser checks

{{code 12/FormEcho/wwwroot/validation.html 12-27}}

People make mistakes when they fill in forms: they forget a field, or mistype an email address. The browser can catch many of these before the form is sent. That’s called client-side validation, because the browser is the client. Here’s a table booking form called validation. Required means the field can’t be left empty. Minlength and maxlength set the shortest and longest text allowed: here, 2 to 40 characters. `type="email"`, plus required: it must be filled in, and must look like an email address. Min and max on a number: from one to eight guests.

And `value="2"` fills in a starting value. And pattern: the text must match a pattern, written as a regular expression, like the one in Chapter 11’s LinkChecker. This one means: three capital letters, then two digits. The placeholder shows an example inside the empty box. Notice the label still explains the rule: a placeholder disappears as soon as you start typing, so it must never replace a label.

### Pressing Book with empty fields

{{picture 12-042-0 | Pressing Book with empty fields. e e http://localhost:5080/validation.html Book a table Name Email [fF Please fill out this field. | Guests (1 to 8) Booking code (3 letters, then 2 digits) | ABC12 Book}}

Here’s what happened when I pressed Book without filling anything in. A real screenshot. The form was not sent: the address is still `validation.html`. Instead, the browser jumped to the first problem, the name, and showed a message: Please fill out this field. These messages come from the browser itself, in the user’s own language, and they look different in each browser. You don’t write them. Let’s see the messages for some wrong values.

### Chromium’s real validation messages

{{picture 12-043-0 | Chromium’s real validation messages. Field Typed Message who Please fill out this field. (empty) who Please lengthen this text to 2 characters or more (you are currently using 1 character). mail ana@ Please enter a part following '@'. 'ana@' is incomplete. guests 12 Value must be less than or equal to 8. code abc12 Please match the requested format.}}

I typed some wrong values, and asked Chromium for each field’s validation message. These are its real messages, in American English. An empty required field: please fill out this field. A one-letter name, when the minimum is two: please lengthen this text to two characters or more, you are currently using one character. Ana, with an at sign and nothing after it: please enter a part following the at sign. The browser checks the basic shape of an email address.

It can’t check that the address really exists. 12 guests, when the maximum is eight: value must be less than or equal to eight. And abc 12 in lowercase: please match the requested format. That message is vague, which is why the label should explain the format. Once I corrected every value, all four fields had empty messages, and the form was sent.

### Validation attributes, in one place

{{picture 12-044-0 | Validation attributes, in one place. Attribute Works on Means required Can't be empty (a checkbox must be almost every control ticked) minlength / maxlength text, email, password, textarea Shortest / longest text min / max number, date, time, range Smallest / largest value step number, time, date, range Allowed steps, e.g. step='1800' seconds pattern text, tel, email, password Must match a regular expression Must loo…}}

Here are the validation attributes, in one place, for reference. They’re also in your materials. Required, on almost every control. On a checkbox, it means the box must be ticked. Minlength and maxlength, for text. Min and max, for numbers, dates, and times. Step, for the allowed steps between values. You’ll use it in a practice exercise. Pattern, for a regular expression. And the email and url input types, which check the basic shape of an email address, or a web address. Combine them freely: an input can be required, have a maximum length, and a pattern, all at once.

### With valid values, the form is sent

{{picture 12-045-0 | With valid values, the form is sent. Terminal - real output from FormEcho $ # after correcting every field and pressing Book POST /echo who = 'Ana' mail = 'ana@example.com' guests = '4' code = 'ABC12'}}

And with valid values, here’s what FormEcho received: Ana, a real-looking email address, four guests, and the booking code ABC 12. So far, so good. The browser stopped bad data, and let good data through.

## Never trust the client {: data-t="2142" }

### Skipping the browser entirely

{{picture 12-046-0 | Skipping the browser entirely. Terminal - real output (curl, then FormEcho's console) $ curl -X POST http://localhost:5080/echo -d 'who=&mail=not-an-email&guests=500&code=hello' (curl prints the HTML page FormEcho sends back; not shown) $ # what FormEcho received POST /echo who = '' mail = 'not-an-email' guests = '500' code = 'hello'}}

Now, the most important lesson in this chapter. The browser’s checks are only a convenience for honest users. Anyone can send anything to your server, without using your form at all. Here, I used curl, a command-line tool that sends web requests, to post the booking form’s fields directly. And FormEcho received all of it, for real: an empty name, not an email, which isn’t an email, 500 guests, and a code of hello. None of the browser’s rules applied, because no browser was involved.

Someone could also simply open the browser’s developer tools, delete the required attribute, and press Book. So here is the rule, and it’s a security rule: never trust the client. Every check that matters must also happen on the server, in your C# code. Browser validation makes forms friendlier. Server validation makes them safe. In Chapter 17, ASP.NET Core will help you check every value on the server, and in the security chapter, you’ll see what attackers try to send.

### Two layers of checking

{{picture 12-047-0 | Two layers of checking. In the browser On the server required, min, max, pattern... your C# code e Instant feedback while typing e Runs for every request, always e@ Saves atrip to the server e@ Can check things the browser can't e Easily skipped or switched off @ e.g. is this user name already taken? e Aconvenience, not protection e The real protection}}

So you’ll always have two layers of checking. In the browser: required, min, max, pattern, and the input types. They give instant feedback, and save a trip to the server. But they’re easily skipped. On the server, in your C# code: checks that run for every request, no matter where it came from. And the server can check things the browser can’t know, like whether a user name is already taken, or whether a pick-up time is still free.

Remember Chapter 10’s TaskItem, which refused a blank title in its constructor? That’s exactly this idea: the class protects itself, whatever the form did.

## Validation {: data-t="2267" }

### More useful attributes

{{picture 12-048-0 | More useful attributes. Attribute Does Example placeholder Grey example text in an empty box (not a label!) placeholder='ABC12' value A starting value value='2' Lets the browser fill in saved details autocomplete autocomplete='email' readonly Shown and sent, but can't be changed an order number disabled a button until a box is ticked Greyed out, and not sent at all type='hidden' Not shown, but sent which shop the ord…}}

Here are a few more attributes you’ll meet. Placeholder: grey example text in an empty box. Use it for examples, never instead of a label. Value: a starting value, like two guests. Autocomplete: tells the browser what a field is, like email or name, so it can offer to fill in the user’s saved details. It saves people a lot of typing, and helps password managers. Readonly: the value is shown and sent, but can’t be changed. Disabled: the control is greyed out, and not sent at all.

And a hidden input: not shown on the page, but sent with the form. The case study uses one to say which shop an order is for. But hidden doesn’t mean secret, or safe: anyone can see it in the page source, and change it. Never trust the client, again.

### readonly, disabled and hidden, tested

{{code 12/FormEcho/wwwroot/readonly-disabled.html 11-26}}

Let’s test three of those attributes for real. This page, readonly disabled, is a form to change an order. The order number is readonly. The voucher code is disabled. The quantity is a normal number. And there’s a hidden customer number.

### readonly and disabled, in the browser

{{picture 12-050-0 | readonly and disabled, in the browser. e e http://localhost:5080/readonly-disabled.html Change your order Order number 1042 Voucher code (not available today) SUMMER New quantity}}

The real screenshot. The order number looks like a normal box, but can’t be edited. The voucher box is greyed out. And the hidden field doesn’t appear at all.

### What readonly, disabled and hidden sent

{{picture 12-051-0 | What readonly, disabled and hidden sent. Terminal - real output from FormEcho $ # after changing the quantity to 5 and pressing Save POST /echo order = '1042' quantity = '5' customer = '17'}}

{{code 12/FormEcho/wwwroot/predict.html 10-25}}

And what was really sent. The readonly order number: sent. The new quantity, five: sent. The hidden customer number, 17: sent. But the disabled voucher code, SUMMER, is missing: disabled controls are never sent. So remember: readonly means shown and sent, but not editable. Disabled means not editable and not sent. And never rely on any of them for security. A user could change the hidden customer number to someone else’s, and the server must check that the order really belongs to the logged-in customer. You’ll see exactly that kind of attack in the security chapter.

### Practice: predict what is sent

{{code 12/FormEcho/wwwroot/predict.html 10-25}}

Time to check everything you’ve learned about what gets sent. This form is submitted without changing anything. Which names and values will FormEcho receive? Write your list down.

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 12/FormEcho/wwwroot/predict.html 10-25}}

City has a name and a value: sent. Nickname has a value, but no name: not sent. News is checked: sent, as yes. Offers isn’t checked: not sent. Country is disabled: not sent. The table drop-down sends the selected option’s value: t two, not the word Terrace. And the hidden source field is sent.

</details>

### Practice: what was really sent

{{picture 12-053-0 | Practice: what was really sent. Terminal - real output from FormEcho $ # predict.html, submitted without changes POST /echo city = 'Lisbon' news = 'yes' table = 't2' source = 'newsletter'}}

And here’s the real output: `city = "Lisbon"`, `news = "yes"`, table equals t two, and `source = "newsletter"`. Four fields, out of seven controls. If your list matched, you understand exactly how forms decide what to send: a name, not disabled, and for checkboxes, ticked.

## Never trust the client {: data-t="2500" }

### Ways around browser validation

{{picture 12-054-0 | Ways around browser validation. Send the request directly, with curl or a script One command, as you saw Edit the page in the developer tools Delete required or max, then submit Turn validation off: <form novalidate> One attribute An old or unusual browser Some checks may simply be missing}}

To make the point completely clear, here are four ways around browser validation, all easy. Sending the request directly, with curl or a small script, as you saw. Editing the page in the browser’s developer tools, from Chapter 11: delete the required attribute, and submit. The novalidate attribute on a form turns off all its built-in checks. Developers sometimes use it when JavaScript does the checking instead. And an old or unusual browser, which may simply not support some checks. None of these needs any special skill. So: browser validation helps honest users. Server validation stops everyone else.

### What if someone types HTML?

{{picture 12-055-0 | What if someone types HTML?. e e http://localhost:5080/echo What the server received Method: POST mame value msg |<b>Hello</b> <i>there</i> Back}}

One more security preview. What if someone types HTML tags into a form? I sent the message: less-than b, Hello, and less-than i, there, with closing tags. Here’s FormEcho’s page, for real. The tags are shown as text, not as bold and italic. That’s because FormEcho encodes everything it puts in a page, turning each less-than sign into ampersand l t, as you learned in Chapter 11. If it didn’t, someone could put a script into a page that other people see.

That attack is called cross-site scripting, and it’s one of the most common on the web. ASP.NET Core encodes output for you automatically, and Chapter 27 covers it in detail.
