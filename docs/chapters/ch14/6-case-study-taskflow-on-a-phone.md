---
chapter: 14
lesson: 6
---

# Case study: TaskFlow on a phone

### Case study: TaskFlow’s task list on a phone

{{picture 14-067-0 | Case study: TaskFlow’s task list on a phone. Screenshot. Chromium phone, 390px; TaskFlow TaskFlow My tasks Projects Sign out My tasks Projects Sign out; My tasks My tasks; 4 open tasks, 2 overdue 2n tasks, 2 overdue; Done Title Priority Due Title Priority Due; Write report High 02 Nov (overd Write report High 02 Nov (overdue) Call supplier High 05 Nov Call supplier High 05 Nov; Renew licence Medium 03 Nov (overd Renew licence Medium 03 Nov (overdue); Plan team lunch Low no due date Plan team lunch Low no due date … The picture shows more.}}

Now a case study: TaskFlow, the application you’ll start building in Chapter 17. In Chapters 11 and 13, you made a static preview of its task list page. Many people will check their tasks on a phone, so here it is at 390 pixels wide. The header has been rearranged by a media query, so the menu sits under the name. But tables are a classic problem on phones. A table needs its columns side by side, and the due dates, with the word “overdue” after them, don’t fit. I measured it: the table needs 401 pixels, but only 366 are available.

There are three common solutions. Hide less important columns on small screens. Turn each row into a card, with CSS, which takes a lot of work. Or keep the table, and let just the table scroll sideways, inside a wrapper, while the rest of the page stays still. For a task list with only four columns, the third option is simple and honest: nothing is hidden. On the right, the table has been scrolled to show the due column.

[Write it here and check it](practice.md#scroll-table){ .btn }

### The wrapper, in the HTML and the CSS

{{code 14/Ex_TaskList/index.html 19-30}}

Here’s how. In the HTML, the table is wrapped in a section, with the class `table-wrap`. On a desktop, where the table fits, the wrapper changes nothing at all.

### Ex_TaskList: style.css (the wrapper)

{{picture 14-069-0 | Ex_TaskList: style.css (the wrapper). Text in a terminal window. The text of the lesson describes it.}}

And here’s the CSS for it: three lines. `overflow-x: auto` means a horizontal scroll bar for this box only, and only when its content is too wide. My first version used a plain div, and it worked with a finger. Then I ran axe on it, at phone width, and it reported two problems.

### axe, at phone width: two more problems

{{picture 14-070-0 | axe, at phone width: two more problems. Screenshot. Real output: axe-core in Chromium, 390px wide; $ # first version: a plain div, and a grey footer; serious Elements must meet minimum color contrast ratio thresholds; serious scrollable-region-focusable Scrollable region must have keyboard access; footer text #777777 on white: contrast 4.47: 1 (needs 4.5: 1); $ # fixed version; 0 violations}}

Here they are, really. First: scrollable region must have keyboard access. A box that scrolls must be reachable with the keyboard, so that keyboard users can scroll it with the arrow keys. A plain div isn’t in the Tab order. In my test, Chromium did let Tab reach the plain div, because recent versions of Chrome make scrolling boxes focusable automatically. But not every browser does that, so you can’t rely on it. And second, a colour contrast problem, which I hadn’t noticed: the small grey footer text, `#777777`, measures 4.47 to one.

So close to 4.5, but still below it. You can’t judge contrast by eye. Measure it. The fixes: on the wrapper, `tabindex="0"`, which puts an element into the Tab order, and `aria-label="My tasks table"`, which gives it a name. I used a section rather than a div, because a section with a name is a landmark region, and the HTML validator recommended it. And the footer colour became `#666666`. Axe, again: zero violations.

Then the keyboard test. Tab, Tab, Tab: the three menu links. The fourth Tab: the table wrapper, with a focus outline. Then I pressed the right arrow key three times, and the table scrolled 35 pixels, all the way to its right edge. The case study’s lesson: test at every width, because some problems, like this one, only exist on a small screen.

### The scrolling table, with the keyboard

{{picture 14-071-0 | The scrolling table, with the keyboard. Screenshot. Chromium; TaskFlow Projects Sig My tasks Projects Sign out My tasks My tasks 4 open tasks, 2 overdue pn tasks, 2 overdue Done Title Priority Due Title Priority Due Write report High 02 Nov (overdue) Write report High 02 Nov (overdue) Call supplier High 05 Nov Call supplier High 05 Nov Renew licence Medium 03 Nov (overdue) Renew licence Medium 03 Nov (overdue) Plan team lunch Low no due date Plan team lunch Low no due date TaskFlow a static preview, built in Chapter 11 TaskFlow a Static preview, built in Chapter … The picture shows more.}}

Here’s that real result: the wrapper has the focus outline, and the arrow keys have scrolled it to the due column. And on the desktop, the same page, the same HTML: the table fits, so there’s no scroll bar at all. When you build TaskFlow’s real pages with ASP.NET Core, you’ll use this same wrapper around every wide table.

## Independent practice {: data-t="4047" }

### Independent practice (on the [practice page](practice.md))

| Practice | What to build |
| --- | --- |
| **A: About me, day and night** | Give your About me page a dark mode with custom properties, check every colour pair’s contrast, and pass axe. |
| **B: The timetable and the club site** | Make the timetable usable on a 320px phone, and give the club site a dark mode. Test every page with the keyboard. |

Now two independent exercises, described fully on the [practice page](practice.md), with solutions in the code folder. Practice A: give your About me page from Chapter 13 a dark mode, using custom properties and `prefers-color-scheme`. Check the contrast of every colour pair, in both modes, and make the page pass axe. Practice B: make the study timetable usable on a phone just 320 pixels wide, and give the garden club site a dark mode. Then test every page with only the keyboard.

[Write A here and check it](practice.md#dark-about){ .btn }

### Practice A: About me, in dark mode

{{picture 14-073-0 | Practice A: About me, in dark mode. Hi, I'm Sam; I'm learning to build web applications with C# and ASP.NET Core. Things like; Hiking; Board games; Good coffee; My goals this year}}

Here are two of the solutions, in dark mode. First, About me. When I first ran axe on this solution, it reported two problems: no main landmark, and content outside landmarks, because Chapter 13’s page put everything straight into the body. Wrapping the content in a main element fixed both. The timetable needed the same fix. Your own pages may have the same issue, so check yours.

### Practice B: the club site, in dark mode

{{picture 14-074-0 | Practice B: the club site, in dark mode. Green Thumb Garden club; Home Events Contact; Events; 14 November: seed swap; 21 November: planting bulbs; 2026 Green Thumb Garden club}}

And the club site, in dark mode. The card colour is its own variable, so it could become dark green too. But here’s a lesson I learned the hard way. I ran axe with the device in dark mode as well, and it found a problem on the contact page: the email link still had the browser’s default blue, `#0000ee`, on the dark green card. Axe measured a contrast of 1.58 to one. Almost invisible.

In light mode, the same link was fine. The fix was a link colour variable: a dark green in light mode, and a pale green in dark mode. Axe measured the contact page’s email link at 8.91 to one in light mode, and 10.95 to one in dark mode. Now both dark mode solutions, About me and the club site, pass axe in light mode and in dark mode. So when you add dark mode, run your checks twice: once in each mode. And remember: zero violations is a minimum, not a proof.

## Common mistakes {: data-t="4192" }

### Common mistakes, and how to spot them

| Mistake | What happens | Fix |
| --- | --- | --- |
| No viewport line | The page is drawn 980px wide and shrunk | Add it to every page |
| Media query before the normal rules | The normal rules override it | Put media queries last |
| Fixed widths, or a wide element | Sideways scrolling; the page shrinks | `max-width: 100%`; measure |
| `outline: none` | Keyboard users can’t see the focus | Keep or restyle the focus |
| A div or span as a button | No keyboard, not announced as a button | `<button>` |
| Colour as the only signal | Some people can’t see the difference | Add words or icons |
| Trusting one automatic check | Many problems are never reported | Keyboard and screen reader too |

Here are the common mistakes, in one place. Forgetting the viewport line: the phone draws the page 980 pixels wide, and shrinks it. Putting a media query before the normal rules: the normal rules come later, so they win, and the media query seems to do nothing. Fixed widths, or one wide element, like the order form’s text area: the page scrolls sideways, or the phone zooms out. Use `max-width: 100%`, and measure. `outline: none`, to remove the focus ring because it looks untidy: keyboard users are lost. Restyle it if you like, but never remove it.

A div or span used as a button: it can’t be reached with the keyboard, and screen readers don’t call it a button. Colour as the only way to show something, like red text for overdue: people who can’t see red miss it. Add words, like overdue, or an icon with a text alternative. And trusting one automatic check. Axe is excellent, but it missed the fake button, and it can’t judge whether alt text is true. Always test with the keyboard, too. And if you can, try a screen reader: VoiceOver on a Mac or iPhone, and NVDA on Windows, are both free.
