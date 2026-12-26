---
chapter: 15
lesson: 5
---

# Events and timers

## Events {: data-t="3845" }

### Events: script.js

{{code 15/Events/script.js 1-16}}

Now events: making the page react. This page is a loyalty card: a button that adds a stamp, a status paragraph, and a name box. Lines 2 and 3 find the button and the status paragraph. Line 5: `addEventListener`. It means: when this event happens on this element, run this function. The event is click, and the function is an arrow function. The browser stores the function, and calls it every time the button is clicked. Not now: later. Inside, lines 6 to 12: add one to stamps. At ten, show the free coffee message, and disable the button. Otherwise, show the count. Line 13 logs each click.

{{code 15/Events/script.js 7-22}}

And lines 19 to 22 listen to a different event: input, which happens every time the text in a box changes, as the person types. The preview shows the trimmed name, or nobody yet, using the double bar, which means or. If the name is empty, which is falsy, the text after the double bar is used.

### After three clicks, and typing a name

{{picture 15-093-0 | After three clicks, and typing a name. Screenshot. localhost:5090/Events/ Chromium - after 3 clicks and typing Ana; Loyalty card; Add a stamp; 3 of 10 stamps; Name on the card 'Ana; Card for: Ana}}

Here’s the real page, after the browser clicked the button three times, and typed Ana. The status says 3 of 10 stamps, and the preview says Card for: Ana, updated letter by letter as the name was typed. After seven more clicks, the status became: 10 of 10 stamps: your next coffee is free! And the browser confirmed that the button was disabled. The status paragraph also has an attribute you met in the last chapter, `aria-live="polite"`.

That tells screen readers to announce the new text when it changes, so a blind customer hears the count too. And because it’s a real button, the keyboard works with no extra code. I opened the page fresh, pressed Tab once, which focused the button, then pressed Enter, and then Space. The status said: 2 of 10 stamps. Both keys clicked it. A div with a click listener would have done nothing, as you saw in Chapter 14.

### Events you’ll use most

{{picture 15-094-0 | Events you’ll use most. Event Happens when... Typical use; a button or link is pressed (mouse, Enter, click Space, a tap) buttons; the value of a box, list or checkbox; input live totals, previews, counters changes; change a change is finished (for text: when checkboxes, drop-downs leaving the box); submit a form is sent (button, or Enter checking a form; staying on the page; keydown a key is pressed keyboard shortcuts; DOMContentLoaded the HTML has been read not needed with defer}}

Here are the events you’ll use most. Click: a button or a link was pressed, by any means: a mouse, Enter, Space, or a finger. Input: the value of a box, a list, or a checkbox changed. Perfect for anything live. Change: similar, but for text boxes, it only happens when the person finishes and leaves the box. Submit: a form is being sent. It happens on the form, not the button, whether the person clicks the button or presses Enter in a box. It’s the right event for checking a form. Key down: a key was pressed.

And `DOMContentLoaded`: the HTML has been read. Older tutorials wrap all their code in it. With defer, you don’t need it, because a deferred script already waits for the HTML.

### MenuFilter: hiding items, and one listener for many buttons

{{code 15/MenuFilter/script.js 1-16}}

Two more event techniques, on a menu page. Each item is an li, with a `data-veg` attribute, yes or no, and an Add button. There’s also a vegetarian only checkbox, and a basket line. Lines 2 to 7: when the checkbox changes, loop over every li, with `querySelectorAll`, and set its hidden property. Hidden is an HTML attribute: hidden elements aren’t shown, and screen readers skip them too. Lines 11 to 19 show event delegation. Instead of adding a listener to every Add button, there’s one listener, on the whole list. Clicks bubble up: a click on a button is also a click on its li, and on the list. `event.target` is the element that was really clicked, and closest finds the nearest button with the class add, from there upwards.

{{code 15/MenuFilter/script.js 4-19}}

Then the item’s name is read from the li’s first piece of text, added to the basket array, and shown. One listener works for any number of buttons, including ones added later by JavaScript.

### Vegetarian only, and two items added

{{picture 15-097-0 | Vegetarian only, and two items added. Screenshot. localhost:5090/MenuFilter/ Chromium; Menu; Vegetarian only; Lemon tart; Carrot cake; Basket: Lemon tart, Carrot cake}}

The real page, after ticking vegetarian only, and clicking Add on two items. The bacon roll and the ham sandwich are hidden, and the basket line says: Basket: Lemon tart, Carrot cake.

### MenuSearch: filtering as you type

{{code 15/MenuSearch/script.js 1-16}}

And a pattern you’ve used on many websites: a search box that filters a list as you type. This page has a search box and eight dishes. Line 3: `querySelectorAll` returns a node list, which isn’t quite an array. The three dots inside square brackets turn it into a real array. Lines 5 to 14: take the typed words, trimmed and in lower case. For each dish, check whether its name, also in lower case, includes them. Hide the dishes that don’t match, and count the ones that do. Comparing in lower case makes the search ignore capital letters.

{{code 15/MenuSearch/script.js 8-23}}

Lines 15 to 19: if nothing matches, say so clearly, quoting what was typed. Otherwise, say how many of the eight are shown. The count paragraph has `role="status"`, so a screen reader user hears the result as they type. And line 23: run it once at the start, so the count appears before anything is typed.

### Searching for choc

{{picture 15-100-0 | Searching for choc. Screenshot. localhost:5090/MenuSearch/ Chromium after typing choc; Menu; Search the menu; 2 of 8 dishes; Hot chocolate Chocolate cake}}

The real page, after typing choc: 2 of 8 dishes: Hot chocolate and Chocolate cake. Notice that hot chocolate matched, even though choc is in the middle of its name. I tested more cases. Cake: 2 of 8 dishes. Cake, in capitals: 2 of 8 dishes, the same, thanks to lower case. Xyz: No dishes match "xyz". And emptying the box: 8 of 8 dishes, all of them again.

### Disclosure: an accessible show and hide button

{{code 15/Disclosure/script.js 4-19}}

And a very common pattern: a button that shows and hides a panel, here the café’s opening hours. In the HTML, the button has `aria-expanded="false"`, which tells screen readers the panel is closed, and `aria-controls`, with the panel’s id. The panel starts with the hidden attribute. Lines 4 to 7: `setOpen` shows or hides the panel, and keeps `aria-expanded` in step, as the text true or false. Lines 9 to 11: a click toggles it.

If the panel is hidden, open it, otherwise close it. And lines 14 to 19 listen for key down on the whole document. `event.key` is the name of the key. If it’s Escape, and the panel is open, close it, and give the focus back to the button, so keyboard users aren’t lost.

### closed, then opened with the keyboard

{{picture 15-102-0 | closed, then opened with the keyboard. Screenshot. localhost:5090/Disclosure/ Chromium - after Tab and Enter; Sunny Café; Opening hours; Monday to Friday: 8:00 to 18:00 Saturday: 9:00 to 17:00 Sunday: closed; 12 Market Street}}

When the page opened, it showed just the button: the panel was hidden. Then I pressed Tab and Enter, with no mouse at all. Here’s the real result: the panel opened, and `aria-expanded` became true. In the accessibility tree, the button now appears as: button, opening hours, expanded. That’s what a screen reader announces. Then I pressed Escape. The panel was hidden again, `aria-expanded` was false, and the focused element was the button, hours-button. You could also use HTML’s own details and summary elements for this, which need no JavaScript at all. When HTML can do the job, prefer it, just as with ARIA in Chapter 14.

## Timers {: data-t="4373" }

### Countdown: setinterval

{{code 15/Countdown/script.js 1-12}}

One more tool: timers. You met set timeout, which runs a function once, later. Set interval runs a function again and again. Here’s a countdown for a coffee order. Line 4: `setInterval`, a function, and a thousand milliseconds: run this every second. It returns a number that identifies the timer. Inside: count down, and show the seconds left, with a little conditional to say second, not seconds, for one. And at zero, show the final message, and call `clearInterval` with the timer’s number, to stop it. Forgetting that is a classic mistake: the function would keep running every second, for as long as the page is open.

### The countdown, as it really happened

{{picture 15-104-0 | The countdown, as it really happened. Real output: the status text, read at these moments after loading; # after 0.2 seconds; Your coffee will be ready in 3 seconds. $ # after 1.2 seconds; Your coffee will be ready in 2 seconds. # after 2.2 seconds; Your coffee will be ready in 1 second. # after 3.3 seconds; Your coffee is ready. Enjoy!}}

I read the status text at four moments after the page loaded. After 0.2 seconds: Your coffee will be ready in 3 seconds. After 1.2: Your coffee will be ready in 2 seconds. After 2.2: Your coffee will be ready in 1 second., singular. And after 3.3: Your coffee is ready. Enjoy! The status paragraph has `role="status"`, so screen readers announce each change, without moving the focus.

## Events {: data-t="4464" }

### QUICK CHECK

{{picture 15-105-0 | Question: Ten Add buttons are inside one <ul>. What's the simplest way to handle all their clicks? A) Ten separate functions. B) One listener on the <ul>, using event.target. C) An onclick attribute on each button. D) A setTimeout that checks every second.}}

A quick check. Ten Add buttons are inside one list. What’s the simplest way to handle all their clicks?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 15-105-1 | Question: Ten Add buttons are inside one <ul>. What's the simplest way to handle all their clicks? A) Ten separate functions. B) One listener on the <ul>, using event.target. C) An onclick attribute on each button. D) A setTimeout that checks every second. Note: clicks bubble up to the list; event.target (with closest) says which button was clicked.}}

B. One listener on the list, using `event.target` and closest to find which button was clicked. That’s event delegation.

{{picture 15-106-1 | input or change? A real test. Real output: the console, while typing Ana and pressing Tab; $ # a box with an input listener and a change listener; input: "A"; input: "An"; input: "Ana"; change: "Ana"}}

Here’s the difference between input and change, for real. This page has a text box with two listeners, one for each event, each logging the box’s value. I clicked the box, typed A, n, a, and pressed Tab. Input happened three times, once for each letter: A, then A n, then Ana. Change happened only once, when the focus left the box, with the finished value. So for a live preview or a live total, use input. For something that should happen once, when a person has finished, use change.

</details>

### The event object

{{code 15/EventObject/script.js 1-13}}

Every listener function receives one argument, usually called event: an object describing what happened. You used it for prevent default. Here’s what else it holds. Lines 2 to 6: one listener for each button. `event.type` is the name of the event, and `event.target` is the element it happened on. Lines 8 to 13: a key down listener on a text box. `event.key` is the key’s name, and shift key says whether Shift was held. When the key is Enter, it logs the box’s value, from `event.target` `.value`.

### The event object, really logged

{{picture 15-108-0 | The event object, really logged. Real output: the console, after two clicks, then typing Sun and Enter; $ # click Large, click Small, then type S (with Shift), u, n, Enter; click on #Large; click on; keydown: key="Shift" shift=true; keydown: key="S" shift=true; keydown: key="u" shift=false; keydown: key="n" shift=false; keydown: key="Enter" shift=false; Enter pressed: checking code "Sun"}}

The browser clicked large, then small, then typed a capital S, u, n, and pressed Enter. The real console: click on `#large`, click on `#small`. Then the key presses: Shift itself is a key down, then a capital S with shift true, u and n with shift false, and Enter, which logged the code, Sun. Notice that key gives the actual character, capital S, so you rarely need to check Shift yourself. Key names like Enter, Escape, Tab, and Arrow Down are listed on MDN, which is linked in your resources.
