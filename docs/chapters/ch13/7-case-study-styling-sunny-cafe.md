---
chapter: 13
lesson: 7
---

# Case study: styling Sunny Café

## Case study {: data-t="4582" }

### Case study: one stylesheet for Sunny Café

1. **Four pages:** index, menu and contact from Chapter 11, and the order form from Chapter 12.
2. **One file:** css/style.css, linked from every page.
3. **Eight sections:** variables, page, header, content, tables, lists, forms, footer.
4. **Elements, not classes:** the HTML barely changed, so the rules select header, nav, main, table…
5. **Checked:** stylelint, html-validate and LinkChecker, with real results.

Now for this chapter’s case study: styling Sunny Café’s whole website with one stylesheet. Four pages: the home, menu, and contact pages from Chapter 11, and the order form from Chapter 12. One file, `style.css`, in a folder called css, linked from every page. Keeping CSS in its own folder is a common convention, and ASP.NET Core projects do the same. The stylesheet is organised into eight commented sections, so it’s easy to find things. Because the HTML barely changed, the rules mostly select elements, like header, nav, main, and table, rather than classes.

That works well for a small site with consistent HTML. In bigger projects, you’d add classes for more control. And everything was checked with three tools, which you’ll see at the end.

### Styling by element, or by class?

| By element: `header { … } table { … }` | By class: `.site-header { … } .menu-table { … }` |
| --- | --- |
| No changes to the HTML | Add class names to the HTML |
| Every table looks the same | Each part chooses its own look |
| Fine for small, consistent sites | Scales to big applications |
| Hard when two tables need different looks | Names explain what each part is |

The case study mostly styles elements, not classes. Is that good practice? It depends on the size of the project. Styling by element needs no changes to the HTML, and keeps everything consistent: every table looks the same. That’s perfect for a small site like Sunny Café. But it becomes a problem when two tables need different looks. Styling by class means adding class names to the HTML, like site header or menu table. Each part chooses its own look, and the names explain what each part is.

That scales to big applications like TaskFlow, which will mostly use classes. A common middle way, used here: element rules for sensible defaults, and classes for anything special.

### style.css: variables, page and header

{{code 13/SunnyCafe/css/style.css 1-16}}

Here’s the stylesheet. Section one: nine custom properties for the colours and the corner radius. `--on-brand` is the colour of text on top of the brand colour, which will matter for the night theme.

{{code 13/SunnyCafe/css/style.css 30-45}}

Section two: border box for every element, and the body’s margin, font, line height, and colours. And all links take the brand colour.

{{code 13/SunnyCafe/css/style.css 51-66}}

Section three: the header is a flex container, with space between, so the café’s name is on the left and the nav on the right. `flex-wrap` lets the nav move underneath on narrow screens.

### style.css: content, tables, lists, forms

{{code 13/SunnyCafe/css/style.css 66-81}}

The nav links are bold, with no underline, padding, and rounded corners, and a darker background on hover or focus. Notice that `nav a` is more specific than the plain `a` rule, so these links use the `--on-brand` colour, not the brand colour.

{{code 13/SunnyCafe/css/style.css 66-80}}

Section four: main is a white card, at most 820 pixels wide, centred with `margin: auto`. Headings use the brand colour, and images get rounded corners.

{{code 13/SunnyCafe/css/style.css 93-108}}

Section five: tables with collapsed borders, full width, a muted caption, and a line under each row.

{{code 13/SunnyCafe/css/style.css 149-174}}

Section seven styles the order form. Notice the attribute selectors: `input[type="text"]`. They select inputs by their type attribute, so text, number, and time boxes are styled, but checkboxes and radio buttons keep their normal look. `font: inherit` makes form controls use the page’s font, which they don’t do by default.

### The home page

{{picture 13-136-0 | The home page. Sunny Café Home Menu Contact; Fresh coffee, homemade cake}}

Focused controls get the orange outline. Buttons use the brand colour. And the reset button gets an outlined, lighter style, so it’s clearly the less important action.

And here’s the real result. The home page: the brand header with the name and navigation, the content card, and the coffee picture with rounded corners. Remember: the only change to this page’s HTML was the link element.

### The contact page

{{picture 13-138-0 | The contact page. Screenshot. Chromium; Sunny Café Home Menu Contact; Contact and opening hours; Sunny Café 12 Market Street Phone hello@example.com; Opening hours; Monday to Friday 8:00 to 18:00; Saturdav}}

The contact page: the same header, so the site feels consistent. The address, the links in the brand colour, and the opening hours, with bold days and muted times.

### The order form, with the focus on Drink

{{picture 13-139-0 | The order form, with the focus on Drink. Screenshot. Chromium (keyboard focus on the drink list); Sunny Café; Home Menu Contact; Order ahead; Your drink; Drink) Choose a drink... Small Large (+€0.50); Oat milk Extra shot; How many? 1}}

And Chapter 12’s order form, with the keyboard focus on the drink list. The fieldset has a soft rounded border, the legend is in the brand colour, the controls use the page’s font, and the focused drop-down has the orange outline.

### The order form’s buttons

{{picture 13-140-0 | The order form’s buttons. Screenshot. Chromium (scrolled down); Collection; Name for the order; Pick-up time (8:00 to 17:30); Anything else?}}

Scrolled down: the collection fieldset, and the two buttons. Place order is solid red, the main action. Start again is just outlined, so nobody mistakes it for the main button and loses their order. Visual weight should match importance.

### The header on a narrow screen

{{picture 13-141-0 | The header on a narrow screen. Screenshot. Chromium (window 360px wide, shown larger) Sunny Café; Home Menu Contact; Fresh coffee, homemade cake}}

One more test of the case study: the home page in a window just 360 pixels wide, the size of a small phone. Because of `flex-wrap`, the nav moved onto its own line, below the café’s name, instead of squashing or overflowing. The browser measured it 55 pixels from the top: on the second line. It works, but it isn’t ideal yet: the padding and the large image don’t really suit a phone. Making every page fit every screen well is the job of the next chapter.

### The case study’s test plan, run for real

| Check | How | Result |
| --- | --- | --- |
| Valid CSS | stylelint | No problems |
| Valid HTML | html-validate | No problems |
| Every link and stylesheet exists | LinkChecker (Chapter 11) | No broken links |
| Readable colours | contrast formula | Text 11.98 : 1, buttons 5.42 : 1 |
| Visible keyboard focus | focus the drop-down | Orange outline |
| Narrow screen | 360px window | Nav wraps below the name |

Here’s the case study’s test plan, with real results. Stylelint and html-validate: no problems. The LinkChecker from Chapter 11: no broken links, including the stylesheet links. Contrast, calculated: dark text on cream, 11.98 to one. White on the brand red buttons, 5.42. Keyboard focus: the orange outline appears. And a narrow screen: the nav wraps neatly. Every one of these checks takes a minute, and together they catch most problems before a visitor ever sees them.

### A bug report: the menu page lost its style

{{picture 13-143-0 | A bug report: the menu page lost its style. Screenshot. Sunny Café Home Menu Contact; Menu; Drinks and food (prices include VAT); Item Details Price Coffee 250 ml €2.20 Tea 300ml €1.80 Cake one slice (V) €3.75; (V) means vegetarian. Chromium (SunnyCafeBug)}}

Now a copy of the site with two very common mistakes, called SunnyCafeBug. A visitor reports that the menu page looks broken. Here’s the real screenshot: the browser’s plain default look, as if there were no stylesheet at all. When I asked the browser about the page’s stylesheets, it reported one, but couldn’t read any rules from it. The file never loaded. That’s the clue: when a whole page loses its style, the problem is almost always the link to the file, not the CSS inside it.

### Finding both mistakes

{{picture 13-144-0 | Finding both mistakes. Terminal real output (Chapter 11's LinkChecker, then stylelint 16.26.1); $ dotnet run -- ../../../code/13/SunnyCafeBug; menu.html: broken Link to "CSS/style.css"; 1 broken Link(s). $ stylelint "SunnyCafeBug/css/style.css"; SunnyCafeBug/css/style.css; Unexpected unknown property "colour" property-no-unknown; x 1 problem (1 error, warnings)}}

Chapter 11’s LinkChecker finds the first mistake immediately, for real: `menu.html` links to `CSS/style.css`, in capitals. The folder is lowercase. On Windows it would work, and on a Linux server it breaks: exactly the lesson from Chapter 11. The LinkChecker checks every href, including the link element’s. The second mistake is quieter: all the h2 headings are dark grey instead of red. The browser computed `rgb(43, 43, 43)`, the text colour, instead of `rgb(181, 70, 43)`.

So I ran a CSS checker called stylelint, which you can install with npm. Its real output says that line 76 has an unexpected unknown property, `colour`. That’s the British spelling. The browser silently ignored that declaration. Fix both, and the three tools are all silent on the real SunnyCafe site: stylelint finds no problems, html-validate finds no problems, and the LinkChecker finds no broken links. I ran all three for real. Use them every time you change a site.

## Challenge {: data-t="5129" }

### Challenge: a night theme

1. **Copy the site:** SunnyCafeNight, the same four pages and stylesheet.
2. **Change only `:root`:** new values for the colour variables, nothing else.
3. **Contrast:** check light text on dark backgrounds (4.5 : 1 or more).
4. **Text on the brand colour:** with a light brand colour, `--on-brand` must become dark.
5. **Check every page:** links, tables, the form and its buttons.

This chapter’s challenge: a night theme for Sunny Café, changing only the variables. Copy the site to a new folder. Change only the values in the root rule. Not a single other line. Check the contrast of your new pairs, especially light text on dark backgrounds. If your brand colour becomes light, like gold, then white text on it becomes unreadable, so `--on-brand` must become dark. That’s why that variable exists. And check every page: links, tables, the form, and the buttons.

[Write it here and check it](practice.md#night-theme){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{picture 13-146-1 | Challenge: the whole change. Terminal real output (diff of the two stylesheets); $ diff SunnyCafe/css/style.css SunnyCafeNight/css/style.css; --brand: #b5462b; --brand-dark: #8f351f; --on-brand: #ffffff; --cream: #fff8ee; --paper: #ffffff; --text: #2b2b2b; --muted: #6d6458; --line: #e7dccb; --brand: #e0a43a; --brand-dark: #a8741c; --on-brand: #1d1b26; --cream: #1d1b26; --paper: #2a2836; --text: #ece8e1; --muted: #b3ac9f; --line: #48455a}}

Here’s one solution, shown as a real diff: a command that lists the differences between two files. Lines 5 to 12 changed, and nothing else. Lines starting with a less-than sign are the day theme, and lines starting with greater-than are the night theme: a gold brand colour, very dark backgrounds, and light text. I checked the contrast with the standard formula. Light text on the dark card: 11.82 to one. Dark text on the gold header: 7.71 to one. Both comfortably above 4.5. Let’s see it.

</details>

### Challenge: the night theme

{{picture 13-147-0 | Challenge: the night theme. Sunny Café Home Menu Contact; Contact and opening hours; Sunny Café; 12 Market Street; Phone hello@example.com; Opening hours; Monday to Friday; 8:00 to 18:00}}

The real screenshot of the night theme’s contact page: a gold header with dark text, a dark card, light text, and gold links. Every page of the site changed, from eight lines.

### Challenge: the night home page

{{picture 13-148-0 | Challenge: the night home page. Sunny Café Home Menu Contact; Fresh coffee, homemade cake}}

And the night home page. The coffee picture keeps its own cream background, because that’s part of the image file, not the CSS. Images don’t follow your theme, so pictures with transparent backgrounds work best when a site has several themes.

### Challenge: the night order form

{{picture 13-149-0 | Challenge: the night order form. Screenshot. Chromium (SunnyCafeNight, scrolled down); Collection; Pick-up time (8:00 to 17:30); Anything else? Place order Start again}}

And the night order form, scrolled down. The buttons, borders, and legends all followed the variables. The text boxes stay white, because the stylesheet doesn’t set their background. Should they be dark too? That’s a design decision. If you change it, use a variable, of course. In the next chapter, you’ll learn how a site can switch to a dark theme automatically, when someone’s device is set to dark mode.

## Independent practice {: data-t="5301" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: Style the timetable** | Chapter 11’s study timetable: collapsed borders, a dark header row, light row headings, and the rowspan cell highlighted with an attribute selector. |
| **B: A theme for the club site** | Chapter 11’s three-page club site: one shared stylesheet built on three custom properties, with a coloured header and a centred white main card. |

Now two independent exercises, described in full on the [practice page](practice.md), with solutions. Practice A: style Chapter 11’s study timetable, with collapsed borders, a dark header row, and light row headings. Highlight the cell that spans two rows, using the attribute selector `td[rowspan]`, which matches any td that has a rowspan attribute. Practice B: give Chapter 11’s garden club site a shared stylesheet, built on three custom properties: a leaf green, a pale green, and a soil brown.

[Write A here and check it](practice.md#style-timetable){ .btn }

### Practice A: what a solution looks like

{{picture 13-151-0 | Practice A: what a solution looks like. My study timetable; Week of 9 November; 19:00 Chapter 11 video Exercises Build my mini site 20:00 Quiz Review}}

A real screenshot of the timetable solution: a dark blue header row, pale row headings, and the Saturday cell, spanning both rows, highlighted in pale yellow.

### Practice A: the attribute selector

{{code 13/Timetable/style.css 19-34}}

Here are the interesting lines of the timetable solution. `thead th` styles the column headings, dark blue. `tbody th` styles the row headings, the times, in pale blue: the same element, styled differently depending on where it is. And `td[rowspan]` matches only the cell that has a rowspan attribute, without adding a class to the HTML.

### Practice B: what a solution looks like

{{picture 13-153-0 | Practice B: what a solution looks like. Green Thumb Garden club; Home Events Contact; Events; 14 November: seed swap 21 November: planting bulbs; 2026 Green Thumb Garden club}}

And the garden club’s events page with its new theme: a green header, a pale green background, and a white card. All three pages share it.

### Practice B: the shared theme

{{code 13/MiniSite/style.css 1-16}}

And the garden club’s stylesheet. Three custom properties are at the top: `--leaf`, `--leaf-light`, and `--soil`.

{{code 13/MiniSite/style.css 7-32}}

Then they’re used for the body’s text and background, and the header. The main card is centred with a max width and margin auto, just like Sunny Café. All three pages link this one file, so they share every detail.

## Common mistakes {: data-t="5438" }

### Typo: two mistakes the browser ignores

{{code 13/Typo/style.css 1-8}}

Now the common mistakes. The most frustrating CSS mistakes produce no error at all. This stylesheet has two. Can you spot them?

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 13/Typo/style.css 1-8}}

Line 2 says `colour`, with a u. CSS only knows `color`. Line 7 says `24 px`. The space between the number and the unit makes the value invalid.

{{code 13/Typo/style.css 1-7}}

{{picture 13-157-1 | Typo, in the browser. A picture. The text of the lesson describes it.}}

The real screenshot. The heading is black, not red: the browser computed `rgb(0, 0, 0)`. And the paragraph is brown, because its `color` line is fine, but its size is the default 16 pixels, not 24. Each invalid declaration was ignored, silently, and the valid ones still worked.

</details>

### The developer tools for CSS

1. **Inspect:** right-click an element, then Inspect. It’s selected in the Elements panel.
2. **Styles pane:** every rule that matches, strongest first; losers are crossed out.
3. **Warnings:** invalid properties and values are struck through with a warning icon.
4. **Edit live:** click any value to change it, or tick a box to switch it off.
5. **Computed tab:** the final values, like the ones read back in this chapter.

The browser’s developer tools are the most important CSS debugging tool. These steps describe Chrome and Edge; Firefox is very similar. Right-click any element and choose Inspect. It’s selected in the Elements panel. The Styles pane lists every rule that matches it, with the strongest first. Declarations that lost to a stronger rule are crossed out. That’s how you see specificity at work. Invalid properties and values, like `colour` or `24 px`, are crossed out too, with a small warning icon.

You can click any value to change it, and see the result immediately, or untick a declaration to switch it off. Nothing is saved to your file, so experiment freely, then copy what works into your stylesheet. And the Computed tab shows the final values the browser decided on: the same kind of values I’ve been reading back throughout this chapter, with a box model diagram showing the real padding, border, and margin.

### stylelint finds both

{{picture 13-159-0 | stylelint finds both. Terminal - real output (stylelint 16.26.1); $ stylelint "Typo/style.css"; Typo/style.css; x Unexpected unknown property "colour" property-no-unknown; 7:14 Unexpected unknown value "24" for property "font-size" declaration-property-value-no-unknown; x 2 problems (2 errors, 0 warnings)}}

And stylelint finds both, for real: an unknown property, `colour`, on line 2, and an unknown value for font size on line 7. The [stylelint website](https://stylelint.io) explains how to install and run it. VS Code also underlines unknown properties in CSS files as you type, so watch for wavy lines. When a style doesn’t seem to work, the browser’s developer tools are the other great help. In the Elements panel, the Styles pane shows every rule that applies to the selected element. Declarations that lost to a stronger rule are crossed out, and invalid ones show a warning sign. That’s where you discover a specificity problem, or a typo, in seconds.

## Debugging exercise {: data-t="5632" }

### Your turn: fix this stylesheet

{{code 13/FixMeCss/style.css 1-16}}

Your turn to debug. The HTML is a div with class card, all in lowercase, containing an h2 with class title, and a price. The card should have a green border, and the title should be large and green. But the card has no border, and the title is small and black. Find the two mistakes.

[Repair it here and check it](practice.md#fix-css){ .btn }

<details class="answer" markdown="1"><summary>Show the answer</summary>

{{code 13/FixMeCss/style.css 1-16}}

{{picture 13-161-1 | Fix this stylesheet: the evidence. Screenshot. Real output: Chromium's computed values, then stylelint; $ # computed: .card border-top-width, .title color and font-size; card: border; title: rgb(0, 0, 0), 24px; $ stylelint "FixMeCss/style.css"; FixMeCss/style.css; 7:17 Missed semicolon CssSyntaxError; x 1 problem (1 error, 0 warnings)}}

Here’s the real evidence. The browser computed a border width of zero for the card, and the title is black, at 24 pixels, the default h2 size. Stylelint finds one mistake: a missed semicolon on line 7, after the colour. Without it, the browser reads `color: #2e8b57 font-size: 2rem` as one value, which is invalid, so it throws the whole thing away. Both the colour and the size are lost, and the h2 rule’s black wins.

But stylelint can’t see the other mistake, because it doesn’t read the HTML. The selector is `.Card`, with a capital C, and the HTML says card, lowercase. Class names are case-sensitive, so the rule matches nothing. The developer tools would show you: the card’s Styles pane has no `.Card` rule at all.

{{picture 13-162-0 | Fix this stylesheet: fixed. A picture. The text of the lesson describes it.}}

And the fixed version, with `.card` in lowercase and the semicolon back. The real screenshot shows the green border, and a large green title: the browser computed 32 pixels, which is `2rem`. Two tiny mistakes, two different tools needed to find them, and the developer tools to confirm the fix.

</details>

### Two tricks for testing CSS changes

- **Comment it out:** wrap a rule in `/* … */` to switch it off, then refresh.
- **Make it obvious:** temporarily add `outline: 2px solid red;` to see where a box really is.

Two simple tricks help when you’re unsure what a rule is doing. Comment it out: wrap the rule in `/*` and `*/`, save, and refresh. If nothing changes, the rule wasn’t doing anything, and you’ve learned something. In VS Code, Control and the slash key comment out the selected lines. And make it obvious: temporarily add `outline: 2px solid red` to an element. Unlike a border, an outline doesn’t change the element’s size, so it shows exactly where the box is, without moving anything. It’s the CSS version of the print statements you used in C#. Just remember to remove it afterwards.

## Common mistakes {: data-t="5818" }

### Common mistakes, and how to spot them

| Mistake | What you see | Fix |
| --- | --- | --- |
| Wrong path in `<link href>` | The page has no styles at all | Check the path and its case |
| Misspelled property or value | That one style is ignored | stylelint; VS Code’s wavy lines |
| Space before a unit: `24 px` | The size is ignored | `24px` |
| Forgotten `;` or `}` | The next rules break too | Check the line above |
| A rule that never wins | Your change does nothing | Styles pane: is it crossed out? |
| Removing focus outlines | Keyboard users get lost | Replace them, never just remove |
| Low contrast colours | Hard to read | 4.5 : 1 or more |

Here are the common mistakes, in one place. A wrong path in the link’s href: the page has no styles at all. A misspelled property or value: that one style is silently ignored. A space between a number and its unit. A forgotten semicolon or closing brace: the following declarations or rules break too, so look at the line above the one that fails. A rule that never wins, because a more specific rule overrides it. Check whether it’s crossed out in the Styles pane. Removing focus outlines because they look untidy: keyboard users can no longer see where they are. Restyle them instead. And low contrast colours, which are hard for many people to read.

### Debugging CSS: a routine

1. **Does the file load?** If nothing is styled at all, check the link’s href (LinkChecker).
2. **Is the CSS valid?** Run stylelint; look for wavy lines in VS Code.
3. **Does the selector match?** Inspect the element: is your rule in the Styles pane?
4. **Does the rule win?** If it’s crossed out, a more specific rule wins.
5. **Change one thing:** try it live in the Styles pane, then copy it into your file.

Here’s a debugging routine for CSS, in the order that finds problems fastest. First: does the file load at all? If nothing is styled, check the link’s href, with the LinkChecker or the Network panel. Second: is the CSS valid? Run stylelint, and look for wavy lines. Third: does the selector match the element? Inspect it. If your rule isn’t in the Styles pane at all, the selector is wrong, like `.card` with a capital C. Fourth: does the rule win?

If it’s crossed out, a more specific rule is beating it, like in the grid areas example. And fifth: change one thing at a time, live in the Styles pane, then copy what works into your file. The same calm, step-by-step approach as debugging C# in Chapter 10.

### CSS and accessibility: a checklist

| What to check | The rule |
| --- | --- |
| Contrast | 4.5 : 1 for normal text, 3 : 1 for large text |
| Focus | Every link and control shows clearly where the keyboard is |
| Text size | rem, so text grows when people choose bigger text |
| Not colour alone | Underlines on links in text; words on badges |
| Order | The visual order matches the HTML order, so Tab makes sense |

CSS can make a page much easier to use, or much harder. Here’s a short accessibility checklist for every stylesheet. Contrast: at least 4.5 to one for normal text, and three to one for large text. Focus: every link and control must show clearly where the keyboard focus is. Text size: use rem, so text grows when people choose a bigger default size. Not colour alone: keep underlines on links inside paragraphs, and words on badges.

The case study removes underlines only in the nav, where it’s obvious they’re links. And order: grid and flexbox can show elements in a different order from the HTML. If they do, the Tab key jumps around confusingly. Keep the visual order and the HTML order the same. Chapter 14 goes deeper into all of this.

### Before you call a stylesheet finished

1. **stylelint:** no problems.
2. **Every page:** open each one; no page left unstyled (check the link paths).
3. **Keyboard:** Tab through: is the focus always visible?
4. **Narrow window:** make the window narrow: does anything overflow?
5. **Zoom:** zoom to 200% with Ctrl and +: is everything still usable?
6. **Contrast:** check your main colour pairs.

And a checklist to run before you call any stylesheet finished. It takes about five minutes. Stylelint reports no problems. Open every page, and make sure none has lost its styles because of a wrong link path. Tab through each page with the keyboard, and check that the focus is always visible. Make the browser window narrow, and check that nothing overflows, like the long password did. Zoom to 200%, with Control and the plus key, and check that everything is still usable. Many people browse zoomed in. And check the contrast of your main colour pairs.
