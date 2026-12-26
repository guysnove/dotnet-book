---
chapter: 12
lesson: 2
---

# Input types and choices

## Input types {: data-t="718" }

### input-types.html: one element, many types

{{code 12/FormEcho/wwwroot/input-types.html 7-22}}

The input element has a type attribute, and changing it changes the control completely. Here’s a page called input types, with nine of them. This time, the form’s method is post. Text: a normal text box. Email: a text box for an email address, which the browser can check. Password: a text box that hides what you type. Number: a box for numbers, with up and down arrows, and optional min and max. Date and time: boxes with a calendar or a clock. Tel: for phone numbers.

It looks like a text box, but on a phone it shows a number keypad. Search: a text box for searching, usually with a small cross to clear it. And range: a slider, for when the exact number doesn’t matter much.

### Input types, filled in

{{picture 12-016-0 | Input types, filled in. A screenshot of the page in the browser. The text of the lesson describes it.}}

The real screenshot, with values filled in. The password shows dots instead of letters. The number box is narrow. The date shows 11, 14, 2026, with a calendar icon, and the time shows 9:30 AM, with a clock icon. The search box has a small cross, to clear it. Notice the date is shown month first, the American way, because this browser’s language is set to American English. A browser set to British English, or Portuguese, shows the same date as 14, 11, 2026. The user sees their own format. Now let’s see what’s actually sent.

### Input types: the rest of the page

{{picture 12-017-0 | Input types: the rest of the page. Screenshot. http://localhost:5080/input-types.html; Email Password Number; Date; Time AM; Search Range; Chromium (scrolled down)}}

And scrolled down, the rest of the page: the phone and search boxes, the range slider, sitting in the middle of its track, and the Send button. Browsers draw these controls differently from each other, and differently on phones. With CSS, in the next chapter, you can change many of their colours and sizes.

### What the input types sent

{{picture 12-018-0 | What the input types sent. Terminal - real output from FormEcho; $ after pressing Send; POST /echo; t = "Hello"; email = "ana@example.com"; pw =; n= "3"; d = "2026-11-14"; tm = "09:30"; tel = "+10000000000"; s = "Lemon"; "5"}}

The real output. A POST request to `/echo`. Notice there’s no question mark in the address this time: with POST, the data is sent inside the request, not in the address. More on that shortly. And look at the values. The password arrived as plain text: secret 123. The dots were only on the screen. The date arrived as 2026 dash 11 dash 14: year, month, day, whatever format the user saw. And the time arrived as 9 30, in 24-hour time, not 9:30 AM. That’s very helpful: the server always gets the same, unambiguous format.

And the slider sent five: its middle value, because nobody moved it. Every value is sent as text, even numbers. The server has to turn three into the number three, exactly like `int.Parse` in your C# programs. ASP.NET Core will do that for you.

### How special characters travel

{{picture 12-019-0 | How special characters travel. Real output: the address after a GET search for café & cake 50%; $ # get-post.html: search for café & cake 50%; http://Localhost :5080/echo ?q=caf%C3%A9+%26+cake+50%25; GET /echo?q=caf%C3%A9+%26+cake+50%25; q = "café & cake 50%"}}

What happens to special characters in a GET address? I searched for café, ampersand, cake, 50%. Here’s the real address. Spaces became plus signs. The é became percent C three, percent A nine: the two bytes that UTF eight uses for é, written as codes. The ampersand became `%26`, because a real ampersand separates fields in a query string. And the percent sign itself became `%25`. This is URL encoding, and the browser does it for you.

And the server decoded it all back to exactly what was typed: café and cake 50%. You’ll almost never need to encode by hand, but now you know why addresses sometimes look like this. If you ever see `%20` in an address, that’s a space, as you saw in Chapter 11.

### Choosing an input type

| You need… | Use | Why |
| --- | --- | --- |
| A name, a title | `type="text"` | Plain single-line text |
| An email address | `type="email"` | Checked by the browser; @ keyboard on phones |
| A secret | `type="password"` | Hidden on screen (not encrypted!) |
| A quantity | `type="number"` | Arrows, min, max, number keypad |
| A date or time | `type="date"` / `"time"` | Calendar and clock; sent as 2026-11-14 / 09:30 |
| A phone number | `type="tel"` | Phone keypad; no format checking |
| A long message | `<textarea>` | Several lines (coming up) |

Here’s a guide to choosing the right type. Choosing well helps everyone, especially on phones, where each type can bring up a different keyboard. Text for names and titles. Email for email addresses. Phones show a keyboard with an at sign. Password for secrets. Remember: it only hides the text on screen. It doesn’t protect it on its way to the server. That’s the job of HTTPS, from Chapter 2. Number for quantities. Date and time, which always arrive in a standard format. Tel for phone numbers. Phone numbers vary so much around the world that the browser doesn’t check their format. And for a longer message, a text area, which you’ll see in a moment.

### Which control for which question?

| The question | Best control |
| --- | --- |
| Pick exactly one from 2 to 5 options | Radio buttons |
| Pick exactly one from many options | A drop-down (select) |
| Pick any number of options | Checkboxes |
| Yes or no, like agreeing to terms | One checkbox |
| Free text: one line | `input type="text"` (or email, tel…) |
| Free text: several lines | textarea |

And here’s a quick guide to choosing the right control for a question. Exactly one choice from a few options: radio buttons, because people can see every option at once. Exactly one choice from many options, like a country: a drop-down, to save space. Any number of choices: checkboxes. A yes or no question: a single checkbox. And free text: a one-line input, with the most specific type you can, or a text area for several lines. If you’re unsure, think about the person filling it in: what’s quickest and least likely to go wrong?

## Choices {: data-t="1088" }

### choices.html: radio buttons and checkboxes

{{code 12/FormEcho/wwwroot/choices.html 8-23}}

Often you want people to choose rather than type. Here’s a page called choices, a coffee order. Lines 11 to 19 are radio buttons, for choosing exactly one option. What makes them a group is that they share the same name: size. Choosing one un-chooses the others. Each has its own id, for its label, and its own value, which is what’s sent. The checked attribute on medium makes it chosen to begin with. Like controls, it’s a boolean attribute: it has no value.

The fieldset groups related controls, and draws a box around them. The legend is the group’s caption. Screen readers read the legend with each option: size, small; size, medium. Without it, small, medium, and large would be meaningless on their own.

{{code 12/FormEcho/wwwroot/choices.html 17-32}}

Lines 21 to 27 are checkboxes, for choosing any number of options, including none. Here, both share the name extras, so the server will receive a list.

### choices.html: drop-downs and text areas

{{code 12/FormEcho/wwwroot/choices.html 29-44}}

And the rest of the page. A select element is a drop-down list. Each option has a value, which is sent, and text, which is shown. The first option has an empty value, meaning no cake. Drop-downs are good when there are many options, or little space. A textarea is a box for several lines of text. Rows and cols suggest its size in lines and characters. Unlike input, it has a closing tag, and anything between the tags is its starting text.

### Choices, filled in

{{picture 12-025-0 | Choices, filled in. Screenshot. http://localhost:5080/choices.html; Order a coffee; Chromium; Size Small Medium Large; Extras Oat milk Extra shot; Add a cake Lemon tart; Notes for the barista Not too hot, please; Order}}

The real screenshot. The two fieldsets are drawn as boxes, with their legends in the border. I’ve chosen large, so medium is no longer chosen. Both checkboxes are ticked. Lemon tart is chosen in the drop-down. And there’s a note for the barista.

### Labels beside, or labels above?

| Label beside the control, like most examples in this chapter | Label above the control, one field per line |
| --- | --- |
| Compact on a wide screen | Easy to scan from top to bottom |
| Labels of different lengths look ragged | Works on any screen width |
| Can get squashed on a phone | Room for longer labels and hints |
| Fine for short forms | Often the clearest for longer forms |

Where should labels go? Both common layouts work, and with CSS you can choose either. Labels beside their controls are compact on a wide screen, and fine for short forms. But labels of different lengths make the boxes ragged, and on a narrow phone screen, things get squashed. Labels above their controls, with one field per line, are easy to scan from top to bottom, work on any screen width, and leave room for hints like at least eight characters.

For longer forms, this is often the clearest layout. Either way, each checkbox and radio button keeps its label right beside it. Chapter 14, on responsive design, returns to layouts that adapt to phones.

### What the choices sent

{{picture 12-027-0 | What the choices sent. Terminal real output from FormEcho; $ # after pressing Order; POST /echo; size = "Large"; extras =; extras = "extra-shot"; cake = "Lemon"; notes = "Not too hot, please"}}

And the real output. `Size=large`: only the chosen radio button is sent, with its value, not its label. Extras appears twice, once for each ticked box: oat milk and extra shot. Unticked boxes send nothing at all. `cake = "Lemon"`, the value of the chosen option, not the text Lemon tart. And the note. Two lessons here. First: the value attribute is what the server sees, so make values simple and stable, like lemon, and use the visible text for people.

You can change Lemon tart to Lemon tart with cream, and the server code won’t break. Second: a name can arrive several times. ASP.NET Core can collect repeated names into a list, like a List of string in C#.

### When nothing is chosen

{{picture 12-028-0 | When nothing is chosen. Terminal - real output from FormEcho; $ # submitted without changing anything; POST /echo; size = "medium"; Cake = ""; notes =; $ # notes typed on two Lines; POST /echo; size = "medium"; cake = ""; notes = "Line one; Line two"}}

What’s sent when someone changes nothing? I submitted the choices form straight away. Here’s the real result. Size is medium, because medium was checked to begin with. Cake is an empty string, the value of No cake. Notes is empty too. And extras doesn’t appear at all, because no checkbox was ticked. The server has to understand that a missing field means no. And when I typed notes on two lines, the line break was sent too. Text areas keep their new lines, unlike paragraphs in HTML.

If you show that text on a page later, the browser will squash the new line into a space again, as you learned in Chapter 11. That’s something to remember when TaskFlow shows a task’s notes.

### More choices: multiple, optgroup and datalist

{{code 12/FormEcho/wwwroot/more-choices.html 10-25}}

Three more ways to offer choices. Here’s a page called more choices. Multiple on a select turns it into a list where several options can be chosen, by holding Control, or Command on a Mac. `size="6"` shows six rows. Optgroup groups the options under headings that can’t be chosen themselves: sponges and tarts.

{{code 12/FormEcho/wwwroot/more-choices.html 17-36}}

And a datalist offers suggestions for a normal text box. The input’s list attribute matches the datalist’s id. People can pick a suggestion, or type anything else.

### More choices, in the browser

{{picture 12-031-0 | More choices, in the browser. Screenshot. http://localhost:5080/more-choices.html; Build a cake box; Cakes (hold Ctrl, or Mac, to choose several) Sponges; Vanilla; Chocolate; Message on the card birthday! Add to basket; Chromium}}

The real screenshot: a list box, with the group names in bold, and vanilla and lemon both chosen. And the card message, with happy birthday picked from the suggestions.

### What a multiple select sends

{{picture 12-032-0 | What a multiple select sends. Terminal - real output from FormEcho; $ # after pressing Add to basket; POST /echo; cakes = "vanilla"; cakes = "Lemon"; card = "Happy birthday!"}}

And what was sent: cakes twice, vanilla and lemon, like the checkboxes, and the card message. A list that allows several choices is harder to use than checkboxes, because people don’t know about holding Control. So prefer checkboxes when there are only a few options.

### Radio buttons or checkboxes?

| Radio buttons: `type="radio"` | Checkboxes: `type="checkbox"` |
| --- | --- |
| Exactly one choice | Any number of choices, even none |
| Same name for the whole group | Unticked boxes send nothing |
| Can’t be un-ticked by clicking again | A single box works alone too |
| Size: small, medium or large | Extras; I agree to the terms |

Beginners often mix these two up, so here’s the difference. Radio buttons are for exactly one choice from a group. They share one name. Once one is chosen, you can’t un-choose it by clicking again: you can only choose another. The name comes from old car radios, where pressing one station button popped the others out. Checkboxes are for any number of choices, including none. And a single checkbox on its own is perfect for a yes or no question, like I agree to the terms. If it’s unticked, nothing is sent, which the server should treat as no.
