---
chapter: 14
lesson: 5
---

# Guided exercises

## Guided exercise 1 {: data-t="3194" }

### Guided exercise 1: Sunny Café on a phone

{{picture 14-053-0 | Guided exercise 1: Sunny Café on a phone. Make Sunny Cafe's website work well ona phone Check the viewport line, then add a max-width: 600px media query that saves space on small screens.}}

Time for the guided exercises. Follow along with me: the finished files are in this chapter’s code folder, in SunnyCafe. Open your own copy of Sunny Café from Chapter 13. Exercise one: make the website work well on a phone. Every page already has the viewport line, so start by checking that: open each page, and look in the head. Then open the home page with the device toolbar, at 390 pixels wide.

### Before: Chapter 13’s stylesheet on a phone

{{picture 14-054-0 | Before: Chapter 13’s stylesheet on a phone. Sunny Café Home | Menu | Contact Sunny Café Home | Menu | Contact Fresh coffee, homemade cake Fresh coffee, homemade /// cake iI] fp Sunny Café has served the town since 2019. Every cake is baked here, every morning. ( Chapter 13 version With this chapter's media query}}

On the left is Chapter 13’s version, on the phone. It works, because the viewport line was there, and the image already has max width a hundred percent. But it wastes space. The header, with its desktop padding, wraps onto two lines, and is 91 pixels tall. The white card has 32 pixels of padding on each side, so the text is only 326 pixels wide, and the heading wraps onto two lines. On the right, with the media query you’re about to write.

The header fits on one line, and is 54 pixels tall. The text is 358 pixels wide, and the heading fits on one line. The heading starts 65 pixels higher up the screen. On a phone, every bit of height matters, because it’s the difference between seeing the content straight away, and having to scroll.

### Section 10: small screens

{{code 14/SunnyCafe/css/style.css 212-226}}

Here’s the code, at the end of the stylesheet. Because the café was designed for desktops first, this is a max width media query: it only applies up to 600 pixels wide. The header gets smaller padding, and the café’s name a smaller font size: 1.4 rem instead of 1.8. Main loses its margin, so the white card goes right to the edges, and its rounded corners, which would look odd at the edges. Its side padding drops from 32 pixels to 16.

{{code 14/SunnyCafe/css/style.css 218-231}}

And table cells get a little less padding, so the menu table fits comfortably. It must come at the end of the stylesheet. These rules have the same specificity as the original rules, so they only win because they come later. If you put the media query at the top, the normal rules below would override it, and nothing would change. That’s a very common mistake.

### The menu page: phone and tablet

{{picture 14-057-0 | The menu page: phone and tablet. Sunny Café Home | Menu | Contact Home | Menu | Contact Sunny Café Menu Drinks and food (prices include VAT) Item Details Price Menu Coffee 250 ml €2.20 Tea 300 ml €1.80 Drinks and food (prices include VAT) Cake €3.75, one slice (V) Item Details Price (V) means vegetarian. Coffee 250 ml €2.20 Phone: 390px, media query on Tablet: 768px, media query off}}

Then check every page at different widths. Here’s the menu page on the phone: the table fits, with no sideways scrolling. And on a tablet, 768 pixels wide. That’s above 600, so the media query is off, and the page looks like the desktop version, which has plenty of room at this width. Drag the device toolbar’s edge slowly from 320 to 1,200 pixels, and watch for anything that breaks. That’s how I found the next problem.

## Guided exercise 2 {: data-t="3400" }

### Guided exercise 2: a real bug on the order form

{{picture 14-058-0 | Guided exercise 2: a real bug on the order form. y Sunny Café Home | Menu | Contact How many? \ Order ahead Collection Your drink Name for the order [ Drink [ Choose a drink... = Pick-up time (8:00 to 17:30) | - U O Small O Large (+€0.50) © Oat milk © Extra shot Anything else? / How many? | The text box sticks out The page became 437px wide}}

Exercise two is a bug I really found while making this chapter. I opened the order page on the phone, and everything was a little too small. Compare it with the other pages: the text is smaller. That’s the first clue. I asked the browser for the page’s width. On every other page, it was 390. On this page: 437. Something was wider than the screen, so the phone zoomed out to fit it, and everything shrank. Scrolling down shows the culprit: the anything else box sticks out past the edge. Measured: the text area was 393 pixels wide, and the fieldset around it had grown to 419 pixels, on a screen of 390.

### Why it was too wide, and the fix

{{code 14/SunnyCafe/css/style.css 134-149}}

There were two causes, working together. In the HTML, the text area has cols equals 40, from Chapter 12, which asks for a box about 40 characters wide. On a phone, that’s too wide. And fieldsets have an unusual default. Most boxes shrink to fit their container, but a fieldset, by default, refuses to become narrower than its widest content. So the wide text area pushed the fieldset wider, and the fieldset pushed the page wider. Line 138 fixes that: min width zero allows the fieldset to shrink.

{{code 14/SunnyCafe/css/style.css 145-160}}

And lines 158 to 160: text area, max width a hundred percent. The text area can never be wider than its container, whatever cols says. I tested the two lines separately, to be sure both were needed. With only the text area rule, the page was still 437 pixels wide, because the fieldset still refused to shrink. With only the fieldset rule, it was 425. With both: 390. Testing each change on its own, and measuring, is how you find out which part of a fix really works.

### After the fix

{{picture 14-061-0 | After the fix. Collection Sunny Café Home | Menu | Contact Name for the order Order ahead | J Your drink Pick-up time (8:00 to 17:30) iC) | Drink | Choose a drink... | Anything else? O Small O Large (+€0.50) © Oat milk © Extra shot e 4) / How many? | 390px wide, like every other page The text box: 328px, inside the fieldset}}

And after the fix. The page is 390 pixels wide again, the text is the normal size, and the fieldsets are 354 pixels wide. Scrolling down, the text area is 328 pixels wide, safely inside its fieldset, and the buttons fit underneath. The lesson: one wide element can break a whole page on a phone, and the symptom, everything looking slightly small, doesn’t point to the cause. Measure, and find the widest thing.

## Guided exercise 3 {: data-t="3584" }

### Guided exercise 3: Sunny Café for everyone

{{picture 14-062-0 | Guided exercise 3: Sunny Café for everyone. Make Sunny Café accessible, and follow the device's settings A skip link, a named nav, main with an id, visible focus, dark mode and reduced motion. Then check with axe and the keyboard.}}

Exercise three: make Sunny Café accessible, and make it follow the device’s settings. On every page: add the skip link as the first thing in the body, add `aria-label` equals Main to the nav, and add id equals main to the main element. In the stylesheet: the focus visible rule, the skip link rules, a dark mode media query, and a reduced motion one. You’ve seen all of these. Here are the last two.

### Sections 11 and 12: dark mode and less motion

{{code 14/SunnyCafe/css/style.css 234-249}}

Section 11 is dark mode, and it’s just the variables, exactly like the night theme from Chapter 13, but switched on automatically by prefers color scheme dark. The brand colour becomes gold, and on brand, the text on top of it, becomes dark, so the header text stays readable.

{{code 14/SunnyCafe/css/style.css 239-254}}

Section 12 is reduced motion. The café has no animations yet, so this rule is a safety net: if anyone adds a transition or an animation later, it’s switched off for people who ask for less motion. It uses the universal selector, star, and the word important, which you haven’t used before. Exclamation mark important makes a declaration win over normal declarations, whatever their specificity. It’s almost always a bad idea, because it breaks the normal cascade. This is one of the few accepted uses: a safety rule that must win everywhere.

### Sunny Café in dark mode, on a phone

{{picture 14-065-0 | Sunny Café in dark mode, on a phone. Sunny Café Home | Menu | Contact Sunny Café Home | Menu | Contact Fresh coffee, homemade cake Menu Drinks and food (prices include VAT) Item Details Price Coffee 250 ml €2.20 ») Tea 300 ml €1.80 Cake one slice (V) €3.75 (V) means vegetarian. Sunny Café has served the town since 2019. Every cake is baked here, every morning. Pd Home, dark setting Menu, dark setting}}

Here’s the result on the phone, with the device in dark mode. A gold header, with dark text. The coffee cup picture keeps its light background, because it’s an image. That’s fine here, but for some images you might want a darker version. And the menu page. Same HTML, same stylesheet. The phone layout from exercise one, and the dark colours from exercise three, combine automatically, because each media query only changes its own part.

### Checking: axe on every page, and the keyboard

{{picture 14-066-0 | Checking: axe on every page, and the keyboard. Real output: axe-core in Chromium, and the Tab test $ # axe.run() on each page of SunnyCafe index.html 0 violations menu. html 0 violations contact.html 0 violations order. html 0 violations $ # order.html: Tab, again and again a Skip to main content, a Home, a Menu, a Contact select#drink[select-one], input#sz-s[radio], input#x-oat[checkbox], input#x-shot[checkbox] inpu…}}

Finally, check. Axe, on all four pages: zero violations each. And the keyboard, on the order page. The skip link, then Home, Menu, and Contact. Then the drink drop-down, and the first size radio button. Notice what happens next: only one radio button is in the list. That’s correct. Tab moves into a group of radio buttons once, and the arrow keys choose between them. Then the two checkboxes, the number, the name, and the pick-up time, which took two presses: one for the hours, and one for the minutes. Every control can be reached, in a sensible order: the same order as the page.

You get that for free when the HTML is in a sensible order, and you don’t rearrange things with CSS. That’s one more reason to write the HTML in reading order first.
